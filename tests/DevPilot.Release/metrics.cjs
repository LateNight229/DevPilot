const fs=require("node:fs"),path=require("node:path"),assert=require("node:assert/strict");
const {spawn,execFileSync}=require("node:child_process"),{once}=require("node:events");
const dir=process.argv[2], file=path.join(dir,"source","updates.jsonl"), db=path.join(dir,"test-workspace","workspace.db");
const sql=code=>execFileSync("python",["-c","import sqlite3,sys;db=sqlite3.connect(sys.argv[1]);"+code,db],{encoding:"utf8"}).trim();
const hash=()=>require("node:crypto").createHash("sha256").update(fs.readFileSync(file)).digest("hex");
const count=()=>Number(sql("print(db.execute('select count(*) from dp11_observation').fetchone()[0])"));
const wait=ms=>new Promise(r=>setTimeout(r,ms));
const proc=spawn("dotnet",["DevPilot.Web.dll","--test-web"],{cwd:dir});
const measure=()=>JSON.parse(execFileSync("pwsh",["-NoProfile","-Command","Get-Process -Id "+proc.pid+" | Select-Object CPU,WorkingSet64,PrivateMemorySize64 | ConvertTo-Json"],{encoding:"utf8"}));
(async()=>{
 try{
  await new Promise(resolve=>proc.stdout.on("data",s=>{if(s.toString().includes("Test host"))resolve()}));
  await wait(1800);
  const old=count(), before=measure(), start=Date.now();
  const event=JSON.parse(fs.readFileSync(file,"utf8").trim());
  const events=Array.from({length:100},(_,i)=>({...event,eventId:"metric-"+i,state:"Done",eventAt:new Date().toISOString()}));
  fs.appendFileSync(file,events.map(e=>JSON.stringify(e)).join("\n")+"\n");
  const expected=hash();
  const deadline=Date.now()+40000;
  while(count()===old&&Date.now()<deadline)await wait(1000);
  assert.equal(count(),old+100);
  const after=measure(), end=Date.now();
  console.log(JSON.stringify({before,after,seconds:(end-start)/1000,cpuSeconds:after.CPU-before.CPU,events:count()-old,hash:expected}));
  await wait(31000);
  const idle=measure();
  assert.equal(count(),old+100);
  assert.equal(hash(),expected);
  console.log(JSON.stringify({idle,seconds:(Date.now()-end)/1000,cpuSeconds:idle.CPU-after.CPU,hash:hash()}));
 }finally{const exit=once(proc,"exit");proc.stdin.end();await exit}
})().catch(e=>{console.error(e);process.exitCode=1});
