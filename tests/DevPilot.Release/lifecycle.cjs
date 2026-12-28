const {chromium}=require("playwright-core");
const {spawn}=require("node:child_process");
const {once}=require("node:events");
const fs=require("node:fs"),path=require("node:path"),assert=require("node:assert/strict");
const dir=process.argv[2];
assert(!fs.existsSync(path.join(dir,"test-workspace")), "Use a fresh test build.");
const host=spawn("dotnet",["DevPilot.Web.dll","--test-web"],{cwd:dir});
let browser;
(async()=>{
 try{
  const url=await new Promise((resolve,reject)=>{
   host.stdout.on("data",d=>{const match=d.toString().match(/Test host (127\.0\.0\.1:\d+)/);if(match) resolve("http://"+match[1])});
   host.on("exit",c=>reject(Error("host exit "+c)));
  });
  browser=await chromium.launch({channel:"msedge",headless:true});
  const page=await browser.newPage();
  page.setDefaultTimeout(5000);
  await page.goto(url);
  const click=s=>page.click(s);
  const fill=(name,value)=>page.fill('[name="'+name+'"]',value);
  const save=async()=>{await click("form .primary");await page.waitForSelector("form",{state:"detached"})};
  const transition=async(target)=>{
   await click('[data-target="'+target+'"]');
   if(await page.locator('[name=reason]').count())await fill('reason','DP14 lifecycle');
   if(await page.locator('[name=nextReviewDate]').count())await fill('nextReviewDate',new Date().toISOString().slice(0,10));
   await page.check('[name=confirmed]');
   await save();
   assert.equal(await page.locator(".panel-head .badge").innerText(),target);
  };
  await click('[data-edit=add]');
  await fill("code","DP14");
  await fill("name","DP14 lifecycle");
  await fill("goal","Test fixture");
  const repo=path.join(dir,"source");
  fs.mkdirSync(repo);
  await fill("repoPath",repo);
  await save();
  await transition("Active");
  const api="/api/projects/"+(await (await fetch(url+"/api/projects")).json())[0].id;
  const read=async p=>(await fetch(url+p)).json();
  const session=await read("/api/session");
  const post=async(p,body)=>page.evaluate(async([p,body,csrf])=>(await fetch(p,{method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(body)})).status,[p,body,session.csrf]);
  const inbox=async()=>(await read("/api/reminders")).items;
  await transition("Paused");
  assert.deepEqual((await inbox()).map(r=>r.rule),["Paused"]);
  await transition("Active");
  assert.deepEqual(await inbox(),[]);
  await transition("Archived");
  assert(await page.locator("[data-edit=edit]").isDisabled());
  assert.equal(await post(api+"/activity",{commandId:crypto.randomUUID(),revision:(await read(api)).revision,text:"Denied"}),409);
  await transition("Active");
  await click('[data-target=Completed]');
  await page.check('[name=confirmed]');
  await click("form .primary");
  await page.waitForSelector("output:not(:empty)");
  await click("[data-cancel]");
  console.log("PASS pause, review reminder, resume, archive, read-only, restore, empty completion guard");
  for(const invalid of ["../outside.json","C:\\x.json","..\\a.json","file.json:stream"]){
    assert.equal(await post(api+"/sources",{commandId:crypto.randomUUID(),revision:(await read(api)).revision,path:invalid,enabled:true,trusted:true}),409);
  }
  const file=path.join(repo,"event.json");
  const event={schemaVersion:1,projectId:(await read(api)).id,code:"TEST",state:"Review",eventAt:"2026-01-01T00:00:00Z"};
  fs.writeFileSync(file,JSON.stringify(event));
  const mtime=1700000000;
  fs.utimesSync(file,mtime,mtime);
  assert.equal(await post(api+"/sources",{commandId:crypto.randomUUID(),revision:(await read(api)).revision,path:"event.json",enabled:true,trusted:false}),200);
  const scan=async()=>{assert.equal(await post(api+"/scan"),200);return read(api+"/sources")};
  const before=await scan();
  fs.writeFileSync(file,JSON.stringify({...event,code:"NEXT"}));
  fs.utimesSync(file,mtime,mtime);
  assert.deepEqual(await scan(),before);
  fs.utimesSync(file,mtime+1,mtime+1);
  assert.equal((await scan()).observations.length,2);
  console.log("PASS unsafe path rejection; confirmed same length/mtime bypasses scan until mtime changes");
 }finally{if(browser)await browser.close();const exit=once(host,"exit");host.stdin.end();await exit}
})().catch(e=>{console.error(e);process.exitCode=1});
