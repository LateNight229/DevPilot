let timeZone;
const localDay = value => new Date(value).toLocaleDateString("sv-SE",{timeZone});
const day = ago => new Date(Date.parse(localDay(Date.now()))-ago*86400000).toISOString().slice(0,10);
const workTime = at => at==null?"Unknown":new Date(at).toLocaleString("vi-VN",{timeZone});
const settings = {deadline:3, inactivity:3, stale:2, backup:"Tắt"};
const projects = [];
const columns = ["To Do","In Progress","Review","Done"];

let acceptanceDates = {};
function projectData(project,id) {
 const rollups=new Map(project.progress.map(g=>[g.id,g]));
 const tasks=project.leaves.map(t=>{
   const entry=acceptanceDates[project.id]?.[t.id];
   const milestoneDate=entry && entry.at===t.acceptedAt && /^\d{4}-\d{2}-\d{2}$/.test(entry.day)?entry:null;
   return {...t,name:t.title,status:t.state||"Unknown",milestoneDate,
     date:milestoneDate?.day??(t.acceptedAt===null?null:localDay(t.acceptedAt))};
 });
 return {...project,uuid:project.id,id,tasks,rollups,summary:rollups.get(project.id)};
}
const $=id=>document.getElementById(id);
let selected=0,view="overview",period=14,chosenDate=null,csrf;
const esc=s=>String(s).replace(/[&<>"']/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
const count=(p,s)=>p.tasks.filter(t=>t.status===s).length;
function pct({summary:{accepted,total}}) {
 if(!total) return 0;
 if(accepted===total) return 100;
 return Math.min(999,Math.round(accepted*1000/total))/10;
}
const percent=p=>p.summary.total?pct(p)+"%":"N/A";
const bar=p=>`<div class="bar-track" role="progressbar" aria-label="Accepted tasks" aria-valuenow="${pct(p)}" aria-valuemin="0" aria-valuemax="100"><div class="bar-fill"></div></div>`;
const badge=s=>`<span class="badge ${({"Done":"green","In Progress":"blue","Review":"amber","Active":"green"})[s]||""}">${esc(s)}</span>`;
function renderFeed(){
 const search=$("project-search").value.toLowerCase(), filter=$("project-filter").value;
 const filtered=projects.filter(p=>(p.name+" "+p.code).toLowerCase().includes(search)&&(filter==="all"||p.state===filter));
 $("project-count").textContent=filtered.length+" / "+projects.length;
 $("feed").innerHTML=filtered.length?filtered.map(p=>`<button class="feed-card ${p.id===selected?"active":""}" data-project="${p.id}" aria-pressed="${p.id===selected}"><span class="feed-main"><b>${esc(p.name)}</b><small>${progress(p)} Done · ${percent(p)}</small>${bar(p)}</span>${badge(p.state)}</button>`).join(""):"<p class='muted'>Không tìm thấy dự án.</p>";
 updateBars();
}
function updateBars(){
 document.querySelectorAll(".bar-track").forEach(track=>{
   track.firstElementChild.style.width=track.getAttribute("aria-valuenow")+"%";
 });
}
function heading(p,t,sub=""){return `<div class="panel-head"><div><h2>${esc(t)}</h2><span class="panel-sub">${esc(p.name)}${sub?" · "+esc(sub):""}</span></div>${badge(p.state)}</div>`}

const progress = ({summary}) => summary.accepted+"/"+summary.total;
const taskLabel = t => esc(t.code)+" · "+esc(t.name);
const warning = t => t.blocker ? '<span class="badge amber">Blocked</span> '+esc(t.blocker) : "";
const list = tasks => tasks.map(t=>`<div class="tree-row"><span>${taskLabel(t)} <small>${warning(t)}</small></span>${badge(t.status)}</div>`).join("") || "Không có task";

function phases(p) {
 return roadmapGroups(p).map(group=>({...group,title:esc(group.title)}));
}

function groupProgress(title,group) {
 return `<span class="group-label"><strong>${title}</strong>
 <span>${progress(group)} · ${percent(group)}</span></span>${bar(group)}`;
}

function board(p) {
 return `<div class="board">${columns.map(s=>`<div class="board-column">
 <div class="row">${badge(s)}<small>${count(p,s)}</small></div>
 <div class="board-stack" tabindex="0" role="region" aria-label="${s}">
 ${p.tasks.filter(t=>t.status===s).map(t=>`<div class="board-card" data-card-id="${t.id}" draggable="${taskMoves(p,t).length>0}"><small class="mono">${esc(t.code)}</small>
 <p>${esc(t.name)}</p>${warning(t)}${t.date||""}<div class="project-actions">${taskControls(p,t,true)}</div></div>`).join("")}</div></div>`).join("")}</div>`;
}

$("content").addEventListener("dragstart",event=>{
 const card=event.target.closest("[data-card-id]");
 if(!card?.draggable) return;
 event.dataTransfer.setData("application/x-devpilot-task",card.dataset.cardId);
 event.dataTransfer.effectAllowed="move";
});
function dropColumn(event) {
 if(!event.dataTransfer.types.includes("application/x-devpilot-task")) return;
 return event.target.closest(".board-column")?.querySelector(".board-stack").getAttribute("aria-label");
}
$("content").addEventListener("dragover",event=>{
 if(dropColumn(event)) event.preventDefault();
});
$("content").addEventListener("drop",event=>{
 const target=dropColumn(event);
 if(!target) return;
 event.preventDefault();
 const p=projects[selected];
 const taskId=event.dataTransfer.getData("application/x-devpilot-task");
 const task=p.tasks.find(t=>t.id===taskId);
 const move=task&&taskMoves(p,task).find(([column])=>column===target);
 if(move) openDecision(p,{taskId,taskAction:move[1]});
});

function details(p) {
 const next=p.tasks.find(t=>t.id===p.profile.nextTaskId && t.status==="To Do");
 const targets={Draft:["Active","Archived"],Active:["Paused","Completed","Archived"],
   Paused:["Active","Completed","Archived"],Completed:["Active","Archived"],Archived:[p.previous]};
 return `<div class="project-actions"><button data-edit="add">Add Project</button>
 <button data-edit="edit" ${p.state==="Archived"?"disabled":""}>Edit Project</button>
 <button disabled>Import Roadmap</button>
 ${targets[p.state].map(t=>`<button data-target="${t}">${p.state==="Archived"?"Restore":p.state==="Completed"&&t==="Active"?"Reopen":t}</button>`).join("")}</div>
 <div class="project-summary"><div class="stat"><h3>Thông tin · ${esc(p.code)}</h3>
 <p>${esc(p.description||"")}</p>${p.tags.map(badge).join(" ")}
 <h3>Mục tiêu</h3><ul>${p.goals.map(g=>`<li>${esc(g)}</li>`).join("")}</ul>
 <h3>Scope</h3><p>${esc(p.profile.scope||"—")}</p>
 <h3>Next Task</h3>${next?list([next])+dependencyText(next):"Chưa chọn"}
 <h3>Current</h3>${list(p.tasks.filter(t=>t.status==="In Progress"))}</div>
 <div class="stat"><h3>Thông số</h3>
 <div class="tree-row">Priority <strong>P${p.profile.priority}</strong></div>
 <div class="tree-row">Repo <span>${esc(p.profile.repoPath||"—")}</span></div>
 <div class="tree-row">Deadline <span>${p.profile.deadline||"—"}</span></div>
 <div class="tree-row">Xem lại <span>${p.nextReviewDate||"—"}</span></div>
 <div class="tree-row">Cập nhật <span>${new Date(p.updatedAt).toLocaleString("vi-VN")}</span></div>
 <p>${esc(p.pauseReason||"")}</p></div></div>`;
}

function dependencyText(task) {
 return task.dependencies.length?`<small>Chờ ${esc(task.dependencies.join(", "))}</small>`:"";
}

function projectForm(p) {
 const profile=p?.profile||{};
 const field=(name,label,value,type="text",required=false)=>`<label>${label}
 <input name="${name}" type="${type}" value="${esc(value??"")}" ${required?"required":""}></label>`;
 const tasks=p?.tasks.filter(t=>t.status==="To Do")||[];
 return `<form id="project-form"><div class="fieldgrid">
 <label>Mã <input name="code" value="${esc(p?.code||"")}" ${p?"readonly":"required"}></label>
 ${field("name","Tên",p?.name,"text",true)}
 ${field("goal","Mục tiêu",profile.goal,"text",true)}
 ${field("scope","Scope",profile.scope)}
 ${field("repoPath","Repo",profile.repoPath)}
 <label>Priority <select name="priority">${[1,2,3,4,5].map(i=>`<option value="${i}" ${i===(profile.priority??3)?"selected":""}>P${i}</option>`).join("")}</select></label>
 ${field("deadline","Deadline",profile.deadline,"date")}
 ${field("nextReviewDate","Xem lại",p?.nextReviewDate,"date",p?.state==="Paused")}
 <label>Next Task <select name="nextTaskId"><option value="">Chưa chọn</option>
 ${tasks.map(t=>`<option value="${t.id}" ${t.id===profile.nextTaskId?"selected":""}>${taskLabel(t)}${t.dependencies.length?" · Chờ "+esc(t.dependencies.join(", ")):""}</option>`).join("")}</select></label>
 </div><div class="project-actions"><button class="primary">Lưu</button><button type="button" data-cancel>Hủy</button><output></output></div></form>`;
}

function lifecycleForm(p,target) {
 const reason=target==="Paused"||p.state==="Completed"&&target==="Active";
 const review=target==="Paused"||p.state==="Draft"&&target==="Active";
 return `<form id="lifecycle-form" data-target-state="${target}"><h3>${p.state} → ${target}</h3>
 <div class="fieldgrid">${reason?'<label>Lý do <input name="reason" required></label>':""}
 ${review?`<label>Ngày xem lại <input type="date" name="nextReviewDate" required value="${p.nextReviewDate||""}"></label>`:""}</div>
 <label><input type="checkbox" name="confirmed" required> Owner xác nhận ${target==="Completed"?"toàn bộ leaf đã nghiệm thu":target==="Active"?"mục tiêu và kế hoạch": "chuyển trạng thái"}</label>
 <div class="project-actions"><button class="primary">Xác nhận</button><button type="button" data-cancel>Hủy</button><output></output></div></form>`;
}

function activityStatus(event,now) {
 if(!event?.available || !event.executor || event.eventAt==null || event.eventAt>now) return "Unknown";
 return now-event.eventAt>=settings.stale*3600000?"Stale":"Gần đây";
}

function currentWork(p) {
 return `<div data-work="${p.uuid}">Đang tải…</div>`;
}

function workCards(p,work) {
 const now=Date.now();
 return p.tasks.filter(t=>t.status==="In Progress").map(t=>{
   const matches=work.evidence.filter(e=>e.taskId===t.id);
   const event=matches.length===1 && matches[0].result!=="Conflict"?matches[0]:null;
   const manual=work.manual.find(n=>n.taskId===t.id);
   const started=event?.eventAt!=null && event.startedAt<=event.eventAt?event.startedAt:null;
   return `<div class="board-card" data-work-task="${t.id}">
     <div class="tree-row"><b>${taskLabel(t)}</b>${badge(t.status)}</div>
     <p>Quan sát · ${badge(activityStatus(event,now))} · ${esc(event?.executor||"Unknown")}</p>
     <p>Nguồn · ${esc(event?.state||"Unknown")} · ${workTime(event?.eventAt)} · Đọc ${workTime(event?.readAt)}</p>
     <p>Bắt đầu · ${workTime(started)} ${warning(t)}</p>
     <p>Owner · ${manual?esc(manual.reason.slice("Current Work · ".length))+" · "+workTime(manual.at):"Unknown"}</p>
     ${p.state==="Archived"?"":`<form class="project-actions" data-work-note="${t.id}">
       <select name="executor" aria-label="Executor"><option>Codex</option><option>OpenCode</option><option>Other</option></select>
       <input name="text" maxlength="1800" placeholder="Checkpoint" aria-label="Checkpoint">
       <button>Lưu</button><output></output></form>`}
   </div>`;
 }).join("") || "Chưa có công việc đang thực hiện";
}

async function refreshWork() {
 for(const panel of document.querySelectorAll("[data-work]")) {
   const id=panel.dataset.work;
   const path="/api/projects/"+id;
   try {
     const [record,work]=await Promise.all([read(path),read(path+"/work")]);
     if(!panel.isConnected) continue;
     const index=projects.findIndex(item=>item.uuid===id);
     if(index<0) continue;
     const p=projectData(record,index);
     const html=workCards(p,work);
     if(panel.dataset.snapshot!==html) {
       const drafts=new Map([...panel.querySelectorAll("[data-work-note]")].map(form=>[form.dataset.workNote,form]));
       panel.innerHTML=html;
       for(const form of panel.querySelectorAll("[data-work-note]")) {
         const draft=drafts.get(form.dataset.workNote);
         if(draft) form.replaceWith(draft);
       }
       panel.dataset.snapshot=html;
     }
     projects[index]=p;
     renderFeed();
   } catch {
     panel.textContent="Unknown · Không đọc được dữ liệu";
     delete panel.dataset.snapshot;
   }
 }
}

setInterval(()=>{
 if(view==="settings") refreshCollector();
 if(view==="work" && !document.querySelector("[data-work-note]:focus-within, [data-work-note] button:disabled"))
   refreshWork();
},15000);
function reminders(p) {
 return `<div data-reminders="${p.uuid}">Đang tải…</div>`;
}

function showInbox(inbox) {
 Object.assign(settings,inbox.settings);
 for(const panel of document.querySelectorAll("[data-reminders]")) {
   const p=projects.find(project=>project.uuid===panel.dataset.reminders);
   const items=inbox.items.filter(item=>item.projectId===p.uuid);
   const html=items.map(item=>{
     const task=p.tasks.find(t=>t.id===item.taskId);
     const label=({Review:"Chờ Owner review",Paused:"Xem lại dự án",Deadline:item.overdue?"Deadline quá hạn":"Deadline"})[item.rule]||item.rule;
     const date=item.rule==="Deadline"?localDay(item.dueAt-1):workTime(item.dueAt);
     return `<div class="tree-row"><span>${label} · ${task?taskLabel(task)+" · ":""}${esc(item.detail||"")} ${date}</span>
       ${item.readAt===null?`<button data-read="${item.id}">Đã đọc</button>`:"<small>Đã đọc</small>"}</div>`;
   }).join("") || "Không có nhắc nhở";
   if(panel.innerHTML!==html) panel.innerHTML=html;
 }
}

async function refreshInbox() {
 try {
   showInbox(await read("/api/reminders"));
 } catch {
   for(const panel of document.querySelectorAll("[data-reminders]")) panel.textContent="Không tải được nhắc nhở";
 }
}

async function updateInbox(path,body) {
 const response=await fetch("/api/reminders/"+path,{
   method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(body)});
 if(!response.ok) throw new Error("Không lưu được nhắc nhở.");
 showInbox(await response.json());
}

setInterval(()=>{if(view==="reminders") refreshInbox()},15000);
function collectorText({enabled,intervalSeconds,last}) {
 const failed=["error","sourceError"].includes(last?.result);
 const status=last?.scanning?"Đang quét":!enabled?"Đã tắt":failed?"Lỗi":"Đang hoạt động";
 const at=last?.at?workTime(last.at):"Chưa quét";
 const results={success:"Thành công",unchanged:"File không thay đổi",sourceError:"Lỗi nguồn",error:"Lỗi quét"};
 const result=last?.newEvents&&!failed?last.newEvents+" sự kiện mới":results[last?.result];
 return [status,"Tự động mỗi "+intervalSeconds+" giây",at,result].filter(Boolean).join(" · ");
}

async function refreshCollector() {
 const output=$("collector-feedback");
 if(!output || output.dataset.pending) return;
 try {
   const status=await read("/api/projects/"+projects[selected].uuid+"/collector");
   if(output.isConnected&&!output.dataset.pending) output.textContent=collectorText(status);
 } catch {
   if(output.isConnected&&!output.dataset.pending) output.textContent="Không tải được trạng thái Collector.";
 }
}

async function showSources(p) {
 const panel=$("sources");
 try {
   const {sources,observations}=await read("/api/projects/"+p.uuid+"/sources");
   if(!panel.isConnected) return;
   const path=p.profile.repoPath;
   const active=sources.filter(s=>s.root===path);
   const options=active.map(s=>`<option value="${esc(s.path)}">${esc(s.path)}</option>`).join("");
   panel.innerHTML=`<form id="source-form">
     <div class="fieldgrid"><label>File trong repo<input name="path" list="source-paths" required placeholder="updates.jsonl">
       <datalist id="source-paths">${options}</datalist></label>
     <label><input type="checkbox" name="enabled" checked> Bật thu thập</label>
     <label><input type="checkbox" name="trusted" checked> Cho phép cập nhật trạng thái</label></div>
     <div class="project-actions"><button class="btn-sm">Lưu nguồn</button>
       <button type="button" class="btn-sm" data-scan>Quét ngay</button><output></output></div>
     <small id="collector-feedback" role="status" style="display:block;margin-top:6px">Đang tải trạng thái…</small></form>
     ${active.map(s=>`<div class="tree-row"><span>${esc(s.path)}</span>
       <small>${s.enabled?s.trusted?"Tin cậy":"Quan sát":"Tắt"} · ${esc(s.error||"")}${s.readAt?new Date(s.readAt).toLocaleString("vi-VN",{timeZone}):""}</small></div>`).join("")}
     ${observations.slice(0,10).map(o=>`<div class="tree-row"><span>${esc(o.locator)} · ${esc(o.state||"")}</span>
       <small>${esc(o.result)} · ${esc(o.parser)}</small></div>`).join("")}`;
   const form=$("source-form");
   refreshCollector();
   const selectSource=()=>{
     const existing=active.find(s=>s.path===form.elements.path.value);
     form.elements.enabled.checked=existing?.enabled??true;
     form.elements.trusted.checked=existing?.trusted??true;
   };
   form.elements.path.value=active.find(s=>s.path==="updates.jsonl")?.path??"updates.jsonl";
   selectSource();
   form.elements.path.addEventListener("input",selectSource);
   form.querySelector("[data-scan]").disabled=!active.some(s=>s.enabled);
   if(!path||["Archived","Completed"].includes(p.state))
     form.querySelectorAll("input,button").forEach(el=>el.disabled=true);
 } catch {
   panel.textContent="Không tải được nguồn.";
 }
}

async function sourceAction(scan) {
 const p=projects[selected], form=$("source-form");
 const {path,enabled,trusted}=form.elements;
 const body={commandId:crypto.randomUUID(),revision:p.revision,path:path.value.trim(),
   enabled:enabled.checked,trusted:trusted.checked};
 const buttons=form.querySelectorAll("button");
 const feedback=$("collector-feedback");
 if(scan){
   feedback.dataset.pending="true";
   feedback.textContent="Đang quét…";
 }
 buttons.forEach(b=>b.disabled=true);
 try {
   const response=await fetch("/api/projects/"+p.uuid+(scan?"/scan":"/sources"),{
     method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},
     body:scan?undefined:JSON.stringify(body)});
   if(!response.ok) throw new Error(response.status===409?await response.json():"Không xử lý được nguồn.");
   if(form.isConnected) await loadPortfolio(projects[selected].uuid);
 } catch(error) {
   form.querySelector("output").textContent=error.message;
   buttons.forEach(b=>b.disabled=false);
 } finally {
   delete feedback.dataset.pending;
   if(feedback.isConnected) refreshCollector();
 }
}

function preferences() {
 const field=(key,label)=>`<label>${label} <input type="number" min="1" max="365" required name="${key}" value="${settings[key]}"></label>`;
 return `<h3>Nguồn dữ liệu</h3><div id="sources"></div><form id="preferences">
 <select disabled aria-label="Nguồn"><option>SQLite v9</option></select>
 <h3>Reminders</h3><div class="fieldgrid">
 ${field("deadline","Deadline trước (ngày)")}${field("inactivity","Inactivity (ngày)")}${field("stale","Stale (giờ)")}</div>
 <p>Blocked và Review · nhắc ngay</p>
 <h3>Backup mô phỏng</h3><select name="backup" aria-label="Backup">${["Tắt","Hàng ngày","Hàng tuần"].map(s=>`<option ${s===settings.backup?"selected":""}>${s}</option>`).join("")}</select>
 <p class="muted">Backup chỉ mô phỏng trong phiên. Không tạo bản sao lưu.</p>
 <button>Áp dụng</button> <output></output></form>`;
}

const daily=(p,d)=>p.tasks.filter(t=>t.date===d).length;

function trend(p,range,smooth=false) {
 const values=Array.from({length:range},(_,i)=>{
   const date=day(range-1-i);
   return {date,n:daily(p,date)};
 });
 const max=Math.max(1,...values.map(d=>d.n));
 const x=i=>35+i*645/(values.length-1), y=n=>120-n*95/max;
 const points=values.map((d,i)=>[x(i),y(d.n)]);
 let curve="M"+points[0];
 for(let i=1;i<points.length;i++){
   const [left,previous]=points[i-1];
   const [right,next]=points[i];
   const mid=(left+right)/2;
   curve+=smooth ? ` C${mid},${previous} ${mid},${next} ${right},${next}` : " L"+points[i];
 }
 const area=curve+" L680,120 L35,120 Z";
 const chart=`<svg class="chart-svg" preserveAspectRatio="none" viewBox="0 0 700 143" role="img" aria-label="Accepted tasks per day, ${range} days"><line x1="35" y1="120" x2="680" y2="120" stroke="var(--chart-grid)"/><line x1="35" y1="25" x2="680" y2="25" stroke="var(--chart-grid)"/><path d="${area}" fill="var(--accent-soft)"/><path d="${curve}" fill="none" stroke="var(--accent)" stroke-width="2" vector-effect="non-scaling-stroke"/>${points.map((a,i)=>`<circle cx="${a[0]}" cy="${a[1]}" r="2.5" fill="var(--accent)"><title>${values[i].date}: ${values[i].n} nghiệm thu</title></circle>`).join("")}</svg>`;

 const labels=smooth ? values.map(v=>`<small>${v.date.slice(8)}/${v.date.slice(5,7)}</small>`).join("")
   : `<small>0 · ${values[0].date}</small><small>${day(0)}</small>`;
 return `<div class="chart-box"><small>${max}</small>${chart}<div class="tree-row chart-labels">${labels}</div></div>`;
}

function history(p) {
 const days=Array.from({length:364},(_,i)=>day(363-i));
 const timeline=p.tasks.filter(t=>t.date).sort((a,b)=>b.date.localeCompare(a.date)||b.acceptedAt-a.acceptedAt);
 const activeDay=days.includes(chosenDate)?chosenDate:timeline.find(t=>days.includes(t.date))?.date||days.at(-1);

 const cells=days.map((d,i)=>{
   const month=d.slice(-2)==="01" ? `<span class="month" data-index="${i}">T${Number(d.slice(5,7))}</span>`:"";
   const title=d+" · "+daily(p,d)+" task";
   return month+`<button data-day="${d}" data-level="${Math.min(4,daily(p,d))}" title="${title}" aria-label="${title}" aria-pressed="${d===activeDay}"></button>`;
 }).join("");

 const recent=n=>timeline.filter(t=>t.date>=day(n-1)&&t.date<=day(0)).length;
 const totals=[["Total Completed",timeline.length],["Last 7 Days",recent(7)],["Last 30 Days",recent(30)]];
 return `<div class="history-layout"><div class="stat"><h3>Owner nghiệm thu · 52 tuần</h3>
 ${p.tasks.some(t=>t.milestoneDate)?'<small>Nghiệm thu hồi tố theo ngày commit của task</small>':""}
 <div class="heat-scroll"><div class="heatmap">
 ${["CN","T2","T3","T4","T5","T6","T7"].map(s=>`<small>${s}</small>`).join("")}${cells}</div></div>
 <div class="heat-legend heatmap">0 ${[0,1,2,3,4].map(n=>`<span data-level="${n}"></span>`).join("")} 4+ task/ngày</div>
 </div><div class="stat"><h3>${activeDay.split("-").reverse().join("/")}</h3>
 <b id="day-detail">${daily(p,activeDay)} task</b>
 ${timeline.filter(t=>t.date===activeDay).map(t=>`<div class="tree-row">${taskLabel(t)}</div>`).join("")||"Không có task"}</div></div>
 <div class="stats stats-3 history-totals">${totals.map(([label,n])=>`<div class="stat"><small>${label}</small><b>${n}</b></div>`).join("")}</div>
 <div class="sep"><div class="chart-head"><h2>Task nghiệm thu mỗi ngày</h2>
 <div class="detailnav">${[7,14,30].map(n=>`<button data-period="${n}" class="${n===period?"active":""}" aria-pressed="${n===period}">${n}D</button>`).join("")}</div></div>
 ${trend(p,period)}
 <h3>Activity Timeline</h3><div id="activity">Đang tải…</div></div>`;
}

async function loadActivity(p) {
 const panel=$("activity");
 try {
   const events=await read("/api/projects/"+p.uuid+"/activity");
   const dates=new Map(p.tasks.filter(t=>t.milestoneDate).map(t=>[t.id,t.milestoneDate]));
   const batches=new Map(events.filter(e=>e.operation==="Accept"&&dates.get(e.taskId)?.at===e.at)
     .map(e=>[e.taskId,e]));
   for(const event of events){
     const accept=batches.get(event.taskId);
     if(accept && event.reason===accept.reason && event.at<=accept.at && ["Start","Submit","Accept"].includes(event.operation))
       event.milestoneDate=dates.get(event.taskId);
   }
   const eventDay=e=>e.milestoneDate?.day??localDay(e.at);
   events.sort((a,b)=>eventDay(b).localeCompare(eventDay(a))||b.at-a.at);
   if(!panel.isConnected) return;
   const tasks=new Map(p.roadmap.filter(n=>n.kind==="Task").map(n=>[n.id,n]));
   const options=Array.from(tasks.values(),t=>`<option value="${t.id}">${esc(t.code)} · ${esc(t.title)}</option>`).join("");
   panel.innerHTML=`<div class="fieldgrid">
     <label>Task<select id="activity-task"><option value="">Tất cả</option>${options}</select></label>
     <label>Từ ngày<input type="date" id="activity-from"></label>
     <label>Đến ngày<input type="date" id="activity-to"></label></div>
     ${p.state==="Archived"?"":`<form id="activity-note" class="project-actions">
       <input name="text" aria-label="Ghi chú Owner" placeholder="Ghi chú Owner" required maxlength="2000">
       <button class="btn-sm">Lưu ghi chú</button><output></output></form>`}
     <div id="activity-rows"></div>`;
   const update=()=>{
     const task=$("activity-task").value, from=$("activity-from").value, to=$("activity-to").value;
     $("activity-rows").innerHTML=events.filter(e=>{
       const date=eventDay(e);
       return (!task||e.taskId===task)&&(!from||date>=from)&&(!to||date<=to);
     }).map(e=>{
       const item=tasks.get(e.taskId);
       const action=decisionLabels[e.operation]||({AddActivityNote:"Ghi chú",SaveRoadmapNode:"Roadmap",
         ImportRoadmap:"Nhập roadmap",RegisterProject:"Tạo dự án",EditProject:"Sửa dự án",
         ChangeProjectLifecycle:"Trạng thái dự án"})[e.operation]||e.operation;
       const change=e.beforeState&&e.afterState&&e.beforeState!==e.afterState?
         ` · ${esc(e.beforeState)} → ${esc(e.afterState)}`:"";
       return `<div class="tree-row" data-event-id="${e.id}"><span>${item?esc(item.code)+" · ":""}${esc(action)}${change}
         ${e.reason?`<small>${esc(e.reason)}</small>`:""}</span>
         <small>${esc(e.actor)} · ${esc(e.source)} · ${e.milestoneDate?
           esc(eventDay(e)+" · "+(e.milestoneDate.estimated?"Ước tính theo commit ":"Commit ")+e.milestoneDate.commit):
           workTime(e.at)}</small></div>`;
     }).join("")||"Không có hoạt động";
   };
   panel.addEventListener("change",update);
   update();
 } catch {
   panel.textContent="Không tải được lịch sử hoạt động.";
 }
}

async function saveNote(form) {
 const panel=form.closest("[data-work]");
 const p=panel?projects.find(item=>item.uuid===panel.dataset.work):projects[selected];
 const button=form.querySelector("button");
 if(button.disabled) return;
 const taskId=form.dataset.workNote||$("activity-task").value||null;
 const input=form.elements.text.value.trim();
 const text=panel?("Current Work · "+form.elements.executor.value+" · "+input).trim():input;
 const previous=form.pending;
 if(!previous||previous.text!==text||previous.taskId!==taskId)
   form.pending={commandId:crypto.randomUUID(),revision:p.revision,text,taskId};
 button.disabled=true;
 try {
   const response=await fetch("/api/projects/"+p.uuid+"/activity",{
     method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(form.pending)});
   if(!response.ok) throw new Error(response.status===409?await response.json():"Không lưu được ghi chú.");
   if(form.isConnected) await loadPortfolio(projects[selected].uuid);
 } catch(error) {
   form.querySelector("output").textContent=error.message;
 } finally {
   button.disabled=false;
 }
}

function distribution(p) {
 const colors=["text-soft","accent","amber","green"];
 let offset=0;
 const segments=columns.map((status,i)=>{
   const length=p.tasks.length?100*count(p,status)/p.tasks.length:0;
   const segment=`<circle cx="55" cy="55" r="47" pathLength="100" stroke="var(--${colors[i]})"
    stroke-dasharray="${length} 100" stroke-dashoffset="${-offset}"/>`;
   offset+=length;
   return segment;
 });
 return `<div class="distribution"><div class="donut">
 <svg viewBox="0 0 110 110" fill="none" stroke-width="13" aria-hidden="true">${segments.join("")}</svg>
 <div><b>${percent(p)}</b><small>${progress(p)}</small></div></div>
 <div>${columns.map(s=>`<div class="tree-row">${badge(s)}<strong>${count(p,s)}</strong></div>`).join("")}</div></div>`;
}

function overview(p) {
 const next=p.tasks.find(t=>t.id===p.profile.nextTaskId&&t.status==="To Do");
 const milestone=esc(p.tasks.find(t=>!t.date)?.milestone||"—");
 return `<div class="overview-grid"><div class="stat"><h3>Roadmap Progress</h3>
 <small>Milestone hiện tại · ${milestone}</small>
 <div class="phase-progress">${phases(p).map(g=>groupProgress(g.title,g)).join("")}</div></div>
 <div class="stat"><h3>Task Distribution</h3>${distribution(p)}</div>
 <div class="stat"><h3>Current Work</h3>${currentWork(p)}</div>
 <div class="stat"><h3>Next Actions</h3>${list(p.tasks.filter(t=>t.status==="Review"))}
 ${next?list([next])+dependencyText(next):"Chưa chọn Next Task"}</div></div>
 <h3>Activity · 7 ngày gần nhất</h3>${trend(p,7,true)}`;
}

const scopes={work:"selected",reminders:"selected"};

function scopedContent(p,screen) {
 const scope=scopes[view];
 const switches=["all","selected"].map(key=>`<button data-scope="${key}" class="${scope===key?"active":""}" aria-pressed="${scope===key}">${key==="all"?"All Projects":"Selected Project"}</button>`).join("");
 const visible=scope==="all"?projects:[p];
 return `<div class="detailnav">${switches}</div><div class="project-grid">`+visible.map(project=>
   `<section class="stat"><h3>${esc(project.name)}</h3>${screen(project)}</section>`).join("")+"</div>";
}

function render() {
 const p=projects[selected];
 const screens={overview,projects:details,roadmap,board,work:currentWork,history,reminders,settings:preferences};
 const metrics=p?[["Progress",percent(p),progress(p)+" Done"],["In Progress",count(p,"In Progress"),"Đã ghi nhận"],
 ["Review",count(p,"Review"),"Chờ Owner"],["Blocked",p.tasks.filter(t=>t.blocker).length,"Cờ cảnh báo"]]:[];
 $("kpis").hidden=!p||view==="history";
 $("kpis").innerHTML=metrics.map(([k,v,s])=>`<div class="kpi-card"><span class="kpi-label">${k}</span><b class="kpi-val">${v}</b><span class="kpi-sub">${s}</span></div>`).join("");
 $("health").textContent=p?p.code+" · "+p.name:"Chưa có dự án";
 document.querySelectorAll("[data-view]").forEach(b=>{
   b.classList.toggle("active",b.dataset.view===view);
   if(b.dataset.view===view) b.setAttribute("aria-current","page");
   else b.removeAttribute("aria-current");
 });
 const title=document.querySelector('[data-view="'+view+'"]').lastChild.textContent.trim();
 if(!p){
   $("content").innerHTML='<button data-edit="add">Add Project</button>';
   renderFeed();
   return;
 }
 const all=scopes[view]==="all";
 $("content").innerHTML=(all?`<h2>${title}</h2>`:heading(p,title))+
   (scopes[view]?scopedContent(p,screens[view]):screens[view](p));
 if(view==="work" || view==="overview") refreshWork();
 if(view==="reminders") refreshInbox();
 if(view==="settings") showSources(p);
 if(view==="history") {
   loadActivity(p);
   const scroll=document.querySelector(".heat-scroll");
   const cells=scroll.querySelectorAll("button");
   const start=new Date(cells[0].dataset.day).getUTCDay();
   scroll.querySelectorAll("small").forEach((label,i)=>{
     label.style.gridColumn=1;
     label.style.gridRow=i+2;
   });
   cells.forEach((cell,i)=>{
     cell.style.gridColumn=2+Math.floor((i+start)/7);
     cell.style.gridRow=2+(i+start)%7;
   });
   scroll.querySelectorAll(".month").forEach(label=>{
     label.style.gridColumn=cells[label.dataset.index].style.gridColumn;
   });
   scroll.scrollLeft=scroll.scrollWidth;
 }
 renderFeed();
}

document.addEventListener("submit",async event=>{
 event.preventDefault();
 const form=event.target;
 if(form.id==="roadmap-import"||form.id==="roadmap-form") return importRoadmap(form);
 if(form.id==="source-form") return sourceAction(false);
 if(form.dataset.workNote) return saveNote(form);
 if(form.id==="activity-note") return saveNote(form);
 if(form.id==="decision-form") return saveDecision(form);
 if(form.id!=="preferences"){
   const p=projects[selected], data=Object.fromEntries(new FormData(form));
   const create=form.dataset.create==="true";
   const id=create?crypto.randomUUID():p.uuid;
   const body={commandId:crypto.randomUUID(),revision:create?0:p.revision,nextReviewDate:data.nextReviewDate||null};
   const lifecycle=form.id==="lifecycle-form";
   if(lifecycle) Object.assign(body,{target:form.dataset.targetState,confirmed:!!data.confirmed,reason:data.reason});
   else Object.assign(body,{id,create,code:data.code,name:data.name,description:create?null:p.description,
     profile:{goal:data.goal,scope:data.scope,repoPath:data.repoPath,priority:Number(data.priority),
       deadline:data.deadline||null,nextTaskId:data.nextTaskId||null}});
   const button=form.querySelector(".primary");
   button.disabled=true;
   try{
     const path=lifecycle?"/api/projects/"+id+"/lifecycle":"/api/projects";
     const response=await fetch(path,{
       method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(body)});
     if(!response.ok) throw new Error(response.status===409?await response.json():"Không lưu được dự án. Hãy tải lại trang.");
     await loadPortfolio(id);
   }catch(error){form.querySelector("output").textContent=error.message;}
   finally{button.disabled=false;}
   return;
 }
 const data=new FormData(form);
 const output=form.querySelector("output");
 try {
   await updateInbox("settings",{deadline:Number(data.get("deadline")),inactivity:Number(data.get("inactivity")),stale:Number(data.get("stale"))});
   settings.backup=data.get("backup");
   output.textContent="Đã áp dụng";
 } catch(error) {
   output.textContent=error.message;
 }
});
document.addEventListener("click",event=>{
 const button=event.target.closest("button");
 if(!button) return;
 const {project,view:screen,period:range,day:date}=button.dataset;
 if(button.dataset.read) {
   button.disabled=true;
   updateInbox(button.dataset.read+"/read").catch(error=>{
     button.disabled=false;
     button.title=error.message;
   });
   return;
 }
 if(button.hasAttribute("data-scan")) return sourceAction(true);
 if(button.hasAttribute("data-cancel")) return render();
 if(button.hasAttribute("data-import")) return openImport(projects[selected]);
 if(button.dataset.taskAction) return openDecision(projects[selected],button.dataset);
 if(button.dataset.nodeKind){
   const p=projects[selected];
   $("content").innerHTML=heading(p,"Roadmap")+roadmapForm(p,button.dataset);
   $("content").querySelector("input").focus();
   return;
 }
 if(button.dataset.edit||button.dataset.target){
   const create=button.dataset.edit==="add", p=projects[selected];
   view="projects";
   render();
   $("content").innerHTML=(create?"<h2>Add Project</h2>":heading(p,"Projects"))+
     (button.dataset.target?lifecycleForm(p,button.dataset.target):projectForm(create?null:p));
   const form=$("content").querySelector("form");
   form.dataset.create=String(create);
   form.querySelector("input").focus();
   return;
 }
 if(button.dataset.scope) {
   scopes[view]=button.dataset.scope;
   render();
   document.querySelector('[data-scope="'+scopes[view]+'"]').focus();
 }
 if(project!==undefined || screen) {
   if(project!==undefined) {
     selected=Number(project);
     chosenDate=null;
   }
   if(screen) view=screen;
   render();
   if(matchMedia("(max-width:980px)").matches) document.querySelector("main").scrollIntoView();
   else window.scrollTo(0,0);
 }
 if(range || date) {
   const scroll=document.querySelector(".heat-scroll").scrollLeft;
   if(range) period=Number(range);
   if(date) chosenDate=date;
   render();
   document.querySelector(".heat-scroll").scrollLeft=scroll;
   document.querySelector(range?`[data-period="${range}"]`:`[data-day="${date}"]`).focus({preventScroll:true});
 }
 if(button.id==="reset-filters") {
   $("project-search").value="";
   $("project-filter").value="all";
   renderFeed();
 }
});
$("project-search").addEventListener("input",renderFeed);
$("project-filter").addEventListener("change",renderFeed);

async function read(path) {
 const response=await fetch(path);
 if(!response.ok) throw new Error(response.status);
 return response.json();
}

async function loadPortfolio(id) {
 const items=await read("/api/projects");
 const records=await Promise.all(items.map(item=>read("/api/projects/"+item.id)));
 projects.splice(0,projects.length,...records.map(projectData));
 selected=Math.max(0,projects.findIndex(p=>p.uuid===id));
 if(!projects.length) view="projects";
 render();
}
read("/api/session").then(async session=>{
 csrf=session.csrf;
 timeZone=session.timeZone;
 showInbox(await read("/api/reminders"));
 acceptanceDates=await read("/acceptance-dates.json").catch(()=>({}));
 return loadPortfolio();
}).catch(()=>{
 $("content").textContent="Không tải được dữ liệu SQLite. Hãy tải lại trang.";
});
