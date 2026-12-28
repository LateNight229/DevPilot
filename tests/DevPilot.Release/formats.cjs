const fs=require("node:fs"),path=require("node:path"),assert=require("node:assert/strict");
const {spawn,execFileSync}=require("node:child_process"),{once}=require("node:events");
const {chromium}=require("playwright-core");
const dir=process.argv[2], repo=path.join(dir,"source");
const proc=spawn("dotnet",["DevPilot.Web.dll","--test-web"],{cwd:dir});
(async()=>{
 let browser;
 try{
  const url=await new Promise(resolve=>proc.stdout.on("data",s=>{const m=s.toString().match(/Test host (127\.0\.0\.1:\d+)/);if(m)resolve("http://"+m[1])}));
  browser=await chromium.launch({channel:"msedge",headless:true});
  const page=await browser.newPage();
  await page.goto(url);
  await page.waitForSelector("#health:not(:empty)");
  const result=await page.evaluate(async()=>{
    const get=async path=>(await fetch(path)).json();
    const session=await get("/api/session");
    const api="/api/projects/"+(await get("/api/projects"))[0].id;
    const p=await get(api);
    const send=async(path,body)=>await fetch(api+path,{method:"POST",headers:{"X-DevPilot-CSRF":session.csrf,"Content-Type":"application/json"},body:JSON.stringify(body)});
    for(const path of ["report.md","task.json","roadmap.json","bad.json","missing.json"]){
      const r=await send("/sources",{commandId:crypto.randomUUID(),revision:(await get(api)).revision,path,enabled:true,trusted:path!=="task.json"});
      if(!r.ok)throw Error(await r.text());
    }
    return {api,p,roadmap:await get(api+"/roadmap")};
  });
  const {p,api,roadmap}=result;
  const leaf=p.leaves.find(t=>t.code==="COLLECT");
  const evt={projectId:p.id,schemaVersion:1,code:leaf.code,state:"Done",eventAt:new Date().toISOString()};
  fs.writeFileSync(path.join(repo,"task.json"),JSON.stringify({...evt,state:"Blocked"}));
  fs.writeFileSync(path.join(repo,"report.md"),"Report\n\x60\x60\x60json\n"+JSON.stringify(evt)+"\n\x60\x60\x60\n");
  fs.writeFileSync(path.join(repo,"roadmap.json"),JSON.stringify(roadmap));
  fs.writeFileSync(path.join(repo,"bad.json")," ".repeat(1048577));
  const get=async()=>await page.evaluate(async api=>{
    const session=await (await fetch("/api/session")).json();
    const r=await fetch(api+"/scan",{method:"POST",headers:{"X-DevPilot-CSRF":session.csrf}});
    if(!r.ok)throw Error(await r.text());
    return (await fetch(api+"/sources")).json();
  },api);
  const result2=await get();
  console.log(result2.sources.map(s=>[s.path,s.error]));
  assert.equal(result2.sources.find(s=>s.path==="bad.json").error,"Invalid");
  assert.equal(result2.sources.find(s=>s.path==="missing.json").error,"Unreadable");
  assert(result2.observations.some(o=>o.parser===".md/1"&&o.result==="Protected"));
  assert(result2.observations.some(o=>o.parser===".json/1"&&o.result==="Observed"&&o.state==="Blocked"));
  assert(result2.observations.some(o=>o.locator==="$.tasks[0]"&&o.result==="Observed"));
  assert.deepEqual(await get(),result2);
  assert.deepEqual(await (await page.request.get(url+api)).json().then(x=>x.leaves),p.leaves);
  console.log("DP11 formats, read-only, untrusted, error, unchanged OK");
 }finally{if(browser)await browser.close();const exit=once(proc,"exit");proc.stdin.end();await exit}
})().catch(e=>{console.error(e);process.exitCode=1});
