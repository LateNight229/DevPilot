import sqlite3, pathlib, sys, json, hashlib
base=pathlib.Path(sys.argv[1])
new=pathlib.Path(sys.argv[2])
paths=[base/'backup/workspace.db',base/'restore/workspace.db',new/'workspace.db']
def inventory(path):
    with sqlite3.connect(path.as_uri()+'?mode=ro',uri=True) as db:
        assert db.execute("pragma integrity_check").fetchall()==[("ok",)]
        assert not db.execute('pragma foreign_key_check').fetchall()
        tables={n:(sql,sorted(map(repr,db.execute('select * from "'+n+'"')))) for n,sql in db.execute("select name,sql from sqlite_schema where type='table'")}
        return db.execute("pragma user_version").fetchone()[0], tables
source,restore,migrated=map(inventory,paths)
assert source==restore and source[0]==8 and migrated[0]==9
assert all(migrated[1][k]==v for k,v in source[1].items())
manifest=json.loads((base/'backup/manifest.json').read_text(encoding='utf-8-sig'))
assert hashlib.sha256(paths[0].read_bytes()).hexdigest().upper()==manifest['Sha256']
mapping=[json.loads(line) for line in (new/'mapping.jsonl').read_text(encoding='utf-8-sig').splitlines()]
assert mapping[0]['source']==manifest['Sha256']
print('v8/v9',len(source[1]),'tables',sum(len(v[1]) for v in source[1].values()),'rows preserved','mapping',len(mapping))
