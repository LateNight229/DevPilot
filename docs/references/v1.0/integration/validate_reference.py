import json, pathlib, uuid, hashlib, copy
from jsonschema import Draft202012Validator, FormatChecker
p=pathlib.Path(__file__).resolve().parent; S=p/'schemas'; E=p/'examples'
base='https://projectos.example/contracts/v1/' # identifier only, not a live endpoint
u={'type':'string','format':'uuid','pattern':'^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$'}
text=lambda n=4000:{'type':'string','minLength':1,'maxLength':n}
num={'type':'integer','minimum':0,'maximum':9007199254740991}
minutes={'type':'integer','minimum':0,'maximum':525600}
positive={'type':'integer','minimum':1,'maximum':525600}
date={'type':'string','format':'date'}
utc={'type':'string','format':'date-time','pattern':'Z$'}
sha={'type':'string','pattern':'^[0-9a-f]{64}$'}
nullable=lambda v:{'anyOf':[v,{'type':'null'}]}
enum=lambda *v:{'enum':list(v)}
arr=lambda v,n=100:{'type':'array','items':v,'maxItems':n}
obj=lambda fields,req=None:{'type':'object','properties':fields,'required':list(fields) if req is None else req,'additionalProperties':False}
code={'type':'string','pattern':'^[A-Za-z0-9][A-Za-z0-9_.-]{0,63}$'}
version={'const':1}
ref=obj({'project_id':u,'node_id':u})
criterion=obj({'id':u,'revision':num,'description':text(2000)})
source_ref=obj({'kind':enum('Manifest','Task','Milestone','Checkpoint','Git','Evidence','Evaluation','Review','Document'),'id':text(200),'revision':text(128),'observed_at':utc})
evidence=obj({'kind':enum('Commit','PullRequest','MergeRequest','Test','Document','Attestation'),'repository_id':nullable(u),'safe_ref':text(512),'content_hash':nullable(sha),'summary':text(1000)})
blocker=obj({'description':text(2000),'next_action':nullable(text(2000))})
project=obj({'id':u,'code':code,'name':text(200),'description':nullable(text())})
goal=obj({'id':u,'title':text(200),'description':nullable(text())})
ms=obj({'id':u,'code':code,'title':text(200),'goal_id':nullable(u),'deliverable':nullable(text()),'start_date':nullable(date),'due_date':nullable(date),'weight_mode':enum('EffortMinutes','Points'),'rollup_weight':nullable(positive),'required':{'type':'boolean'},'criteria':arr(criterion,100)})
phase=obj({'id':u,'milestone_id':u,'name':text(200),'sort_order':num})
task=obj({'id':u,'code':code,'title':text(200),'milestone_id':nullable(u),'phase_id':nullable(u),'parent_task_id':nullable(u),'is_container':{'type':'boolean'},'goal':nullable(text()),'scope':nullable(text()),'input_spec':nullable(text()),'output_spec':nullable(text()),'next_action':nullable(text()),'estimate_minutes':nullable(positive),'weight':nullable(positive),'planned_completion_date':nullable(date),'required':{'type':'boolean'},'dependency_reviewed':{'type':'boolean'},'criteria':arr(criterion,100)})
dep=obj({'id':u,'prerequisite':ref,'dependent':ref})
manifest=obj({'schema_version':version,'manifest_id':u,'manifest_revision':num,'previous_sha256':nullable(sha),'project':project,'timezone':text(100),'goals':arr(goal,500),'milestones':arr(ms,1000),'phases':arr(phase,2000),'tasks':arr(task,10000),'dependencies':arr(dep,30000)})
report=obj({'schema_version':version,'report_id':u,'project_id':u,'repository_id':u,'task_id':nullable(u),'task_code':nullable(code),'created_at':utc,'source':enum('Codex','Claude','Manual','Other'),'base_revision':nullable(num),'base_manifest_sha256':nullable(sha),'status_proposal':enum('NoChange','InProgress','Blocked','InReview','Done'),'completed':arr(text(2000)),'remaining':arr(text(2000)),'blockers':arr(blocker,50),'decisions':arr(text(2000)),'next_action':nullable(text(2000)),'evidence_refs':arr(evidence),'estimate_remaining':nullable(minutes)})
context=obj({'schema_version':version,'context_id':u,'project_id':u,'repository_id':u,'task_id':u,'task_code':code,'base_revision':num,'base_manifest_sha256':nullable(sha),'generated_at':utc,'task_title':text(200),'goal':nullable(text()),'scope':nullable(text()),'input_spec':nullable(text()),'output_spec':nullable(text()),'next_action':nullable(text()),'criteria':arr(criterion),'dependencies':arr(obj({'node':ref,'satisfied':{'type':'boolean'}})),'confirmed_checkpoint':nullable(obj({'completed':arr(text(2000)),'remaining':arr(text(2000)),'decisions':arr(text(2000)),'blockers':arr(blocker),'next_action':nullable(text(2000))})),'source_refs':arr(source_ref)})
# typed proposals; no raw JSON patches, no status/approval/deadline fields
clarify=obj({'op':{'const':'ClarifyTask'},'task_id':u,'base_revision':num,'goal':nullable(text()),'scope':nullable(text()),'input_spec':nullable(text()),'output_spec':nullable(text()),'next_action':nullable(text()),'estimate_minutes':nullable(positive),'criteria_draft':arr(text(2000))})
child=obj({'title':text(200),'goal':text(),'output_spec':text(),'estimate_minutes':nullable(positive),'criteria_draft':arr(text(2000))})
breakdown=obj({'op':{'const':'ProposeBreakdown'},'task_id':u,'base_revision':num,'children':{'type':'array','items':child,'minItems':1,'maxItems':50}})
recovery=obj({'op':{'const':'DraftRecoveryScenario'},'project_id':u,'base_revision':num,'description':text(),'assumptions':arr(text(2000))})
proposal=obj({'schema_version':version,'proposal_id':u,'request_id':u,'project_id':nullable(u),'created_at':utc,'type':enum('Clarification','Breakdown','Summary','Recovery','PortfolioAnswer','PriorityExplanation'),'facts':arr(obj({'statement':text(2000),'source_refs':{'type':'array','items':source_ref,'minItems':1,'maxItems':20}})),'assumptions':arr(text(2000)),'unknowns':arr(text(2000)),'suggestions':arr(text(2000)),'confidence':enum('Low','Medium','High','Unknown'),'estimate_basis':nullable(text()),'changes':arr({'oneOf':[clarify,breakdown,recovery]},50)})
# cloud protocol envelope only; command registry & domain payload validation separate mandatory M6 gate
agg_kind=enum('Portfolio','Roadmap','Task','Execution','DailyPlan','Allocation','Calendar','RuleSet','Review','Settings','Evidence','Tombstone')
agg_rev=obj({'aggregate_kind':agg_kind,'aggregate_id':u,'base_server_revision':nullable(num),'local_revision':num})
command_kind=enum('CreateProject','UpdateProject','ChangeLifecycle','ApprovePlanRevision','CreateTask','UpdateTask','ChangeTaskState','AcceptTask','ReopenTask','AcceptMilestone','UpdateDependencies','UpdateCriteria','SaveSession','CorrectSession','ConfirmCheckpoint','ApproveDailyPlan','RecordPlanOutcome','UpdateAllocation','UpdateCalendar','ActivateRuleVersion','SaveReview','UpdateSettings','RecordEvidence','ArchiveEntity','DeleteEntity','RestoreEntity','ResolveConflict','RecordRepositoryProjection')
change=obj({'change_id':u,'created_at':utc,'command_type':command_kind,'aggregate_versions':{'type':'array','items':agg_rev,'minItems':1,'maxItems':100},'command_payload':{'type':'object','maxProperties':100},'payload_hash':sha})
push=obj({'schema_version':version,'dataset_id':u,'device_id':u,'request_id':u,'changes':{'type':'array','items':change,'minItems':1,'maxItems':50}})
version_result=obj({'aggregate_kind':agg_kind,'aggregate_id':u,'server_revision':num,'state_hash':sha})
result=obj({'change_id':u,'status':enum('Applied','Duplicate','Conflict','Rejected','Deferred'),'sequence':nullable(num),'versions':arr(version_result,100),'error_code':nullable(text(80))})
push_result=obj({'schema_version':version,'request_id':u,'dataset_id':u,'results':arr(result,50),'watermark':num})
pull=obj({'schema_version':version,'dataset_id':u,'device_id':u,'after_cursor':num,'limit':{'type':'integer','minimum':1,'maximum':100}})
postimage=obj({'aggregate_kind':agg_kind,'aggregate_id':u,'server_revision':num,'state_hash':sha,'state':{'type':'object','maxProperties':100}})
remote=obj({'sequence':num,'change_id':u,'origin_device_id':u,'committed_at':utc,'postimages':{'type':'array','items':postimage,'minItems':1,'maxItems':100}})
pull_result=obj({'schema_version':version,'dataset_id':u,'after_cursor':num,'next_cursor':num,'watermark':num,'has_more':{'type':'boolean'},'changes':arr(remote,100)})
ack=obj({'schema_version':version,'dataset_id':u,'device_id':u,'cursor':num})
schemas={'project-manifest':manifest,'agent-report':report,'task-context':context,'ai-proposal':proposal,'sync-push':push,'sync-push-result':push_result,'sync-pull':pull,'sync-pull-result':pull_result,'sync-ack':ack}
for name,s in schemas.items():
 s={'$schema':'https://json-schema.org/draft/2020-12/schema','$id':base+name+'.schema.json','title':name,**s}; schemas[name]=s; Draft202012Validator.check_schema(s); (S/(name+'.schema.json')).write_text(json.dumps(s,ensure_ascii=False,indent=2)+'\n')
