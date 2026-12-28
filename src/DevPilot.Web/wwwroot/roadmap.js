function roadmapGroups(p) {
 const groups=[];
 const byPhase=new Map();
 const byMilestone=new Map();
 const byTask=new Map(p.tasks.map(t=>[t.id,t]));
 for(const node of p.roadmap.filter(n=>n.kind==="Phase")){
   const phase={...node,summary:p.rollups.get(node.id),milestones:[],tasks:[]};
   byPhase.set(node.id,phase);
   groups.push(phase);
 }
 for(const node of p.roadmap.filter(n=>n.kind==="Milestone")){
   const milestone={...node,summary:p.rollups.get(node.id),tasks:[]};
   byMilestone.set(node.id,milestone);
   const phase=byPhase.get(node.parentId);
   if(phase) phase.milestones.push(milestone);
   else groups.push({...milestone,milestones:[milestone]});
 }
 const unplaced=[];
 for(const node of p.roadmap.filter(n=>n.kind==="Task")){
   const task=byTask.get(node.id);
   if(!task) continue;
   const milestone=byMilestone.get(node.parentId);
   if(milestone) milestone.tasks.push({...task,...node});
   else unplaced.push({...task,...node});
 }
 for(const group of groups) group.tasks=group.milestones.flatMap(m=>m.tasks);
 if(unplaced.length) groups.push({title:"Chưa phân nhóm",tasks:unplaced,summary:{accepted:0,total:unplaced.length},milestones:[]});
 return groups;
}

function roadmap(p) {
 const editable=!["Archived","Completed"].includes(p.state);
 const groups=roadmapGroups(p);
 const action=(kind,label,parent="",id="")=>editable?
   `<button type="button" class="btn-sm" data-node-kind="${kind}" data-parent="${parent}" data-node-id="${id}">${label}</button>`:"";
 const edit=node=>action(node.kind,"Sửa",node.parentId||"",node.id);
 const activeIds=new Set(p.tasks.map(t=>t.id));
 const cancelled=p.roadmap.filter(n=>n.kind==="Task"&&!activeIds.has(n.id));
 const tasks=items=>items.map(t=>`<div class="tree-row"><span>${taskLabel(t)}
   <small>${t.deadline||""} ${warning(t)} ${dependencyText(t)}</small></span>
   <span class="project-actions">${badge(t.status)} ${["To Do","In Progress","Review","Done"].includes(t.status)?edit(t):""}
   ${taskControls(p,t)}</span></div>`).join("");
 const milestone=m=>`<details open><summary>${groupProgress(esc(m.title),m)}</summary>
   <div class="project-actions">${edit(m)}${action("Task","+ Task",m.id)}</div>
   ${tasks(m.tasks)}</details>`;
 const tree=groups.map(group=>{
   if(group.kind==="Milestone") return milestone(group.milestones[0]);
   if(!group.kind) return `<h3>${group.title}</h3>${tasks(group.tasks)}`;
   return `<details class="phase" open><summary>${groupProgress(esc(group.title),group)}</summary>
   <div class="project-actions">${edit(group)}${action("Milestone","+ Milestone",group.id)}</div>
   ${group.milestones.map(milestone).join("")}</details>`;
 }).join("");
 return `<div class="project-actions">${action("Phase","+ Phase")}${action("Milestone","+ Milestone")}
   <a href="/api/projects/${p.uuid}/roadmap" download="roadmap.json">Xuất JSON</a>
   <a href="/api/projects/${p.uuid}/roadmap?markdown=true" download="roadmap.md">Xuất Markdown</a>
   ${editable?'<button data-import>Nhập roadmap</button>':""}</div>
   ${tree||"Chưa có roadmap"}
   ${cancelled.length?`<details><summary>Đã hủy (${cancelled.length})</summary>
     ${tasks(cancelled.map(n=>({...n,name:n.title,status:"Cancelled",dependencies:[]})))}</details>`:""}`;
}

function roadmapForm(p,{nodeKind:kind,nodeId,parent}) {
 const node=p.roadmap.find(n=>n.id===nodeId);
 const isTask=kind==="Task";
 const parents=p.roadmap.filter(n=>n.kind===(isTask?"Milestone":"Phase"));
 const chosen=node?.parentId||parent;
 const options=parents.map(n=>`<option value="${n.id}" ${n.id===chosen?"selected":""}>${esc(n.title)}</option>`).join("");
 const placement=kind==="Phase"?"":`<label>${isTask?"Milestone":"Phase"}
   <select name="parentId" ${isTask?"required":""}><option value="">${isTask?"Chọn milestone":"Trực tiếp trong dự án"}</option>${options}</select></label>`;
 const dependencies=p.tasks.filter(t=>t.id!==nodeId).map(t=>`<label>
   <input type="checkbox" name="prerequisites" value="${t.id}" ${node?.prerequisites.includes(t.id)?"checked":""}>
   ${taskLabel(t)} ${badge(t.status)}</label>`).join("");
 return `<form id="roadmap-form" data-kind="${kind}" data-id="${nodeId}" data-project="${p.uuid}" data-revision="${p.revision}">
   <h3>${node?"Sửa":"Thêm"} ${kind}</h3><div class="fieldgrid">
   <label>Tiêu đề <input name="title" required value="${esc(node?.title||"")}"></label>
   <label>Thứ tự <input type="number" name="order" required min="0" step="1" value="${node?.order??p.roadmap.length}"></label>
   ${placement}
   ${isTask?`<label>Mã task <input name="code" required value="${esc(node?.code||"")}"></label>
   <label>Deadline <input name="deadline" type="date" value="${node?.deadline||""}"></label>`:""}
   </div>
   ${isTask&&dependencies?`<details open><summary>Dependency</summary>${dependencies}</details>`:""}
   <div class="project-actions"><button class="primary">Xem trước</button><button type="button" data-cancel>Hủy</button><output></output></div>
   </form>`;
}

