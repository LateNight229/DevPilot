const samples = {
 DP: ["P1", 2, 0, 12, "Kiểm tra bố cục", "Đối chiếu tiến độ", "Chốt giao diện"],
 QSA: ["P2", 8, 4, 9, "So sánh tín hiệu", "Kiểm tra dữ liệu", "Duyệt kịch bản"],
 WEB: ["P3", 15, 6, 6, "Chọn danh mục", "Soạn mô tả", "Duyệt hình ảnh"]
};
const now = new Date();
const day = ago => new Date(Date.UTC(now.getFullYear(), now.getMonth(), now.getDate()-ago)).toISOString().slice(0,10);
const time = hours => new Date(now-hours*3600000).toLocaleString("vi-VN");
const settings = {deadline:3, inactivity:3, stale:2, backup:"Tắt"};
const projects = [];
const columns = ["To Do","In Progress","Review","Done"];

function fixture(project,id) {
 const [priority, due, idle, total, first, second, third] = samples[project.code];
 const names = ["Xác định mục tiêu","Lập kế hoạch","Chọn dữ liệu","Kiểm tra nguồn",
   "Chuẩn bị mẫu","Kiểm tra mẫu","Đối chiếu kết quả","Tổng hợp",first,second,third,"Bàn giao"];
 const offsets = [150,82,25,12,12,5,2,2];
 const accepted = {DP:8,QSA:5,WEB:0}[project.code];
 if(accepted) names.splice(accepted,3,first,second,third);
 const tasks = Array.from({length:total},(_,i)=>{
   const date = i<accepted ? day(offsets[i]+idle) : null;
   const work = project.state==="Active" && i===accepted;
   const review = project.state==="Active" && i===accepted+1;
   return {
     code:project.code+"-"+String(i+1).padStart(2,"0"),
     name:names[i], date, status:date?"Done":work?"In Progress":review?"Review":"To Do",
     blocker:work && project.code==="DP"?"Chờ dữ liệu mẫu":null,
     executor:work ? (project.code==="DP"?"Codex":"OpenCode"):null,
     hours:work && project.code==="DP"?5:null,
     checkpoint:work?"Đã ghi kết quả bước đầu":null
   };
 });
 return {...project,id,priority,due,idle,tasks};
}
const $=id=>document.getElementById(id);
let selected=0,view="overview",period=14,chosenDate=null;
const esc=s=>String(s).replace(/[&<>"']/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
const count=(p,s)=>p.tasks.filter(t=>t.status===s).length;
const pct=p=>Math.round(count(p,"Done")/p.tasks.length*100);
const bar=p=>`<div class="bar-track" role="progressbar" aria-label="Accepted tasks" aria-valuenow="${pct(p)}" aria-valuemin="0" aria-valuemax="100"><div class="bar-fill"></div></div>`;
const badge=s=>`<span class="badge ${({"Done":"green","In Progress":"blue","Review":"amber","Active":"green"})[s]||""}">${esc(s)}</span>`;
function renderFeed(){
 const search=$("project-search").value.toLowerCase(), filter=$("project-filter").value;
 const filtered=projects.filter(p=>(p.name+" "+p.code).toLowerCase().includes(search)&&(filter==="all"||p.state===filter));
 $("project-count").textContent=filtered.length+" / "+projects.length;
 $("feed").innerHTML=filtered.length?filtered.map(p=>`<button class="feed-card ${p.id===selected?"active":""}" data-project="${p.id}" aria-pressed="${p.id===selected}"><span class="feed-main"><b>${esc(p.name)}</b><small>${count(p,"Done")}/${p.tasks.length} Done · ${pct(p)}%</small>${bar(p)}</span>${badge(p.state)}</button>`).join(""):"<p class='muted'>Không tìm thấy dự án.</p>";
 updateBars();
}
function updateBars(){
 document.querySelectorAll(".bar-track").forEach(track=>{
   track.firstElementChild.style.width=track.getAttribute("aria-valuenow")+"%";
 });
}
function heading(p,t,sub=""){return `<div class="panel-head"><div><h2>${esc(t)}</h2><span class="panel-sub">${esc(p.name)}${sub?" · "+esc(sub):""}</span></div>${badge(p.state)}</div>`}

const progress = tasks => tasks.filter(t=>t.date).length+"/"+tasks.length;
const taskLabel = t => t.code+" · "+esc(t.name);
const warning = t => t.blocker ? '<span class="badge amber">Blocked</span> '+esc(t.blocker) : "";
const list = tasks => tasks.map(t=>`<div class="tree-row"><span>${taskLabel(t)} <small>${warning(t)}</small></span>${badge(t.status)}</div>`).join("") || "Không có task";

function phases(p) {
 return ["Chuẩn bị","Thực hiện","Bàn giao"].map((name,i)=>({
   title:"Phase "+(i+1)+" · "+name, tasks:p.tasks.slice(i*4,i*4+4)
 })).filter(group=>group.tasks.length);
}

function groupProgress(title,tasks) {
 const group={tasks};
 return `<span class="group-label"><strong>${title}</strong>
 <span>${progress(tasks)} · ${pct(group)}%</span></span>${bar(group)}`;
}

function roadmap(p) {
 const groups=phases(p);
 const current=groups.find(group=>group.tasks.some(t=>!t.date));
 return groups.map(({title,tasks},i)=>{
   const milestones = ["A","B"].map((letter,j)=>{
     const group = tasks.slice(j*2,j*2+2);
     return group.length ? `<details open><summary>${groupProgress("Milestone "+(i+1)+letter,group)}</summary>${list(group)}</details>` : "";
   });
   return `<details class="phase" ${groups[i]===current?"open":""}><summary>${groupProgress(title,tasks)}</summary>${milestones.join("")}</details>`;
 }).join("");
}

function board(p) {
 return `<div class="board">${columns.map(s=>`<div class="board-column">
 <div class="row">${badge(s)}<small>${count(p,s)}</small></div>
 <div class="board-stack" tabindex="0" role="region" aria-label="${s}">
 ${p.tasks.filter(t=>t.status===s).map(t=>`<div class="board-card"><small class="mono">${t.code}</small>
 <p>${esc(t.name)}</p>${warning(t)}${t.date||""}</div>`).join("")}</div></div>`).join("")}</div>`;
}

function details(p) {
 return `<div class="project-actions">${["Add Project","Edit Project","Import Roadmap"].map(label=>`<button disabled>${label}</button>`).join("")}
 <small>Chưa triển khai</small></div>
 <div class="project-summary"><div class="stat"><h3>Thông tin · ${esc(p.code)}</h3>
 <p>${esc(p.description)}</p>${p.tags.map(badge).join(" ")}
 <h3>Mục tiêu</h3><ul>${p.goals.map(g=>`<li>${esc(g)}</li>`).join("")}</ul></div>
 <div class="stat"><h3>Thông số</h3>
 <div class="tree-row">Priority <strong>${p.priority}</strong></div>
 <div class="tree-row">Deadline <span>${day(-p.due)}</span></div>
 <div class="tree-row">Cập nhật <span>${time(p.idle*24)}</span></div></div></div>`;
}

function stale(t) {
 return t.hours!==null && t.hours>=settings.stale;
}

function currentWork(p) {
 return p.tasks.filter(t=>t.executor).map(t=>`<div class="board-card">
 <div class="tree-row"><b>${taskLabel(t)}</b>${badge(t.hours===null?"Unknown":stale(t)?"Stale":"Gần đây")}</div>
 <p>Executor · ${t.executor} ${warning(t)}</p>
 <p>Checkpoint · ${t.checkpoint}</p>
 <p>Last activity · ${t.hours===null?"Thiếu thời điểm quan sát":time(t.hours)}</p>
 </div>`).join("") || "Chưa có công việc đang thực hiện";
}

function reminders(p) {
 const items=[];
 if (p.due<=settings.deadline) items.push("Deadline · "+day(-p.due));
 if (p.idle>=settings.inactivity) items.push("Inactivity · "+p.idle+" ngày");
 for (const t of p.tasks) {
   if (stale(t)) items.push("Stale · "+taskLabel(t)+" · "+t.hours+" giờ");
   if (t.blocker) items.push("Blocked · "+taskLabel(t)+" · "+t.blocker);
   if (t.status==="Review") items.push("Chờ Owner review · "+taskLabel(t));
 }
 return items.map(item=>`<div class="tree-row">${item}</div>`).join("") || "Không có nhắc nhở";
}

function preferences() {
 const field=(key,label)=>`<label>${label} <input type="number" min="1" max="365" required name="${key}" value="${settings[key]}"></label>`;
 return `<form id="preferences"><h3>Nguồn dữ liệu</h3>
 <select disabled aria-label="Nguồn"><option>SQLite DP01 tạm + fixture DEMO</option></select>
 <h3>Reminders</h3><div class="fieldgrid">
 ${field("deadline","Deadline trước (ngày)")}${field("inactivity","Inactivity (ngày)")}${field("stale","Stale (giờ)")}</div>
 <p>Blocked và Review · nhắc ngay</p>
 <h3>Backup mô phỏng</h3><select name="backup" aria-label="Backup">${["Tắt","Hàng ngày","Hàng tuần"].map(s=>`<option ${s===settings.backup?"selected":""}>${s}</option>`).join("")}</select>
 <p class="muted">Áp dụng trong phiên DEMO. Không tạo bản sao lưu.</p>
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
 const activeDay=chosenDate||p.tasks.filter(t=>t.date).at(-1)?.date||day(0);
 
 const cells=days.map((d,i)=>{
   const month=d.slice(-2)==="01" ? `<span class="month" data-index="${i}">T${Number(d.slice(5,7))}</span>`:"";
   const title=d+" · "+daily(p,d)+" task";
   return month+`<button data-day="${d}" data-level="${Math.min(4,daily(p,d))}" title="${title}" aria-label="${title}" aria-pressed="${d===activeDay}"></button>`;
 }).join("");
 const timeline=p.tasks.filter(t=>t.date).reverse();
 const recent=n=>timeline.filter(t=>t.date>=day(n-1)&&t.date<=day(0)).length;
 const totals=[["Total Completed",timeline.length],["Last 7 Days",recent(7)],["Last 30 Days",recent(30)]];
 return `<div class="history-layout"><div class="stat"><h3>Owner nghiệm thu · 52 tuần</h3>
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
 <h3>Activity Timeline</h3>${timeline.map(t=>`<div class="tree-row"><span>${taskLabel(t)}</span><small>Owner · ${t.date}</small></div>`).join("")||"Chưa có nghiệm thu"}</div>`;
}

function distribution(p) {
 const colors=["text-soft","accent","amber","green"];
 let offset=0;
 const segments=columns.map((status,i)=>{
   const length=100*count(p,status)/p.tasks.length;
   const segment=`<circle cx="55" cy="55" r="47" pathLength="100" stroke="var(--${colors[i]})"
    stroke-dasharray="${length} 100" stroke-dashoffset="${-offset}"/>`;
   offset+=length;
   return segment;
 });
 return `<div class="distribution"><div class="donut">
 <svg viewBox="0 0 110 110" fill="none" stroke-width="13" aria-hidden="true">${segments.join("")}</svg>
 <div><b>${pct(p)}%</b><small>${progress(p.tasks)}</small></div></div>
 <div>${columns.map(s=>`<div class="tree-row">${badge(s)}<strong>${count(p,s)}</strong></div>`).join("")}</div></div>`;
}

function overview(p) {
 const index=p.tasks.findIndex(t=>!t.date);
 const next=p.tasks.find(t=>t.status==="To Do");
 const milestone=p.state==="Draft"?"Chưa bắt đầu":Math.floor(index/4)+1+(index%4<2?"A":"B");
 return `<div class="overview-grid"><div class="stat"><h3>Roadmap Progress</h3>
 <small>Milestone hiện tại · ${milestone}</small>
 <div class="phase-progress">${phases(p).map(g=>groupProgress(g.title,g.tasks)).join("")}</div></div>
 <div class="stat"><h3>Task Distribution</h3>${distribution(p)}</div>
 <div class="stat"><h3>Current Work</h3>${currentWork(p)}</div>
 <div class="stat"><h3>Next Actions</h3>${list(p.tasks.filter(t=>t.status==="Review"))}
 ${next?list([next]):"Không có task"}</div></div>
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
 const metrics=[["Progress",pct(p)+"%",progress(p.tasks)+" Done"],["In Progress",count(p,"In Progress"),"Đã ghi nhận"],
 ["Review",count(p,"Review"),"Chờ Owner"],["Blocked",p.tasks.filter(t=>t.blocker).length,"Cờ cảnh báo"]];
 $("kpis").hidden=view==="history";
 $("kpis").innerHTML=metrics.map(([k,v,s])=>`<div class="kpi-card"><span class="kpi-label">${k}</span><b class="kpi-val">${v}</b><span class="kpi-sub">${s}</span></div>`).join("");
 $("health").textContent=p.code+" · "+p.name;
 document.querySelectorAll("[data-view]").forEach(b=>{
   b.classList.toggle("active",b.dataset.view===view);
   if(b.dataset.view===view) b.setAttribute("aria-current","page");
   else b.removeAttribute("aria-current");
 });
 const title=document.querySelector('[data-view="'+view+'"]').lastChild.textContent.trim();
 const all=scopes[view]==="all";
 $("content").innerHTML=(all?`<h2>${title}</h2>`:heading(p,title))+
   (scopes[view]?scopedContent(p,screens[view]):screens[view](p));
 if(view==="history") {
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

document.addEventListener("submit",event=>{
 event.preventDefault();
 const form=event.target;
 for(const [key,value] of new FormData(form)) settings[key]=key==="backup"?value:Number(value);
 form.querySelector("output").textContent="Đã áp dụng";
});
document.addEventListener("click",event=>{
 const button=event.target.closest("button");
 if(!button) return;
 const {project,view:screen,period:range,day:date}=button.dataset;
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

async function loadPortfolio() {
 const items=await read("/api/projects");
 const records=await Promise.all(items.map(item=>read("/api/projects/"+item.id)));
 for(const code of Object.keys(samples)) {
   const project=records.find(item=>item.code===code);
   if(project) projects.push(fixture(project,projects.length));
 }
 if(projects.length) render();
 else $("content").textContent="Chưa có dự án mẫu";
}
loadPortfolio().catch(()=>{
 $("content").textContent="Không tải được dữ liệu mẫu. Hãy tải lại trang.";
});