uid=lambda i:f'00000000-0000-4000-8000-{i:012x}'
now='2026-12-07T14:00:00Z'; h='a'*64
man={'schema_version':1,'manifest_id':uid(1),'manifest_revision':0,'previous_sha256':None,'project':{'id':uid(2),'code':'DEMO','name':'Demo project','description':None},'timezone':'Asia/Ho_Chi_Minh','goals':[{'id':uid(3),'title':'Web demo','description':None}],'milestones':[{'id':uid(4),'code':'M1','title':'Web demo','goal_id':uid(3),'deliverable':'Demo build','start_date':'2026-12-07','due_date':'2026-12-15','weight_mode':'EffortMinutes','rollup_weight':None,'required':True,'criteria':[{'id':uid(7),'revision':0,'description':'Demo opens'}]}],'phases':[],'tasks':[{'id':uid(5),'code':'T010','title':'Verify migration','milestone_id':uid(4),'phase_id':None,'parent_task_id':None,'is_container':False,'goal':'Reproducible schema','scope':'Migration test only','input_spec':'Empty test database','output_spec':'Test results','next_action':'Run migration tests','estimate_minutes':60,'weight':60,'planned_completion_date':'2026-12-08','required':True,'dependency_reviewed':True,'criteria':[{'id':uid(6),'revision':0,'description':'Migration test passes'}]}],'dependencies':[]}
rep={'schema_version':1,'report_id':uid(10),'project_id':uid(2),'repository_id':uid(8),'task_id':uid(5),'task_code':'T010','created_at':now,'source':'Codex','base_revision':3,'base_manifest_sha256':h,'status_proposal':'InReview','completed':['Created migration test'],'remaining':['Owner verifies test result'],'blockers':[],'decisions':['Use clean test database'],'next_action':'Review test evidence','evidence_refs':[{'kind':'Test','repository_id':uid(8),'safe_ref':'tests/migration-result.json','content_hash':None,'summary':'Agent reports pass; unverified'}],'estimate_remaining':15}
context_ex={'schema_version':1,'context_id':uid(9),'project_id':uid(2),'repository_id':uid(8),'task_id':uid(5),'task_code':'T010','base_revision':3,'base_manifest_sha256':h,'generated_at':now,'task_title':'Verify migration','goal':'Reproducible schema','scope':'Migration test only','input_spec':'Empty test database','output_spec':'Test results','next_action':'Run migration tests','criteria':man['tasks'][0]['criteria'],'dependencies':[],'confirmed_checkpoint':None,'source_refs':[]}
prop={'schema_version':1,'proposal_id':uid(12),'request_id':uid(11),'project_id':uid(2),'created_at':now,'type':'Clarification','facts':[],'assumptions':['Test database is available'],'unknowns':['Test result not verified'],'suggestions':['Define a reproducible test'],'confidence':'Unknown','estimate_basis':'Initial estimate only','changes':[{'op':'ClarifyTask','task_id':uid(5),'base_revision':3,'goal':'Reproducible schema','scope':'Migration test only','input_spec':'Empty test DB','output_spec':'Test log','next_action':'Run migration test','estimate_minutes':60,'criteria_draft':['Migration passes on clean DB']}]}
# sample payload hash is computed over canonical JSON of change excluding payload_hash, ASCII fixture
chg={'change_id':uid(20),'created_at':now,'command_type':'UpdateProject','aggregate_versions':[{'aggregate_kind':'Portfolio','aggregate_id':uid(2),'base_server_revision':4,'local_revision':6}],'command_payload':{'project_id':uid(2),'name':'Demo project revised'}}
canon=lambda v:json.dumps(v,sort_keys=True,separators=(',',':'),ensure_ascii=False).encode()
chg['payload_hash']=hashlib.sha256(canon(chg)).hexdigest()
state={'project_id':uid(2),'name':'Demo project revised'}; sh=hashlib.sha256(canon(state)).hexdigest()
push_ex={'schema_version':1,'dataset_id':uid(21),'device_id':uid(22),'request_id':uid(23),'changes':[chg]}
result_ex={'schema_version':1,'request_id':uid(23),'dataset_id':uid(21),'results':[{'change_id':uid(20),'status':'Applied','sequence':51,'versions':[{'aggregate_kind':'Portfolio','aggregate_id':uid(2),'server_revision':5,'state_hash':sh}],'error_code':None}],'watermark':51}
pull_ex={'schema_version':1,'dataset_id':uid(21),'device_id':uid(24),'after_cursor':50,'limit':100}
pull_result_ex={'schema_version':1,'dataset_id':uid(21),'after_cursor':50,'next_cursor':51,'watermark':51,'has_more':False,'changes':[{'sequence':51,'change_id':uid(20),'origin_device_id':uid(22),'committed_at':now,'postimages':[{'aggregate_kind':'Portfolio','aggregate_id':uid(2),'server_revision':5,'state_hash':sh,'state':state}]}]}
ack_ex={'schema_version':1,'dataset_id':uid(21),'device_id':uid(24),'cursor':51}
examples=dict(zip(schemas,[man,rep,context_ex,prop,push_ex,result_ex,pull_ex,pull_result_ex,ack_ex]))
for n,v in examples.items():
 Draft202012Validator(schemas[n],format_checker=FormatChecker()).validate(v); (E/(n+'.json')).write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n')