function roadmapChange(form) {
 const data=new FormData(form);
 const {kind,id}=form.dataset;
 return {create:!id,node:{id:id||crypto.randomUUID(),kind,parentId:data.get("parentId")||null,
   title:data.get("title"),order:Number(data.get("order")),code:data.get("code"),
   deadline:data.get("deadline")||null,prerequisites:data.getAll("prerequisites")}};
}

function openImport(p) {
 $("content").innerHTML=heading(p,"Roadmap")+`<form id="roadmap-import" data-project="${p.uuid}">
   <label>Roadmap JSON hoặc Markdown <input name="file" type="file" accept=".json,.md,.markdown" required></label>
   <div class="project-actions"><button class="primary">Xem trước</button>
   <button type="button" data-cancel>Hủy</button><output></output></div></form>`;
}

function progressPreview({before,after}) {
 const previous=new Map(before.map(g=>[g.id,g]));
 const count=g=>g?`${g.accepted}/${g.total}`:"–";
 const progress=after.map(g=>`<div>${esc(g.title)} · ${count(previous.get(g.id))} → ${count(g)}</div>`).join("");
 return `<h3>Đã nghiệm thu / tổng task</h3>${progress}`;
}

function showPreview(form,preview) {
 const {changes,cancellationProposals,hash,revision}=preview;
 const rows=changes.map(({before:old,after:node,invalidatesAcceptance})=>{
   const action=!old?"Thêm":old.parentId!==node.parentId?"Chuyển":"Sửa";
   return `<details><summary>${action} ${node.kind} · ${esc(node.code||"")} ${esc(node.title)}${invalidatesAcceptance?" · Vô hiệu nghiệm thu, về Review":""}</summary>
     <div>${old?esc(JSON.stringify(old))+" → ":""}${esc(JSON.stringify(node))}</div></details>`;
 }).join("");
 const missing=cancellationProposals.map(n=>`<div>${esc(n.code)} · ${esc(n.title)}</div>`).join("");
 form.innerHTML=`<div class="project-summary">Revision ${revision} · SHA-256 ${hash}
   ${progressPreview(preview)}
   <h3>Thay đổi (${changes.length})</h3>${rows}
   ${missing?"<h3>Đề xuất hủy · giữ nguyên khi nhập</h3>"+missing:""}</div>
   ${changes.length?approvalFields():""}
   <div class="project-actions">${changes.length?`<button class="primary">Xác nhận ${form.id==="roadmap-form"?"lưu":"nhập"}</button>`:""}
   <button type="button" data-cancel>Hủy</button><output></output></div>`;
 form.preview=preview;
}

async function importRoadmap(form) {
 const id=form.dataset.project;
 const button=form.querySelector(".primary");
 if(button.disabled) return;
 button.disabled=true;
 try {
   const preview=form.preview;
   const file=form.elements.file?.files[0];
   if(file?.size>1048576) throw new Error("Tệp vượt quá 1 MiB.");
   const editor=form.id==="roadmap-form";
   const path=editor?(preview?"":"editor-preview"):(preview?"import":"preview");
   const body=editor
     ? (preview?form.change:{...roadmapChange(form),revision:Number(form.dataset.revision)})
     : {document:preview?.document??await file.text()};
   if(preview) Object.assign(body,approval(form),{hash:preview.hash,proof:preview.proof});
   const response=await fetch(`/api/projects/${id}/roadmap${path?"/"+path:""}`,{
     method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(body)});
   if(!response.ok) throw new Error(response.status===409?await response.json():"Không xử lý được roadmap.");
   if(!form.isConnected) return;
   if(preview) await loadPortfolio(id);
   else {
     form.change=body;
     showPreview(form,await response.json());
   }
 } catch(error) {
   form.querySelector("output").textContent=error.message;
 } finally {
   button.disabled=false;
 }
}

function approvalFields() {
 return `<label>Lý do <input name="reason" required pattern=".*\\S.*"></label>
   <label><input type="checkbox" name="confirmed" required> Owner xác nhận</label>`;
}

