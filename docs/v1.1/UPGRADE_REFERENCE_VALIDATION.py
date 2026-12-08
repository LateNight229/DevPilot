#!/usr/bin/env python3
"""Synthetic file-based SQLite validation. Never targets an existing database or launches agents."""
import argparse, hashlib, json, sqlite3, tempfile, zipfile
from pathlib import Path
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser(); ap.add_argument('--root',type=Path,default=P.parent); ap.add_argument('--report',type=Path); args=ap.parse_args()
root=args.root; aw=root/'projectos_v1.1'; results=[]
def check(name, fn):
    try:
        assert fn(), 'condition false'
        results.append({'id':f'AW-UP-REF-{len(results)+1:02d}','name':name,'status':'PASS'})
    except Exception as e: results.append({'id':f'AW-UP-REF-{len(results)+1:02d}','name':name,'status':'FAIL','detail':str(e)})
def sha(b): return hashlib.sha256(b).hexdigest()
def healthy(db): return db.execute('PRAGMA integrity_check').fetchall()==[('ok',)] and not db.execute('PRAGMA foreign_key_check').fetchall()
def objects(db): return db.execute("SELECT type,name,tbl_name,sql FROM sqlite_master WHERE name NOT LIKE 'sqlite_%' ORDER BY type,name").fetchall()
def tables(db): return [x[1] for x in objects(db) if x[0]=='table']
def snapshot(db, names):
    return {n:sorted(db.execute('SELECT * FROM "'+n+'"').fetchall(),key=repr) for n in names}
def weight(db):
    # Fixture-specific arithmetic, not an implementation of Core Progress Engine.
    return db.execute("SELECT SUM(CASE WHEN t.status='Done' THEN l.weight ELSE 0 END),SUM(l.weight) FROM plan_leaf l JOIN task t ON t.id=l.task_id").fetchone()
def ins(db,t,**x): db.execute(f'INSERT INTO {t} ({",".join(x)}) VALUES ({",".join("?" for _ in x)})',tuple(x.values()))
def fixture(db):
    ins(db,'workspace',id='w',name='Synthetic workspace',created_at=1)
    ins(db,'device',id='d',workspace_id='w',label='d',registered_at=1)
    ins(db,'project',id='p',workspace_id='w',code='p',name='Synthetic project',lifecycle='Active',created_at=1,updated_at=1)
    ins(db,'work_node',id='m',project_id='p',kind='Milestone',created_at=1)
    ins(db,'milestone',id='m',project_id='p',code='M0',title='Demo')
    for t,s in [('t','Ready'),('done','Done')]:
        ins(db,'work_node',id=t,project_id='p',kind='Task',created_at=1)
        ins(db,'task',id=t,project_id='p',milestone_id='m',code=t,title=t,status=s,remaining_minutes=0 if s=='Done' else 120,created_at=1,updated_at=1)
    ins(db,'plan_revision',id='b0',project_id='p',version=1,kind='Baseline',status='Approved',reason='fixture',created_at=1,approved_at=2,approved_by='owner')
    ins(db,'plan_head',project_id='p',original_baseline_id='b0',selected_baseline_id='b0',current_plan_id='b0')
    ins(db,'plan_milestone',id='pm',plan_revision_id='b0',project_id='p',milestone_id='m',timezone='Asia/Ho_Chi_Minh',weight_mode='EffortMinutes',acceptance_spec='{}')
    ins(db,'plan_leaf',id='pl1',plan_milestone_id='pm',project_id='p',task_id='done',weight=120,deliverable_spec='{}')
    ins(db,'plan_leaf',id='pl2',plan_milestone_id='pm',project_id='p',task_id='t',weight=240,deliverable_spec='{}')
    ins(db,'criterion',id='ac',node_id='done',code='AC01')
    ins(db,'criterion_revision',id='acr',criterion_id='ac',version=1,statement='done',created_at=1,reason='fixture')
    ins(db,'acceptance',id='accept',node_id='done',node_revision=0,plan_revision_id='b0',accepted_at=3,actor='owner',reason='fixture',command_id='core-accept')
    ins(db,'evidence',id='ev',node_id='done',kind='Test',safe_ref='verified-test',verification_state='Verified',recorded_at=3,verified_at=3)
    ins(db,'acceptance_result',id='acr-res',acceptance_id='accept',criterion_revision_id='acr',result='Pass',evidence_refs='["ev"]',recorded_at=3)
    ins(db,'work_session',id='human',device_id='d',node_id='done',status='Stopped',work_kind='Execution',timezone='Asia/Ho_Chi_Minh',started_at=1,ended_at=60001)
    ins(db,'session_segment',id='seg',session_id='human',kind='Active',start_at=1,end_at=60001,elapsed_seconds=60,confirmed=1)
    ins(db,'checkpoint',id='cp',project_id='p',node_id='done',session_id='human',created_at=1)
    ins(db,'checkpoint_revision',id='cpr',checkpoint_id='cp',version=1,status='Confirmed',summary='done',completed='[]',remaining='[]',blockers='[]',decisions='[]',next_action='review',context_refs='[]',source='Owner',created_at=1,confirmed_at=3,confirmed_by='owner')
    ins(db,'agent_report',id='legacy',project_id='p',node_id='done',external_report_id='legacy-1',schema_version=1,content_hash='h',source='File',received_at=1,status='PendingReview',reason_codes='[]')
    ins(db,'sync_binding',workspace_id='w',cloud_user_id='synthetic',remote_dataset_id='synthetic',state='Offline',connected_at=1)
    ins(db,'sync_outbox',id='o',workspace_id='w',aggregate_kind='Task',aggregate_id='t',base_server_revision=2,local_revision=3,payload='{}',payload_hash=sha(b'{}'),status='Pending',created_at=1)
    ins(db,'sync_cursor',workspace_id='w',device_id='d',cursor=42,updated_at=1)
    ins(db,'tombstone',id='ts',workspace_id='w',entity_kind='Task',entity_id='deleted-fixture',deleted_at=1,retain_until=999,reason='fixture')
    db.commit()

