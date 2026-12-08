"""Offline reference checks only. No provider calls, no authority creation."""
from pathlib import Path
from copy import deepcopy
from datetime import datetime
from decimal import Decimal
import json, hashlib, sys
from jsonschema import Draft202012Validator, FormatChecker
P=Path(__file__).resolve().parent
RESULTS=[]
def check(label, cond): RESULTS.append({'id':f'AW-REF-{len(RESULTS)+1:03d}','name':label,'pass':bool(cond)})
def reject_dupes(pairs):
    d={}
    for k,v in pairs:
        if k in d: raise ValueError('duplicate JSON key')
        d[k]=v
    return d
def strict_load(s):
    def bad(x): raise ValueError('nonfinite JSON')
    return json.loads(s,object_pairs_hook=reject_dupes,parse_constant=bad)
def read(path): return strict_load(path.read_text(encoding='utf-8'))
validators={}; examples={}
for f in sorted((P/'schemas').glob('*.schema.json')):
    n=f.name.removesuffix('.schema.json'); s=read(f); Draft202012Validator.check_schema(s)
    validators[n]=Draft202012Validator(s,format_checker=FormatChecker()); examples[n]=read(P/'examples'/f'{n}.json')
    check(n+' schema and positive example',validators[n].is_valid(examples[n]))
for n in ['task-context','agent-report','ai-proposal']:
    s=read(P/'legacy'/f'{n}.schema.json'); Draft202012Validator.check_schema(s)
    check('legacy '+n,Draft202012Validator(s,format_checker=FormatChecker()).is_valid(read(P/'legacy'/f'{n}.json')))
def mutate(n,label,change,valid=False):
    x=deepcopy(examples[n]); change(x); check(label,validators[n].is_valid(x)==valid)
def put(path,value):
    def f(x):
        for k in path[:-1]: x=x[k]
        x[path[-1]]=value
    return f
for n in validators:
    mutate(n,n+' rejects unknown schema version',put(['schema_version'],2))
    mutate(n,n+' rejects unexpected authority field',put(['grant_authority'],True))
mutate('aw-context','context requires criteria',put(['criteria'],[]))
mutate('aw-context','context requires task UUID, not task code',put(['task_id'],'T016'))
mutate('aw-context','ready cannot have missing facts',put(['missing'],['missing dependency']))
mutate('aw-context','required source needs provenance',lambda x:x['sources'][0].update(revision=None,sha256=None))
mutate('aw-context','standalone context nullable repository',put(['repository_id'],None),True)
mutate('aw-artifact','artifact rejects traversal',put(['entries',0,'relative_ref'],'src/../outside'))
mutate('aw-artifact','artifact rejects drive path',put(['entries',0,'relative_ref'],'C:/secret'))
mutate('aw-artifact','artifact rejects UNC',put(['entries',0,'relative_ref'],'\\\\server\\share'))
mutate('aw-artifact','artifact requires actual hash for source',put(['entries',0,'content_hash'],None))
mutate('aw-artifact','git pin requires head',put(['head_commit'],None))
mutate('aw-role-report','agent cannot supply command to execute',put(['execute_command'],'git push'))
mutate('aw-role-report','agent cannot supply verified runtime outcome',put(['run_state'],'Succeeded'))
mutate('aw-role-report','report rejects non-enum result',put(['tests',0,'result'],'Looks good'))
mutate('aw-role-report','review requires artifact',lambda x:x.update(role='Review',input_artifact_id=None))
mutate('aw-role-report','report rejects traversal',put(['claimed_changed_files'],['../secret']))
mutate('aw-approval-preview','approval preview cannot import active grant',put(['state'],'Active'))
mutate('aw-approval-preview','single intent limits dispatch count',put(['max_dispatches'],2))
mutate('aw-approval-preview','approval disallows production operations',put(['members',0,'permissions','push_merge_deploy'],True))
mutate('aw-approval-preview','denied network may not specify destinations',put(['members',0,'permissions','network_destinations'],['example.test']))
mutate('aw-approval-preview','resume requires exact session',put(['members',0,'session_strategy'],'Resume'))
mutate('aw-approval-preview','new session cannot carry old session',put(['members',0,'requested_session_id'],examples['aw-context']['task_id']))
mutate('aw-approval-preview','exact member needs prompt hash',put(['members',0,'prompt_hash'],None))
mutate('aw-approval-preview','member cannot use unknown provider',put(['members',0,'provider'],'ArbitraryExecutable'))
mutate('aw-approval-preview','zero duration invalid',put(['per_run_wall_seconds'],0))
mutate('aw-run-observation','terminal needs outcome',put(['kind'],'TerminalObserved'))
mutate('aw-run-observation','nonterminal cannot claim outcome',put(['terminal_outcome'],'Succeeded'))
mutate('aw-run-observation','session event requires ID',put(['provider_session_ref'],None))
mutate('aw-usage','unknown usage must not be zero',put(['quality'],'Unknown'))
mutate('aw-usage','negative usage rejected',put(['units_int'],-1))
mutate('aw-usage','cost must use decimal and currency',put(['metric'],'Cost'))
mutate('aw-usage','unknown usage represented by null',lambda x:x.update(quality='Unknown',units_int=None),True)
mutate('aw-usage','cost estimate is valid shape',lambda x:x.update(metric='Cost',quality='Estimated',units_int=None,amount_decimal='0.25',currency='USD'),True)
mutate('aw-capability','capability set is closed',put(['capabilities','AutoApproveEverything'],{'state':'Verified','evidence_ref':None}))
mutate('aw-capability','unknown capability enum rejected',put(['capabilities','NewSession','state'],'Maybe'))
mutate('aw-handoff','handoff cannot instruct launch',put(['launch_next'],True))
# Additional reference semantic checks, deliberately not production guards.
def semantic_preview(x):
    ids=[m['intent_id'] for m in x['members']]
    return len(ids)==len(set(ids)) and len(ids)<=x['max_dispatches']<=x['max_attempts'] and x['per_run_wall_seconds']<=x['total_wall_seconds'] and datetime.fromisoformat(x['expires_at'])>datetime.fromisoformat(x['created_at']) and (x['hard_cost_cap'] is None or Decimal(x['hard_cost_cap']['amount_decimal'])>0)