neg=[('agent-report','extra property',lambda v:v.update(execute='anything')),('agent-report','invalid source',lambda v:v.update(source='Unknown')),('agent-report','invalid UTC',lambda v:v.update(created_at='2026-12-07T21:00:00+07:00')),('agent-report','negative effort',lambda v:v.update(estimate_remaining=-1)),('agent-report','invalid task UUID',lambda v:v.update(task_id='T010')),('project-manifest','unsupported version',lambda v:v.update(schema_version=2)),('project-manifest','zero weight',lambda v:v['tasks'][0].update(weight=0)),('task-context','missing revision',lambda v:v.pop('base_revision')),('ai-proposal','unsupported op',lambda v:v['changes'][0].update(op='AcceptTask')),('ai-proposal','extra deadline field',lambda v:v['changes'][0].update(deadline='2026-12-31')),('sync-push','empty batch',lambda v:v.update(changes=[])),('sync-push','unknown command',lambda v:v['changes'][0].update(command_type='ExecuteSql')),('sync-pull','oversized page',lambda v:v.update(limit=101)),('sync-ack','negative cursor',lambda v:v.update(cursor=-1)),('sync-push-result','bad status',lambda v:v['results'][0].update(status='Done')),('sync-pull-result','negative sequence',lambda v:v['changes'][0].update(sequence=-1))]
for n,label,f in neg:
 v=copy.deepcopy(examples[n]);f(v);assert not Draft202012Validator(schemas[n],format_checker=FormatChecker()).is_valid(v),(n,label)
report_text=f'PASS: {len(schemas)} schema definitions; {len(examples)} positive fixtures; {len(neg)} negative fixtures.\nShape validation only; semantic validation, Git, Windows filesystem, HTTP, and cloud execution not tested.\n'
(p/'VALIDATION.txt').write_text(report_text);print(report_text)