def parity(zipname, base):
    with zipfile.ZipFile(root/zipname) as z:
        return all(z.read(n)==(base/Path(n).name).read_bytes() for n in z.namelist() if n.startswith('docs/'))
for z in ['PROJECT_OS_DESIGN_V1.zip','PROJECT_OS_SHARED_DESIGN.zip','PROJECT_OS_V1_1_ERD_PACK.zip','PROJECT_OS_V1_1_INTEGRATION_PACK.zip']:
    check('ZIP CRC '+z, lambda z=z: zipfile.ZipFile(root/z).testzip() is None)
check('Ten original Core docs byte-identical',lambda:parity('PROJECT_OS_DESIGN_V1.zip',root))
check('Three shared docs byte-identical',lambda:parity('PROJECT_OS_SHARED_DESIGN.zip',root/'projectos_shared_design'))
base=(root/'ERD_REFERENCE_SQLITE.sql').read_text(); ext=(aw/'ERD_EXTENSION_SQLITE.sql').read_text()
with tempfile.TemporaryDirectory(prefix='projectos-upgrade-reference-') as d:
    d=Path(d)
    live=sqlite3.connect(d/'core.db'); live.executescript(base); live.execute('PRAGMA journal_mode=WAL'); fixture(live)
    names=tables(live); original=snapshot(live,names); ddl=objects(live); w=weight(live)
    check('Healthy populated 70-table Core fixture in WAL',lambda:len(names)==70 and healthy(live) and live.execute('PRAGMA journal_mode').fetchone()[0]=='wal')
    backup=sqlite3.connect(d/'pre-upgrade.db'); live.backup(backup)
    check('SQLite backup captures committed WAL data',lambda:healthy(backup) and snapshot(backup,names)==original and objects(backup)==ddl)
    live.executescript(ext)
    check('Additive schema 70 + 41 tables',lambda:len(tables(live))==111 and set(names)<=set(tables(live)))
    check('All original schema objects and rows preserved',lambda:[x for x in objects(live) if not x[1].startswith('aw_')]==ddl and snapshot(live,names)==original)
    check('Fixture progress arithmetic 120/360 unchanged',lambda:weight(live)==w==(120,360))
    check('Pending sync and cursor/tombstone preserved',lambda:all(snapshot(live,[n])[n]==original[n] for n in ['sync_binding','sync_outbox','sync_cursor','tombstone']))
    check('No AW runtime authority or execution rows seeded',lambda:all(live.execute('SELECT COUNT(*) FROM '+n).fetchone()==(0,) for n in tables(live) if n.startswith('aw_') and n!='aw_schema_info'))
    check('Migrated DB integrity and FK',lambda:healthy(live))
    live.close(); live=sqlite3.connect(d/'core.db'); live.execute('PRAGMA foreign_keys=ON')
    check('Reopen persisted migrated DB without data changes',lambda:healthy(live) and len(tables(live))==111 and snapshot(live,names)==original)
    def rerun():
        old=objects(live)
        try: live.executescript(ext)
        except sqlite3.Error:
            live.rollback(); return objects(live)==old and snapshot(live,names)==original
        return False
    check('Reference migration rerun rejected without data change',rerun)
    fault=sqlite3.connect(d/'fault.db'); backup.backup(fault); fault.execute('PRAGMA foreign_keys=ON')
    def fail_mid():
        try: fault.executescript(ext.replace('CREATE TABLE aw_runtime_control (','CREATE TABLE aw_runtime_control (INVALID SQL HERE,',1))
        except sqlite3.Error:
            fault.rollback(); return objects(fault)==ddl and snapshot(fault,names)==original and healthy(fault)
        return False
    check('Injected mid-DDL error rolls back earlier marker',fail_mid)
    restore=sqlite3.connect(d/'restore.db'); backup.backup(restore); restore.execute('PRAGMA foreign_keys=ON')
    check('Pre-upgrade backup restores original schema and all rows',lambda:healthy(restore) and objects(restore)==ddl and snapshot(restore,names)==original)
    check('Original backup still intact after successful and failed migration',lambda:healthy(backup) and objects(backup)==ddl and snapshot(backup,names)==original)
    for c in [live,backup,fault,restore]: c.close()
report={'scope':'Archive parity and synthetic file-based SQLite reference checks only; all actual application AW-UP tests NOT_RUN','sqlite_version':sqlite3.sqlite_version,'passed':sum(r['status']=='PASS' for r in results),'total':len(results),'tests':results}
print(json.dumps(report,ensure_ascii=False,indent=2))
if args.report: args.report.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
raise SystemExit(0 if report['passed']==report['total'] else 1)
