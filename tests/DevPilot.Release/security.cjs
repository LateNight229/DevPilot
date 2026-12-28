const {chromium}=require('playwright-core');
const {spawn,spawnSync,execFileSync}=require('node:child_process');
const {once}=require('node:events');
const path=require('node:path'),assert=require('node:assert/strict'),fs=require('node:fs');
const dir=process.argv[2],db=path.join(dir,'test-workspace','workspace.db');
const sql=code=>JSON.parse(execFileSync('python',['-c','import sqlite3,json,sys;db=sqlite3.connect(sys.argv[1]);print(json.dumps('+code+'))',db],{encoding:'utf8'}));
let proc,url,browser,hold;
async function start(){
 proc=spawn('dotnet',['DevPilot.Web.dll','--test-web'],{cwd:dir});
 proc.stderr.pipe(process.stderr);
 url=await new Promise((resolve,reject)=>{
  proc.stdout.on('data',d=>{const match=d.toString().match(/Test host (127\.0\.0\.1:\d+)/);if(match)resolve('http://'+match[1])});
  proc.on('exit',c=>reject(Error('host exit '+c)));
 });
}
async function stop(crash=false){
 const exit=once(proc,'exit');
 if(crash) proc.kill();else proc.stdin.end();
 const [code]=await exit;
 if(!crash)assert.equal(code,0);
 proc=null;
}
(async()=>{
 try{
  assert(fs.existsSync(path.join(dir,"backup.db")), "Use a verified release fixture.");
  assert.deepEqual(sql("db.execute('select id from workspace').fetchall()"),
    JSON.parse(execFileSync("python",["-c","import sqlite3,json,sys;print(json.dumps(sqlite3.connect(sys.argv[1]).execute('select id from workspace').fetchall()))",path.join(dir,"backup.db")],{encoding:"utf8"})));
  await start();
  const second=spawnSync('dotnet',['DevPilot.Web.dll','--test-web'],{cwd:dir,timeout:8000,encoding:'utf8'});
  assert(second.status!==0&&second.stderr.includes('writer.lock'),second.stderr);
  const resp=await fetch(url+'/');
  assert.equal(resp.status,200);
  assert.match(resp.headers.get('content-security-policy'),/default-src 'self'/);
  assert.equal(resp.headers.get('x-content-type-options'),'nosniff');
  assert.equal(resp.headers.get('access-control-allow-origin'),null);
  const session=await fetch(url+'/api/session');
  const cookie=session.headers.get('set-cookie').split(';')[0];
  assert.match(session.headers.get('set-cookie'),/httponly/i);
  assert.match(session.headers.get('set-cookie'),/samesite=strict/i);
  const {csrf}=await session.json();
  const headers={Origin:url,Cookie:cookie,'X-DevPilot-CSRF':csrf,'Content-Type':'application/json'};
  for(const h of [{...headers,Origin:'https://invalid.example'},{...headers,Origin:''},{...headers,Cookie:''},{...headers,'X-DevPilot-CSRF':'invalid'},{...headers,'Sec-Fetch-Site':'cross-site'}]){
   assert.equal((await fetch(url+'/api/reminders/settings',{method:'POST',headers:h,body:'{}'})).status,403);
  }
  assert.equal((await fetch(url+'/api/projects',{headers:{Origin:'https://invalid.example'}})).status,403);
  assert.equal((await fetch(url+'/api/reminders/settings',{method:'POST',headers,body:JSON.stringify({deadline:0,stale:2,inactivity:3})})).status,400);
  const badHost=await new Promise((resolve,reject)=>require('node:http').get(url,{headers:{Host:'invalid.example'}},r=>resolve(r.statusCode)).on('error',reject));
  assert.equal(badHost,403);
  console.log('PASS loopback, second writer, Host, Origin, CSRF, cookie, CSP, CORS, invalid settings');
  browser=await chromium.launch({channel:'msedge',headless:true});
  const page=await browser.newPage({serviceWorkers:'block'});
  const requests=[],errors=[],outside=[];
  await page.route('**/*',r=>{const u=r.request().url();requests.push(u);if(new URL(u).origin!==url){outside.push(u);return r.abort()}return r.continue()});
  page.on('pageerror',e=>errors.push(e.message));
  await page.goto(url);
  await page.waitForSelector('[data-project]');
  const get=async path=>(await fetch(url+path)).json();
  const projects=await get('/api/projects');
  const rows=sql("db.execute('SELECT id,project_id,parent_id,kind FROM dp05_node').fetchall()");
  const states=new Map(sql("db.execute('SELECT task_id,state,content_revision FROM dp07_task').fetchall()").map(([id,state,rev])=>[id,[state,rev]]));
  const accepted=new Map(sql("db.execute('SELECT task_id,content_revision FROM dp07_acceptance WHERE invalidated_at IS NULL').fetchall()"));
  const parents=new Map(rows.map(([id,p,parent])=>[id,parent||p]));
  let groups=0,leaves=0;
  for(const p of projects){
   const data=await get('/api/projects/'+p.id);
   const nodes=rows.filter(r=>r[1]===p.id);
   assert.deepEqual(data.roadmap.map(n=>n.id).sort(),nodes.map(n=>n[0]).sort());
   const counts=new Map([[p.id,[0,0]]]);
   for(const [id,,,kind] of nodes)if(kind!=='Task') counts.set(id,[0,0]);
   const ids=[];
   for(const [id,,,kind] of nodes){
    if(kind!=='Task'||states.get(id)?.[0]==='Cancelled') continue;
    ids.push(id);
    const done=states.get(id)?.[0]==='Done'&&accepted.get(id)===states.get(id)[1];
    const leaf=data.leaves.find(v=>v.id===id);
    assert.equal(leaf.state,states.get(id)?.[0]||'To Do');
    assert.equal(leaf.acceptedAt!==null,done);
    for(let parent=parents.get(id);parent;parent=parents.get(parent)){
     const counter=counts.get(parent);counter[0]+=Number(done);counter[1]++;
    }
   }
   assert.deepEqual(data.leaves.map(l=>l.id).sort(),ids.sort());
   assert.equal(data.progress.length,counts.size);
   for(const g of data.progress)assert.deepEqual([g.accepted,g.total],counts.get(g.id));
   groups+=counts.size;leaves+=ids.length;
  }
  console.log('UUID oracle',projects.length,'projects',rows.length,'nodes',leaves,'leaves',groups,'rollups');
  for(const width of [390,1280,1920,2048,2560]){
   await page.setViewportSize({width,height:1000});
   for(const theme of ['light','dark']){
    if(await page.locator('html').getAttribute('data-theme')!==theme)await page.click('[data-theme-toggle]');
    for(let i=0;i<projects.length;i++){
     await page.click('[data-project="'+i+'"]');
     for(const view of ['projects','overview','roadmap','board','work','history','reminders','settings']){
      await page.click('[data-view="'+view+'"]');
      await page.waitForFunction(()=>!document.querySelector('#content').innerText.includes('Đang tải'));
      assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),view+' '+width);
     }
    }
   }
  }
  assert.deepEqual(outside,[]);assert.deepEqual(errors,[]);
  console.log('offline Edge',requests.length,'requests',projects.length*80,'views, 0 external requests / JS errors');
  const project=projects[0].id;
  const revision=(await get('/api/projects/'+project)).revision;
  const note={commandId:crypto.randomUUID(),revision,text:'DP14 crash recovery'};
  hold=spawn("python",["-c","import sys,sqlite3;db=sqlite3.connect(sys.argv[1]);db.execute('begin');db.execute('select count(*) from audit_event').fetchone();print('ready',flush=True);sys.stdin.read()",db]);
  await once(hold.stdout,"data");
  const send=()=>fetch(url+'/api/projects/'+project+'/activity',{method:'POST',headers,body:JSON.stringify(note)});
  assert.equal((await send()).status,200);
  const before=sql("db.execute('select count(*) from audit_event').fetchone()");
  assert(fs.existsSync(db+'-wal'));
  await stop(true);
  hold.stdin.end();
  hold=null;
  await start();
  assert.equal((await fetch(url+'/api/reminders/settings',{method:'POST',headers,body:'{}'})).status,403);
  const activity=await get('/api/projects/'+project+'/activity');
  assert.equal(activity.filter(e=>e.reason===note.text).length,1);
  assert.deepEqual(sql("db.execute('select count(*) from audit_event').fetchone()"),before);
  const updated=await fetch(url+'/api/session');
  headers.Cookie=updated.headers.get('set-cookie').split(';')[0];
  headers['X-DevPilot-CSRF']=(await updated.json()).csrf;headers.Origin=url;
  assert.equal((await send()).status,200);
  assert.deepEqual(sql("db.execute('select count(*) from audit_event').fetchone()"),before);
  console.log('PASS crash, restart, session rotation, replay');
 }finally{
  if(hold)hold.stdin.end();
  if(browser)await browser.close();
  if(proc)await stop();
 }
})().catch(e=>{console.error(e);process.exitCode=1});
