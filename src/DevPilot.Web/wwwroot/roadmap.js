function roadmapGroups(p) {
 const groups=[];
 const byPhase=new Map();
 const byMilestone=new Map();
 const byTask=new Map(p.tasks.map(t=>[t.id,t]));
 for(const node of p.roadmap.filter(n=>n.kind==="Phase")){
   const phase={...node,milestones:[],tasks:[]};
   byPhase.set(node.id,phase);
   groups.push(phase);
 }
 for(const node of p.roadmap.filter(n=>n.kind==="Milestone")){
   const milestone={...node,tasks:[]};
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
 if(unplaced.length) groups.push({title:"Chưa phân nhóm",tasks:unplaced,milestones:[]});
 return groups;
}

function roadmap(p) {
 const editable=!["Archived","Completed"].includes(p.state);
 const groups=roadmapGroups(p);
 const action=(kind,label,parent="",id="")=>editable?
   `<button type="button" class="btn-sm" data-node-kind="${kind}" data-parent="${parent}" data-node-id="${id}">${label}</button>`:"";
 const edit=node=>action(node.kind,"Sửa",node.parentId||"",node.id);
 const tasks=items=>items.map(t=>`<div class="tree-row"><span>${taskLabel(t)}
   <small>${t.deadline||""} ${warning(t)} ${dependencyText(t)}</small></span>
   <span>${badge(t.status)} ${t.status==="To Do"?edit(t):""}</span></div>`).join("");
 const milestone=m=>`<details open><summary>${groupProgress(esc(m.title),m.tasks)}</summary>
   <div class="project-actions">${edit(m)}${action("Task","+ Task",m.id)}</div>
   ${tasks(m.tasks)}</details>`;
 const tree=groups.map(group=>{
   if(group.kind==="Milestone") return milestone(group.milestones[0]);
   if(!group.kind) return `<h3>${group.title}</h3>${tasks(group.tasks)}`;
   return `<details class="phase" open><summary>${groupProgress(esc(group.title),group.tasks)}</summary>
   <div class="project-actions">${edit(group)}${action("Milestone","+ Milestone",group.id)}</div>
   ${group.milestones.map(milestone).join("")}</details>`;
 }).join("");
 return `<div class="project-actions">${action("Phase","+ Phase")}${action("Milestone","+ Milestone")}
   <a href="/api/projects/${p.uuid}/roadmap" download="roadmap.json">Xuất JSON</a>
   <a href="/api/projects/${p.uuid}/roadmap?markdown=true" download="roadmap.md">Xuất Markdown</a>
   ${editable?'<button data-import>Nhập roadmap</button>':""}</div>
   ${tree||"Chưa có roadmap"}`;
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
 return `<form id="roadmap-form" data-kind="${kind}" data-id="${nodeId}">
   <h3>${node?"Sửa":"Thêm"} ${kind}</h3><div class="fieldgrid">
   <label>Tiêu đề <input name="title" required value="${esc(node?.title||"")}"></label>
   <label>Thứ tự <input type="number" name="order" required min="0" step="1" value="${node?.order??p.roadmap.length}"></label>
   ${placement}
   ${isTask?`<label>Mã task <input name="code" required value="${esc(node?.code||"")}"></label>
   <label>Deadline <input name="deadline" type="date" value="${node?.deadline||""}"></label>`:""}
   </div>
   ${isTask&&dependencies?`<details open><summary>Dependency</summary>${dependencies}</details>`:""}
   <div class="project-actions"><button class="primary">Lưu</button><button type="button" data-cancel>Hủy</button><output></output></div>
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

function showPreview(form,preview) {
 const {changes,cancellationProposals,before,after,hash,revision}=preview;
 const previous=new Map(before.map(g=>[g.id,g]));
 const count=g=>g?`${g.accepted}/${g.total}`:"–";
 const progress=after.map(g=>`<div>${esc(g.title)} · ${count(previous.get(g.id))} → ${count(g)}</div>`).join("");
 const rows=changes.map(({before:old,after:node})=>{
   const action=!old?"Thêm":old.parentId!==node.parentId?"Chuyển":"Sửa";
   return `<details><summary>${action} ${node.kind} · ${esc(node.code||"")} ${esc(node.title)}</summary>
     <div>${old?esc(JSON.stringify(old))+" → ":""}${esc(JSON.stringify(node))}</div></details>`;
 }).join("");
 const missing=cancellationProposals.map(n=>`<div>${esc(n.code)} · ${esc(n.title)}</div>`).join("");
 form.innerHTML=`<div class="project-summary">Revision ${revision} · SHA-256 ${hash}
   <h3>Đã nghiệm thu / tổng task</h3>${progress}
   <h3>Thay đổi (${changes.length})</h3>${rows}
   ${missing?"<h3>Đề xuất hủy · giữ nguyên khi nhập</h3>"+missing:""}</div>
   ${changes.length?'<label>Lý do <input name="reason" required></label>':""}
   <div class="project-actions">${changes.length?'<button class="primary">Xác nhận nhập</button>':""}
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
   const body=preview?{commandId:crypto.randomUUID(),revision:preview.revision,
     document:preview.document,hash:preview.hash,reason:form.elements.reason.value}:
     {document:await file.text()};
   const response=await fetch(`/api/projects/${id}/roadmap/${preview?"import":"preview"}`,{
     method:"POST",headers:{"Content-Type":"application/json","X-DevPilot-CSRF":csrf},body:JSON.stringify(body)});
   if(!response.ok) throw new Error(response.status===409?await response.json():"Không xử lý được roadmap.");
   if(!form.isConnected) return;
   if(preview) await loadPortfolio(id);
   else showPreview(form,await response.json());
 } catch(error) {
   form.querySelector("output").textContent=error.message;
 } finally {
   button.disabled=false;
 }
}
