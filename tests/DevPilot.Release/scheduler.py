import pathlib, sqlite3, subprocess, sys, time, shutil, tempfile
source = pathlib.Path(sys.argv[1]).resolve()
folder = pathlib.Path(tempfile.mkdtemp(prefix="DP14-scheduler-"))
shutil.copytree(source, folder, dirs_exist_ok=True, ignore=shutil.ignore_patterns("test-workspace", "source", "backup.db"))
(folder / "test-workspace").mkdir()
shutil.copyfile(source / "backup.db", folder / "test-workspace" / "workspace.db")
file = folder / "test-workspace" / "workspace.db"
def query(sql, args=()):
    with sqlite3.connect(file) as db:
        return db.execute(sql,args).fetchall()
project, = query("select id from project where lifecycle='Active' order by name limit 1")[0]
query("update dp11_source set enabled=0")
query("update dp13_reminder set closed_at=? where rule='Inactivity' and closed_at is null", (int(time.time()*1000),))
query("update dp13_settings set inactivity=1")
query("update project set updated_at=? where id=?", (int(time.time()*1000)-86400000+25000,project))
with subprocess.Popen(["dotnet","DevPilot.Web.dll","--test-web"],cwd=folder,stdin=subprocess.PIPE,
                      stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True) as host:
    try:
        for line in host.stdout:
            if "Test host" in line: break
        else: raise RuntimeError("Web host did not start")
        start = time.monotonic()
        sql = "select id,due_at,closed_at from dp13_reminder where project_id=? and rule='Inactivity' and closed_at is null"
        assert not query(sql,(project,))
        print("Scheduler host started; no HTTP traffic; rule becomes due in 25s or less",flush=True)
        while time.monotonic() - start < 930:
            rows = query(sql,(project,))
            if rows:
                elapsed = time.monotonic()-start
                assert len(rows)==1 and rows[0][2] is None and 895 <= elapsed <= 930,(elapsed,rows)
                print(f"PASS elapsed={elapsed:.3f}s rows={rows}",flush=True)
                break
            time.sleep(2)
        else: raise RuntimeError("Reminder absent after 930s")
    finally:
        host.stdin.close()
        host.wait(timeout=15)