def semantic_handoff(x): return x['source_assignment_id']!=x['target_assignment_id']
def semantic_artifact(x):
    keys=[(e['relative_ref'],e['entry_kind']) for e in x['entries']];return len(keys)==len(set(keys))
def semantic_capability(x):
    return datetime.fromisoformat(x['expires_at'])>datetime.fromisoformat(x['observed_at']) and all(v['state']!='Verified' or v['evidence_ref'] for v in x['capabilities'].values())
for n,func,changes in [('aw-approval-preview',semantic_preview,[('attempt cap smaller',lambda x:x.update(max_attempts=1,max_dispatches=2)),('expiry invalid',lambda x:x.update(expires_at=x['created_at'])),('wall cap smaller',lambda x:x.update(total_wall_seconds=1)),('duplicate members',lambda x:x['members'].append(deepcopy(x['members'][0])))]),('aw-handoff',semantic_handoff,[('same assignment',lambda x:x.update(target_assignment_id=x['source_assignment_id']))]),('aw-artifact',semantic_artifact,[('duplicate entry',lambda x:x['entries'].append(deepcopy(x['entries'][0])))]),('aw-capability',semantic_capability,[('verified without evidence',lambda x:x['capabilities']['NewSession'].update(state='Verified')),('expiry invalid',lambda x:x.update(expires_at=x['observed_at']))])]:
    check(n+' reference semantic positive',func(examples[n]))
    for label,change in changes:
        x=deepcopy(examples[n]);change(x);check(n+' semantic '+label,not func(x))
for s in ['{"x":1,"x":2}','{"x":NaN}','{"x":Infinity}']:
    try: strict_load(s); ok=False
    except ValueError: ok=True
    check('strict parser rejects '+s,ok)
# Byte identity check: hashes recorded by packaging, not a JCS implementation.
for name,expected in read(P/'LEGACY_SHA256.json').items():check('legacy bytes '+name,hashlib.sha256((P/'legacy'/name).read_bytes()).hexdigest()==expected)
result={'scope':'Offline schema, strict parser and selected reference semantic checks; no live provider, OS isolation, JCS, C# or database tests','total':len(RESULTS),'passed':sum(r['pass'] for r in RESULTS),'results':RESULTS}
(P/'VALIDATION.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8');print(f"{result['passed']}/{result['total']} PASS")
if result['passed']!=result['total']:
    print([r for r in RESULTS if not r['pass']]);sys.exit(1)