function approval(form) {
 return {commandId:crypto.randomUUID(),revision:form.preview.revision,
   confirmed:form.elements.confirmed.checked,reason:form.elements.reason.value.trim()};
}

const decisionLabels={Start:"Bắt đầu",Submit:"Gửi Review",Return:"Trả về",Block:"Chặn",Unblock:"Gỡ chặn",
 Accept:"Nghiệm thu",Reopen:"Mở lại",Cancel:"Hủy task",Restore:"Khôi phục",
 History:"Lịch sử nghiệm thu",Invalidate:"Vô hiệu nghiệm thu",Legacy:"Nghiệm thu từ dữ liệu cũ"};

const transitions={
 "To Do":{"In Progress":"Start"},
 "In Progress":{"Review":"Submit"},
 Review:{"In Progress":"Return",Done:"Accept"},
 Done:{Review:"Reopen"}
};
function taskMoves(p,t) {
 if(["Archived","Completed"].includes(p.state)) return [];
 return Object.entries(transitions[t.status]||{}).filter(([,action])=>
   ["Return","Reopen"].includes(action)||(!t.blocker&&!t.dependencies.length));
}
function taskControls(p,t,board=false) {
 const button=action=>`<button type="button" class="btn-sm" data-task-action="${action}" data-task-id="${t.id}">${decisionLabels[action]}</button>`;
 const history=board?"":button("History");
 if(["Archived","Completed"].includes(p.state)) return history;
 if(t.status==="Cancelled") return button("Restore")+history;
 const moves=taskMoves(p,t).map(([,action])=>button(action)).join("");
 const flag=["To Do","In Progress","Review"].includes(t.status)?button(t.blocker?"Unblock":"Block"):"";
 return moves+flag+(board?"":button("Cancel"))+history;
}

async function openDecision(p,{taskId,taskAction:action}) {
 const task=p.roadmap.find(t=>t.id===taskId);
 const path=`/api/projects/${p.uuid}/tasks/${taskId}`;
 const content=$("content");
 content.innerHTML=heading(p,decisionLabels[action])+`<section class="project-summary">
   <h3>${esc(task.code)} · ${esc(task.title)}</h3>
   <div data-decision><output>Đang tải…</output></div>
   <div class="project-actions"><button type="button" data-cancel>Quay lại</button></div></section>`;
 const panel=content.querySelector("[data-decision]");
 try {
   if(action==="History"){
     const events=await read(path+"/history");
     panel.innerHTML=events.map(e=>`<div class="tree-row"><span>${esc(decisionLabels[e.action])} ·
       ${new Date(e.at).toLocaleString("vi-VN")} · Nội dung v${e.contentRevision}
       <small>Owner ${esc(e.owner)}</small></span>
       <span>${esc(e.reason)}${e.evidenceRef?`<small>Chứng cứ ${esc(e.evidenceRef)}</small>`:""}</span></div>`).join("")||"Chưa có lịch sử nghiệm thu.";
     return;
   }
   const scope=action==="Cancel"||action==="Restore";
   const preview=scope?await read(path+"/preview?action="+action):{revision:p.revision};
   if(preview.revision!==p.revision) throw new Error("Dự án đã thay đổi. Hãy tải lại trang.");
   const current=p.tasks.find(t=>t.id===taskId)?.status||"Cancelled";
   const target={Start:"In Progress",Submit:"Review",Return:"In Progress",Accept:"Done",Reopen:"Review",Cancel:"Cancelled",Restore:"To Do"}[action]||current;
   panel.innerHTML=`<form id="decision-form">
     <p>${badge(current)} → ${badge(target)} ${current==="Done"?"· Vô hiệu nghiệm thu":""}</p>
     ${scope?progressPreview(preview):""}
     ${action==="Accept"?'<label>Chứng cứ <input name="evidenceRef" required pattern=".*\\S.*"></label>':""}
     ${approvalFields()}
     <div class="project-actions"><button class="primary">Xác nhận ${decisionLabels[action]}</button><output></output></div>
     </form>`;
   const form=panel.querySelector("form");
   form.preview=preview;
   form.decision={path,action,id:p.uuid};
   if(form.isConnected) form.querySelector("input").focus();
 } catch(error) {
   panel.querySelector("output").textContent=error.message;
 }
}

async function saveDecision(form) {
 const {path,action,id}=form.decision;
 const button=form.querySelector(".primary");
 if(button.disabled) return;
 button.disabled=true;
 try {
   const response=await fetch(path+"/decision",{
     method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},
     body:JSON.stringify({...approval(form),action,previewHash:form.preview.hash,
       evidenceRef:form.elements.evidenceRef?.value.trim()})});
   if(!response.ok) throw new Error(response.status===409?await response.json():"Không lưu được quyết định.");
   if(form.isConnected) await loadPortfolio(id);
 } catch(error) {
   form.querySelector("output").textContent=error.message;
 } finally {
   button.disabled=false;
 }
}
