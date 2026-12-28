import ctypes, hashlib, json, pathlib, sqlite3, sys
root=pathlib.Path(sys.argv[1]).resolve()
target=pathlib.Path(sys.argv[2]).resolve()
target.mkdir(exist_ok=True)
if any((target / name).exists() for name in ("backup.db", "test-workspace", "inventory.json")):
    raise FileExistsError("Use an empty restore target.")
src=root/'test-workspace'/'workspace.db'
backup=target/'backup.db'
restore=target/'test-workspace'/'workspace.db'
restore.parent.mkdir(exist_ok=True)
dll=ctypes.CDLL(str(target/'runtimes/win-x64/native/e_sqlite3.dll'))
dll.sqlite3_libversion.restype=ctypes.c_char_p
print('bundled sqlite',dll.sqlite3_libversion().decode())
def native_check(path):
    handle=ctypes.c_void_p()
    if dll.sqlite3_open_v2(str(path).encode(),ctypes.byref(handle),1,None)!=0:
        raise RuntimeError("Cannot open database for verification.")
    rows=[]
    @ctypes.CFUNCTYPE(ctypes.c_int,ctypes.c_void_p,ctypes.c_int,ctypes.POINTER(ctypes.c_char_p),ctypes.c_void_p)
    def collect(_,n,columns,names):
        rows.append(columns[0])
        return 0
    try:
        status = dll.sqlite3_exec(handle,b"PRAGMA integrity_check; PRAGMA foreign_key_check;",collect,None,None)
        if status != 0 or rows != [b"ok"]:
            raise RuntimeError(f"Integrity or FK check failed: {rows}")
    finally:
        dll.sqlite3_close(handle)
def check(db):
    native_check(db.execute('pragma database_list').fetchone()[2])
    assert not db.execute('select id from audit_event where (before_json is not null and not json_valid(before_json)) or (after_json is not null and not json_valid(after_json))').fetchall()
    assert not db.execute('pragma foreign_key_check').fetchall()
    return db.execute('pragma user_version').fetchone()[0]
def inventory(db):
    result={}
    for name,sql in db.execute("select name,sql from sqlite_schema where type='table' order by name"):
        rows=sorted(map(repr,db.execute('select * from "'+name+'"')))
        result[name]=(sql,len(rows),hashlib.sha256(repr(rows).encode()).hexdigest())
    return result
def copy(src,dst):
    with sqlite3.connect(src.as_uri()+'?mode=ro',uri=True) as db, sqlite3.connect(dst) as dest:
        check(db)
        db.backup(dest)
        assert inventory(db)==inventory(dest)
        assert check(dest)==9
        return inventory(db)
inv=copy(src,backup)
if inv != copy(backup,restore):
    raise RuntimeError("Inventory differs after restore.")
with sqlite3.connect(restore) as db:
    print('v9 backup/restore verified',len(inv),'tables',sum(x[1] for x in inv.values()),'rows')
    print('workspace',db.execute('select id from workspace').fetchone()[0])
    print('hash',hashlib.sha256(backup.read_bytes()).hexdigest())
    print('open reminders',db.execute('select count(*) from dp13_reminder where closed_at is null').fetchone()[0])
    print('collector',db.execute('select count(*) from dp11_observation').fetchone()[0])
    assert not db.execute('select project_id,task_id,rule from dp13_reminder where closed_at is null group by 1,2,3 having count(*)>1').fetchall()
    assert not db.execute('select task_id from dp07_acceptance where invalidated_at is null group by 1 having count(*)>1').fetchall()
    assert not db.execute('select id from audit_event group by id having count(*)>1').fetchall()
    print('audit',db.execute('select count(*) from audit_event').fetchone()[0])
    print('receipts',db.execute('select count(*) from command_receipt').fetchone()[0])
    (target/'inventory.json').write_text(json.dumps(inv))
