const icons = {
  school:'<path d="M3 10 12 4l9 6v10H3z"/><path d="M9 20v-6h6v6M8 10h.01M16 10h.01"/>',
  grid:'<rect x="3" y="3" width="8" height="8" rx="2"/><rect x="14" y="3" width="7" height="8" rx="2"/><rect x="3" y="14" width="8" height="7" rx="2"/><rect x="14" y="14" width="7" height="7" rx="2"/>',
  users:'<path d="M16 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="10" cy="7" r="4"/><path d="M20 21v-2a4 4 0 0 0-3-3.9M16 3.2a4 4 0 0 1 0 7.6"/>',
  book:'<path d="M3 5.5c4-1 7-.4 9 1.5 2-1.9 5-2.5 9-1.5v13c-4-1-7-.4-9 1.5-2-1.9-5-2.5-9-1.5zM12 7v13"/>',
  check:'<rect x="4" y="5" width="16" height="16" rx="2"/><path d="M8 3v4M16 3v4m-8 7 3 3 5-6"/>',
  layers:'<path d="m12 3 9 5-9 5-9-5 9-5zm-9 9 9 5 9-5m-18 5 9 5 9-5"/>',
  search:'<circle cx="10.5" cy="10.5" r="6.5"/><path d="m16 16 5 5"/>',
  bell:'<path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/>',
  down:'<path d="m6 9 6 6 6-6"/>', right:'<path d="m9 6 6 6-6 6"/>',
  calendar:'<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M7 3v4m10-4v4M3 10h18"/>',
  chart:'<path d="M4 20h17M7 16v-5m5 5V5m5 11V8"/>',
  link:'<path d="m10 13 4-4m-6 7-1 1a4 4 0 0 1-6-6l4-4a4 4 0 0 1 6 0m2 1 1-1a4 4 0 0 1 6 6l-4 4a4 4 0 0 1-6 0" transform="translate(1 0)"/>',
  menu:'<path d="M3 6h18M3 12h18M3 18h18"/>',
  close:'<path d="m6 6 12 12M18 6 6 18"/>',
  plus:'<path d="M12 5v14M5 12h14"/>',
  spark:'<path d="m12 2 2.5 7.5L22 12l-7.5 2.5L12 22l-2.5-7.5L2 12l7.5-2.5z"/>',
  cap:'<path d="m2 9 10-5 10 5-10 5-10-5zm4 3v5c4 3 8 3 12 0v-5m4-3v7"/>',
  settings:'<circle cx="12" cy="12" r="3"/><path d="m9 3 1-1h4l1 3 3 1 3 1v4l-2 2 1 3-3 3-3-1-2 3H8l-1-3-3-1-1-4 2-2-1-3 3-3z"/>',
  clock:'<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>'
};
const icon=(name,size=20)=>'<svg width="'+size+'" height="'+size+'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">'+(icons[name]||icons.grid)+'</svg>';
const esc=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const dateISO=d=>[d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-');
const today=()=>dateISO(new Date());
const monthAt=n=>{const d=new Date();return new Date(d.getFullYear(),d.getMonth()+n,1)};
const fmtDate=s=>{if(!s)return '—';const d=new Date(s+'T12:00:00');return Number.isNaN(d.getTime())?'—':d.toLocaleDateString('en-US',{month:'short',day:'numeric',year:'numeric'})};
const initials=s=>String(s||'MS').split(/\s+/).filter(Boolean).slice(0,2).map(x=>x[0]).join('').toUpperCase();
const colors=['violet','blue','mint','amber'];
const navItems=[
  ['overview','Overview','grid'],['students','Students','users'],['classes','Classes','book'],
  ['enrollments','Enrollments','layers'],['attendance','Attendance','check']
];
const state={mode:'disconnected',role:'Admin',page:'overview',token:'',email:'',data:{students:[],classes:[],enrollments:[],summary:[],history:[]},selectedClass:'',month:today().slice(0,7),enrollmentId:'',error:'',loading:false,query:'',menu:false};
function aggregate(rows){
  const total=rows.reduce((a,r)=>a+Number(r.totalMarkedDays||0),0);
  const present=rows.reduce((a,r)=>a+Number(r.presentDays||0),0);
  return {total,present,rate:total?Math.round(100*present/total):null};
}
async function api(path,options={}){
  const res=await fetch('/api/'+path,{...options,headers:{'Content-Type':'application/json',...(state.token?{Authorization:'Bearer '+state.token}:{}),...options.headers}});
  let body;try{body=await res.json()}catch{throw new Error('The API returned an unexpected response.')}
  if(!res.ok||body.success===false)throw new Error(body.errors?.join(' · ')||body.message||'Request failed ('+res.status+').');
  return body.data??body;
}
function post(path,data){return api(path,{method:'POST',body:JSON.stringify(data)})}
function currentNav(){
  if(state.role==='Student')return [['overview','Overview','grid'],['myclass','My class','book'],['attendance','My attendance','check']];
  return navItems.filter(x=>state.role==='Admin'||x[0]!=='enrollments');
}
function roleName(){return state.mode==='disconnected'?'School workspace':state.role+' workspace'}
function pageTitle(){return currentNav().find(x=>x[0]===state.page)?.[1]||'Overview'}
function render(){
  const nav=currentNav();
  document.getElementById('app').innerHTML='<div class="shell"><button class="scrim '+(state.menu?'show':'')+'" data-action="menu" aria-label="Close navigation"></button>'+
  '<aside class="sidebar '+(state.menu?'open':'')+'"><div class="brand"><div class="brand-mark">'+icon('cap',25)+'</div><div><div class="brand-name">MiniSchool</div><div class="brand-sub">Management</div></div></div>'+
  '<div class="workspace-label">Workspace</div><div class="workspace-card"><div class="workspace-icon">'+icon('school',19)+'</div><div><strong>'+esc(roleName())+'</strong><small>'+(state.mode==='disconnected'?'Not signed in':'Connected API')+'</small></div></div>'+
  '<div class="nav-label">Navigation</div><nav class="nav" aria-label="Main navigation">'+nav.map(([id,label,ic])=>'<button data-page="'+id+'" class="'+(state.page===id?'active':'')+'">'+icon(ic,19)+esc(label)+'</button>').join('')+'</nav>'+
  '<div class="sidebar-bottom"><button class="connection" data-action="connection"><div class="workspace-icon">'+icon('settings',19)+'</div><div><strong>Connection</strong><small>'+(state.mode==='disconnected'?'Sign in':'API connected')+'</small></div></button></div></aside>'+
  '<main class="main"><header class="topbar"><div class="crumb"><button class="icon-btn mobile-toggle" data-action="menu" aria-label="Open navigation">'+icon('menu',19)+'</button><span class="desktop-crumb">Workspace</span><span class="desktop-crumb">'+icon('right',14)+'</span><b>'+esc(pageTitle())+'</b></div>'+
  '<div class="top-actions"><button class="search-trigger" data-action="search" aria-label="Search navigation">'+icon('search',17)+'<span>Search pages</span><kbd>Ctrl K</kbd></button>'+
  (state.mode==='disconnected'?'<button class="primary top-connect" data-action="connection">Sign in</button>':'')+
  '<button class="profile" data-action="profile" aria-label="Account and workspace menu"><span class="avatar">'+esc(initials(state.email||(state.mode==='disconnected'?'MiniSchool':state.role)))+'</span><span class="profile-text"><strong>'+(state.mode==='disconnected'?'Workspace':esc(state.role))+'</strong><small>'+(state.mode==='disconnected'?'Not signed in':'Signed in')+'</small></span>'+icon('down',15)+'</button></div></header>'+
  '<div class="content">'+(state.mode==='live'&&state.role==='Student'&&!state.enrollmentId?'<div class="notice">Choose your enrollment to view attendance. <button class="text-link" data-action="connection">Open Connection</button></div>':'')+(state.error?'<div class="notice">'+esc(state.error)+' <button class="text-link" data-action="refresh">Retry</button></div>':'')+
  (state.loading?'<div class="panel empty">Loading workspace…</div>':state.page==='overview'?overview():listPage())+'</div></main></div>';
}
function heading(title,subtitle){
  return '<div class="page-heading"><div><h1>'+esc(title)+'</h1><p class="subtitle">'+esc(subtitle)+'</p></div><div class="date-pill">'+icon('calendar',15)+esc(new Date().toLocaleDateString('en-US',{weekday:'short',month:'short',day:'numeric',year:'numeric'}))+'</div></div>';
}
function hero(){
  const messages={Admin:['School overview','Your school’s people, classes and attendance in one workspace.'],Teacher:['Teaching overview','Review your class rosters and record attendance.'],Student:['Learning overview','Explore your class information and attendance history.']};
  const [title,copy]=messages[state.role];
  return '<section class="hero"><div class="hero-copy"><div class="eyebrow">'+icon('spark',14)+' '+(state.mode==='disconnected'?'MiniSchool workspace':esc(state.role)+' dashboard')+'</div><h2>'+title+'</h2><p>'+copy+'</p>'+
    (state.mode==='disconnected'?'<button class="hero-button" data-action="connection">'+icon('link',16)+' Sign in to MiniSchool</button>':'')+'</div>'+art()+'</section>';
}
function art(){return `<svg class="hero-art" viewBox="0 0 300 190" aria-hidden="true">
<defs>
 <linearGradient id="building" x2="1" y2="1"><stop stop-color="#e8dfff"/><stop offset="1" stop-color="#a99bf9"/></linearGradient>
 <linearGradient id="roof" x2="1" y2="1"><stop stop-color="#ffd999"/><stop offset="1" stop-color="#f69b77"/></linearGradient>
</defs>
<circle cx="176" cy="89" r="75" fill="#ffffff0d" stroke="#ffffff33"/>
<circle cx="176" cy="89" r="59" fill="none" stroke="#ffffff22" stroke-dasharray="3 5"/>
<circle cx="230" cy="30" r="13" fill="#ffd799"/>
<path d="m35 158 132-28 111 27-132 32z" fill="#282174" opacity=".48"/>
<path d="m51 151 116-26 99 25-118 29z" fill="#8a7af0"/>
<path d="m69 102 89-22 83 21-91 24z" fill="#c9b9ff"/>
<path d="m69 102 81 23v35l-81-23z" fill="url(#building)"/>
<path d="m150 125 91-24v35l-91 24z" fill="#9180e8"/>
<path d="m65 100 91-24 90 23-94 26z" fill="url(#roof)"/>
<path d="m109 76 39-11 43 12-40 12z" fill="#f2d8ff"/>
<path d="m109 76 42 13v39l-42-13z" fill="#dfd2ff"/>
<path d="m151 89 40-12v39l-40 12z" fill="#a795ef"/>
<path d="m104 75 44-24 48 24-45 15z" fill="#ffd29a"/>
<path d="m148 51 1-17" stroke="#f9e2ff" stroke-width="2"/>
<path d="m149 34 22 5-22 7z" fill="#8de4d5"/>
<g fill="#6653c5">
 <path d="m78 113 10 3v11l-10-3z m16 5 10 3v11l-10-3z m65 12 11-3v11l-11 3z m17-5 11-3v11l-11 3z m18-5 11-3v11l-11 3z m18-5 11-3v11l-11 3z"/>
 <path d="m118 89 9 3v12l-9-3z m15 5 9 3v12l-9-3z m26 1 10-3v11l-10 3z m15-5 10-3v11l-10 3z"/>
</g>
<path d="m128 128 15 5v24l-15-5z" fill="#7664ce"/>
<path d="m54 85v13m-6-6h12 M258 77v10m-5-5h10" stroke="#f8e7ff" stroke-width="2" stroke-linecap="round"/>
<circle cx="55" cy="142" r="5" fill="#83e0cf"/><circle cx="253" cy="140" r="4" fill="#83e0cf"/>
</svg>`}
function stat(ic,color,value,label,note){
  return '<article class="stat"><div class="stat-top"><div class="stat-icon '+color+'">'+icon(ic,21)+'</div></div><div class="stat-value">'+esc(value??'—')+'</div><div class="stat-label">'+esc(label)+'</div><div class="stat-note">'+esc(note)+'</div></article>';
}
function overview(){
  const d=state.data,a=aggregate(d.summary),empty=state.mode!=='live';
  const value=n=>empty?'—':n;
  let stats;
  if(state.role==='Student'){
    const r=d.summary[0]||{};
    stats=stat('check','violet',a.rate===null?'—':a.rate+'%','Attendance rate','Current month')+
      stat('calendar','blue',r.presentDays??'—','Present days','Current month')+
      stat('clock','amber',r.lateDays??'—','Late days','Current month')+
      stat('close','mint',r.absentDays??'—','Absent days','Current month');
  }else{
    stats=stat('users','violet',value(d.students.length),'Students','School roster')+
      stat('book','blue',value(d.classes.length),'Classes','Available classes')+
      stat('layers','mint',value(d.enrollments.length),'Enrollments','Across available classes')+
      stat('check','amber',a.rate===null?'—':a.rate+'%','Attendance rate','Selected class · this month');
  }
  return heading(empty?'School dashboard':state.role+' dashboard','Your school workspace at a glance.')+hero()+
    '<div class="stats">'+stats+'</div>'+
    '<div class="grid-panels"><section class="panel trend-panel"><div class="panel-head"><div><div class="section-kicker">Attendance analytics</div><h2>Attendance trend</h2><p class="panel-caption">Monthly presence rate · last 6 months</p></div>'+
    (state.role!=='Student'?classSelect('trend-class'):'')+'</div><div class="chart-legend"><span><i class="dot" style="background:#6258e5"></i>Present rate</span></div>'+chart(d.history)+'</section>'+
    '<section class="panel"><div class="section-kicker">Monthly breakdown</div><h2>Attendance mix</h2><p class="panel-caption">'+esc(monthLabel(state.month))+' · present, absent and late</p>'+attendanceDonut(d.summary)+'</section></div>'+
    '<div class="grid-panels lower-grid"><section class="panel"><div class="panel-head"><div><div class="section-kicker">Class overview</div><h2>'+(state.role==='Student'?'My class':'Class enrollment')+'</h2><p class="panel-caption">'+(state.role==='Student'?'Current enrollment':'Active enrollments by class')+'</p></div>'+
    '<button class="text-link" data-page="'+(state.role==='Student'?'myclass':'classes')+'">View '+icon('right',13)+'</button></div>'+classSnapshot()+'</section>'+
    (state.role==='Student'?historyTable(true):studentTable(d.students.slice(0,5),true))+'</div>';
}
function attendanceDonut(rows){
  const totals=[0,0,0];
  for(const r of rows){totals[0]+=Number(r.presentDays||0);totals[1]+=Number(r.absentDays||0);totals[2]+=Number(r.lateDays||0)}
  const total=totals.reduce((a,b)=>a+b,0),colors=['#6258e5','#f1a17d','#e7b64f'];
  let offset=0;
  const rings=total?totals.map((v,i)=>{
    const length=100*v/total,part='<circle cx="60" cy="60" r="46" fill="none" stroke="'+colors[i]+'" stroke-width="15" pathLength="100" stroke-dasharray="'+length+' '+(100-length)+'" stroke-dashoffset="'+(-offset)+'" transform="rotate(-90 60 60)"/>';
    offset+=length;return v?part:'';
  }).join(''):'';
  return '<div class="donut-layout"><div class="donut"><svg viewBox="0 0 120 120" role="img" aria-label="Attendance breakdown, '+total+' records"><circle cx="60" cy="60" r="46" fill="none" stroke="#eceef7" stroke-width="15"/>'+rings+'</svg><div class="donut-center"><strong>'+(total||'—')+'</strong><small>Records</small></div></div>'+
    '<div class="donut-legend">'+['Present','Absent','Late'].map((label,i)=>'<div><span><i class="dot" style="background:'+colors[i]+'"></i>'+label+'</span><b>'+(total?totals[i]:'—')+'</b></div>').join('')+'</div></div>';
}
function classSelect(action){
  const classes=state.data.classes;
  return '<select class="select" aria-label="Select class" data-select="'+action+'">'+
    (classes.length?'':'<option>No classes</option>')+classes.map(c=>'<option value="'+esc(c.id)+'" '+(String(c.id)===String(state.selectedClass)?'selected':'')+'>'+esc(c.name)+'</option>').join('')+'</select>';
}
function chart(points){
  const w=560,h=205,left=39,right=13,top=12,bottom=34,pw=w-left-right,ph=h-top-bottom;
  const usable=points.filter(p=>p.rate!==null);
  if(!points.length)return '<div class="empty">Attendance data unavailable.</div>';
  const xy=points.map((p,i)=>({x:left+pw*i/Math.max(points.length-1,1),y:p.rate===null?null:top+ph*(1-p.rate/100),...p}));
  const segments=[];let seg=[];
  for(const p of xy){if(p.y===null){if(seg.length)segments.push(seg);seg=[]}else seg.push(p)}
  if(seg.length)segments.push(seg);
  function line(s){return s.map((p,i)=>i===0?'M'+p.x+' '+p.y:'L'+p.x+' '+p.y).join(' ')}
  const grid=[0,25,50,75,100].map(v=>{const y=top+ph*(1-v/100);return '<line x1="'+left+'" x2="'+(w-right)+'" y1="'+y+'" y2="'+y+'" stroke="#e5e8f2" stroke-dasharray="4 4"/><text x="'+(left-8)+'" y="'+(y+4)+'" text-anchor="end" fill="#737c92" font-size="10">'+v+'%</text>'}).join('');
  const areas=segments.map(s=>'<path d="'+line(s)+' L'+s[s.length-1].x+' '+(top+ph)+' L'+s[0].x+' '+(top+ph)+' Z" fill="url(#area)"/><path d="'+line(s)+'" fill="none" stroke="#6258e5" stroke-width="3" stroke-linejoin="round" stroke-linecap="round"/>').join('');
  const dots=xy.map(p=>(p.y===null?'':'<circle cx="'+p.x+'" cy="'+p.y+'" r="4" fill="#6258e5" stroke="white" stroke-width="2"><title>'+esc(p.label)+': '+p.rate+'%</title></circle>')+'<text x="'+p.x+'" y="'+(h-9)+'" text-anchor="middle" fill="#737c92" font-size="11">'+esc(p.label)+'</text>').join('');
  return (usable.length?'':'<div class="chart-empty-label">No attendance records yet</div>')+'<div class="chart-wrap"><svg viewBox="0 0 '+w+' '+h+'" role="img" aria-label="Monthly attendance rate chart"><defs><linearGradient id="area" x1="0" x2="0" y1="0" y2="1"><stop stop-color="#7369ed" stop-opacity=".27"/><stop offset="1" stop-color="#7369ed" stop-opacity=".025"/></linearGradient></defs>'+grid+areas+dots+'</svg></div>';
}
function classSnapshot(){
  if(state.role==='Student'){
    const e=state.data.enrollments[0];
    return e?'<div class="class-row"><div class="class-tile violet">'+icon('book',20)+'</div><div class="class-info"><strong>'+esc(e.className)+'</strong><small>'+esc(e.academicYear)+'</small></div></div>':'<div class="empty">Select your enrollment in Connection to view your class.</div>';
  }
  const cs=state.data.classes.slice(0,4);
  const counts=cs.map(c=>state.data.enrollments.filter(e=>e.classId===c.id&&e.isActive!==false).length);
  const max=Math.max(1,...counts);
  return cs.length?'<div class="class-list">'+cs.map((c,i)=>'<div class="class-row"><div class="class-tile '+colors[i%4]+'">'+icon('book',18)+'</div><div class="class-info"><strong>'+esc(c.name)+'</strong><small>'+counts[i]+' enrolled</small><div class="progress"><span style="width:'+Math.round(counts[i]/max*100)+'%"></span></div></div></div>').join('')+'</div>':'<div class="empty">No classes yet.</div>';
}
function studentTable(students,compact=false){
  return '<section class="panel table-panel"><div class="panel-head"><div><h2>'+(compact?'Recent students':'Student directory')+'</h2><p class="panel-caption">'+(compact?'A quick look at the student roster':'Browse and manage student records')+'</p></div>'+
    (compact?'<button class="text-link" data-page="students">View all '+icon('right',13)+'</button>':'')+'</div>'+
    (students.length?'<div class="table-scroll"><table><thead><tr><th>Student</th><th>Admission no.</th><th>Status</th></tr></thead><tbody>'+students.map((s,i)=>'<tr><td><div class="person-cell"><span class="avatar '+colors[i%4]+'">'+esc(initials(s.fullName))+'</span>'+esc(s.fullName)+'</div></td><td>'+esc(s.admissionNo)+'</td><td><span class="tag '+(s.isActive?'':'warn')+'">'+(s.isActive?'Active':'Inactive')+'</span></td></tr>').join('')+'</tbody></table></div>':'<div class="empty">No students found.</div>')+'</section>';
}
function historyTable(compact=false){
  const rows=state.data.historyRecords||[];
  const label=s=>({1:'Present',2:'Absent',3:'Late',Present:'Present',Absent:'Absent',Late:'Late'}[s]||'Unknown');
  return '<section class="panel table-panel"><div class="panel-head"><div><h2>'+(compact?'Recent attendance':'Attendance records')+'</h2><p class="panel-caption">Your recorded attendance history</p></div>'+
    (compact?'<button class="text-link" data-page="attendance">View all '+icon('right',13)+'</button>':'')+'</div>'+
    (rows.length?'<div class="table-scroll"><table><thead><tr><th>Date</th><th>Status</th><th>Remarks</th></tr></thead><tbody>'+(compact?rows.slice(0,5):rows).map(r=>{const l=label(r.status);return '<tr><td>'+esc(fmtDate(r.date))+'</td><td><span class="tag '+(l==='Absent'?'bad':l==='Late'?'warn':'')+'">'+l+'</span></td><td>'+esc(r.remarks||'—')+'</td></tr>'}).join('')+'</tbody></table></div>':'<div class="empty">No attendance records available.</div>')+'</section>';
}
function listPage(){
  const d=state.data;
  if(state.page==='students'){
    const q=state.query.toLowerCase();
    const list=d.students.filter(s=>(s.fullName+' '+s.admissionNo).toLowerCase().includes(q));
    return heading('Students','Browse the school’s student directory.')+
      '<div class="toolbar"><input class="field" id="list-search" placeholder="Search name or admission no." value="'+esc(state.query)+'"><button class="primary" data-action="create-student">'+icon('plus',16)+' Add student</button></div>'+
      studentTable(list);
  }
  if(state.page==='classes'||state.page==='myclass'){
    const cs=state.page==='myclass'?d.classes.filter(c=>d.enrollments.some(e=>e.classId===c.id)):d.classes;
    return heading(state.page==='myclass'?'My class':'Classes','Explore class details and enrollment counts.')+
      (state.role==='Admin'?'<div class="toolbar"><button class="primary" data-action="create-class">'+icon('plus',16)+' Create class</button></div>':'')+
      '<div class="class-cards">'+(cs.length?cs.map((c,i)=>'<section class="panel"><div class="class-tile '+colors[i%4]+'">'+icon('book',20)+'</div><h2 style="margin-top:12px">'+esc(c.name)+'</h2><p class="subtitle">'+esc(c.description||'No description')+'</p><p class="panel-caption" style="margin-top:12px">'+d.enrollments.filter(e=>e.classId===c.id).length+' available enrollment(s)</p>'+
      (state.role!=='Student'?'<button class="text-link" data-class="'+esc(c.id)+'">View roster '+icon('right',13)+'</button>':'')+'</section>').join(''):'<div class="panel empty">No classes available.</div>')+'</div>';
  }
  if(state.page==='enrollments'){
    return heading('Enrollments','Review student placement by class and academic year.')+
      '<div class="toolbar"><button class="primary" data-action="enroll">'+icon('plus',16)+' Enroll student</button></div>'+enrollmentTable(d.enrollments);
  }
  if(state.page==='attendance'){
    if(state.role==='Student')return heading('My attendance','Review your attendance history.')+historyTable();
    return heading('Attendance','Review monthly attendance by class and record a new entry.')+
      '<div class="toolbar">'+classSelect('attendance-class')+'<input class="field" type="month" aria-label="Attendance month" data-select="month" value="'+esc(state.month)+'"><button class="primary" data-action="mark">'+icon('plus',16)+' Mark attendance</button></div>'+
      '<section class="panel table-panel"><div class="panel-head"><div><h2>Monthly summary</h2><p class="panel-caption">Selected class and month</p></div></div>'+
      (d.summary.length?'<div class="table-scroll"><table><thead><tr><th>Student</th><th>Present</th><th>Absent</th><th>Late</th><th>Rate</th></tr></thead><tbody>'+d.summary.map(r=>'<tr><td>'+esc(r.studentName)+'</td><td>'+esc(r.presentDays)+'</td><td>'+esc(r.absentDays)+'</td><td>'+esc(r.lateDays)+'</td><td><span class="tag neutral">'+esc(Math.round(r.attendancePercentage||0))+'%</span></td></tr>').join('')+'</tbody></table></div>':'<div class="empty">No monthly records found.</div>')+'</section>';
  }
  return '';
}
function enrollmentTable(rows){
  return '<section class="panel table-panel"><div class="panel-head"><div><h2>Enrollment list</h2><p class="panel-caption">Available class placements</p></div></div>'+
    (rows.length?'<div class="table-scroll"><table><thead><tr><th>Student</th><th>Class</th><th>Academic year</th><th>Status</th></tr></thead><tbody>'+rows.map(e=>'<tr><td>'+esc(e.studentName)+'</td><td>'+esc(e.className)+'</td><td>'+esc(e.academicYear)+'</td><td><span class="tag '+(e.isActive?'':'warn')+'">'+(e.isActive?'Active':'Inactive')+'</span></td></tr>').join('')+'</tbody></table></div>':'<div class="empty">No enrollments found.</div>')+'</section>';
}

let loadVersion=0;
function monthLabel(ym){const d=new Date(ym+'-01T12:00:00');return d.toLocaleDateString('en-US',{month:'long',year:'numeric'})}
function monthPoints(){
  return Array.from({length:6},(_,i)=>{const d=monthAt(i-5);return {ym:dateISO(d).slice(0,7),label:d.toLocaleDateString('en-US',{month:'short'}),rate:null}});
}
function summaryFromHistory(records,ym){
  const r=records.filter(x=>String(x.date).startsWith(ym));
  const count=n=>r.filter(x=>x.status===n||x.status===({1:'Present',2:'Absent',3:'Late'}[n])).length;
  return [{studentName:state.email||'Student',presentDays:count(1),absentDays:count(2),lateDays:count(3),totalMarkedDays:r.length,attendancePercentage:r.length?100*count(1)/r.length:0}];
}
async function load(){
  const version=++loadVersion;
  state.error='';
  if(state.mode==='disconnected'){
    state.data={students:[],classes:[],enrollments:[],summary:[],history:monthPoints(),historyRecords:[]};
    state.loading=false;render();return;
  }
  state.loading=true;render();
  try{
    const classes=await api('classes');
    if(version!==loadVersion)return;
    if(!classes.some(c=>String(c.id)===String(state.selectedClass)))state.selectedClass=String(classes[0]?.id||'');
    let students=[],enrollments=[],summary=[],historyRecords=[],history=monthPoints();
    if(state.role==='Student'){
      if(state.enrollmentId){
        historyRecords=await api('attendance/enrollment/'+encodeURIComponent(state.enrollmentId));
        historyRecords.sort((a,b)=>String(b.date).localeCompare(String(a.date)));
        summary=summaryFromHistory(historyRecords,state.month);
        history=history.map(p=>({...p,rate:aggregate(summaryFromHistory(historyRecords,p.ym)).rate}));
        const c=classes.find(x=>String(x.id)===String(state.selectedClass));
        if(c)enrollments=[{id:Number(state.enrollmentId),classId:c.id,className:c.name,academicYear:'Selected class'}];
      }
    }else{
      const results=await Promise.allSettled([api('students'),...classes.map(c=>api('enrollments/class/'+c.id))]);
      if(results[0].status==='fulfilled')students=results[0].value;
      else state.error='The student directory could not be loaded. '+results[0].reason.message;
      enrollments=results.slice(1).flatMap(r=>r.status==='fulfilled'?r.value:[]);
      if(results.slice(1).some(r=>r.status==='rejected'))state.error+=(state.error?' ':'')+'Some class enrollments could not be loaded.';
      if(state.selectedClass){
        const getSummary=ym=>{const [year,month]=ym.split('-');return api('attendance/summary?'+new URLSearchParams({classId:state.selectedClass,year,month}))};
        const months=[...new Set([...history.map(p=>p.ym),state.month])];
        const summaries=await Promise.allSettled(months.map(getSummary));
        const byMonth=new Map(months.map((m,i)=>[m,summaries[i].status==='fulfilled'?summaries[i].value:null]));
        if(byMonth.get(state.month)===null)state.error+=(state.error?' ':'')+'The monthly attendance summary could not be loaded.';
        summary=byMonth.get(state.month)||[];
        history=history.map(p=>({...p,rate:byMonth.get(p.ym)===null?null:aggregate(byMonth.get(p.ym)||[]).rate}));
      }
    }
    if(version!==loadVersion)return;
    state.data={classes,students,enrollments,summary,history,historyRecords};
  }catch(e){
    if(version!==loadVersion)return;
    state.error=e.message||'Unable to load the workspace.';
    state.data={classes:[],students:[],enrollments:[],summary:[],history:[],historyRecords:[]};
  }
  if(version===loadVersion){state.loading=false;render()}
}
const overlay=document.getElementById('overlay-root');
let lastFocus=null;
function closeDialog(){overlay.innerHTML='';if(lastFocus?.isConnected)lastFocus.focus();lastFocus=null}
function dialog(title,content){
  if(!overlay.innerHTML)lastFocus=document.activeElement;
  overlay.innerHTML='<div class="overlay" data-backdrop><section class="dialog" role="dialog" aria-modal="true" aria-label="'+esc(title)+'"><div class="dialog-head"><h2>'+esc(title)+'</h2><button class="icon-btn" data-action="close" aria-label="Close dialog">'+icon('close',17)+'</button></div>'+content+'</section></div>';
  overlay.querySelector('input,select,button:not([data-action="close"])')?.focus();
}
function option(value,label,selected=false){return '<option value="'+esc(value)+'" '+(selected?'selected':'')+'>'+esc(label)+'</option>'}
function input(label,name,type='text',extra=''){return '<label>'+esc(label)+'<input class="input" name="'+name+'" type="'+type+'" required '+extra+'></label>'}
function selectField(label,name,options){return '<label>'+esc(label)+'<select class="input" name="'+name+'" required>'+options+'</select></label>'}
function formDialog(title,kind,fields,button){
  dialog(title,'<form class="form" data-form="'+kind+'">'+fields+'<div class="form-error" role="alert"></div><button class="primary" type="submit">'+esc(button)+'</button></form>');
}
function connectionDialog(){
  if(state.mode==='live'){
    dialog('API connection','<p class="subtitle">Signed in as '+esc(state.email)+' · '+esc(state.role)+'</p>'+
      (state.role==='Student'?'<form class="form" data-form="student-link" style="margin-top:15px">'+input('Your enrollment ID','enrollmentId','number','min="1" value="'+esc(state.enrollmentId)+'"')+selectField('Your class','classId',state.data.classes.map(c=>option(c.id,c.name,String(c.id)===state.selectedClass)).join(''))+'<button class="primary">Save selection</button></form>':'')+
      '<button class="secondary" data-action="signout" style="margin-top:15px">Sign out</button>');
  }else{
    formDialog('Sign in to MiniSchool','login','<p class="subtitle">Sign in with an existing backend account. Your dashboard and API run together in MiniSchool.</p>'+input('Email','email','email','autocomplete="username"')+input('Password','password','password','autocomplete="current-password"'),'Sign in');
  }
}
function profileDialog(){
  dialog('Workspace account',state.mode==='live'
    ? '<p class="subtitle">'+esc(state.email)+' · '+esc(state.role)+'</p><button class="menu-option" data-action="connection">'+icon('settings',19)+'Connection settings</button>'
    : '<p class="subtitle">Sign in to load your school’s own records.</p><button class="primary" data-action="connection" style="margin-top:14px">Connect to API</button>');
}
function showForm(kind){
  const d=state.data;
  if(kind==='create-class')formDialog('Create class',kind,input('Class name','name','text','maxlength="50"')+'<label>Description<textarea class="input" name="description" maxlength="200" rows="3"></textarea></label>','Create class');
  if(kind==='create-student')formDialog('Add student',kind,input('Admission number','admissionNo','text','maxlength="20"')+input('First name','firstName','text','maxlength="50"')+input('Last name','lastName','text','maxlength="50"')+input('Date of birth','dateOfBirth','date','max="'+today()+'"')+input('Guardian name','guardianName','text','maxlength="100"')+input('Guardian phone','guardianPhone','tel','maxlength="20"'),'Add student');
  if(kind==='enroll')formDialog('Enroll student',kind,selectField('Student','studentId',option('','Select a student')+d.students.map(s=>option(s.id,s.fullName)).join(''))+selectField('Class','classId',option('','Select a class')+d.classes.map(c=>option(c.id,c.name)).join(''))+input('Academic year','academicYear','text','placeholder="2026-2027" maxlength="20"'),'Enroll');
  if(kind==='mark'){
    const es=d.enrollments.filter(e=>String(e.classId)===String(state.selectedClass)&&e.isActive!==false);
    formDialog('Mark attendance',kind,selectField('Enrollment','enrollmentId',option('','Select a student')+es.map(e=>option(e.id,e.studentName)).join(''))+
      input('Date','date','date','value="'+today()+'"')+selectField('Status','status',option(1,'Present')+option(2,'Absent')+option(3,'Late'))+
      '<label>Remarks (optional)<textarea class="input" name="remarks" maxlength="200" rows="2"></textarea></label>','Save attendance');
  }
}
function tokenClaims(token){
  try{
    const b64=token.split('.')[1].replace(/-/g,'+').replace(/_/g,'/');
    const bytes=Uint8Array.from(atob(b64),c=>c.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes));
  }catch{return {}}
}
async function submitForm(form){
  const kind=form.dataset.form, values=Object.fromEntries(new FormData(form));
  const error=form.querySelector('.form-error'),button=form.querySelector('[type="submit"],button.primary');
  if(button)button.disabled=true;
  try{
    if(kind==='login'){
      const result=await post('auth/login',values);
      if(!result.token)throw new Error('The API did not return a token.');
      const claims=tokenClaims(result.token);
      if(!['Admin','Teacher','Student'].includes(claims.role))throw new Error('This account role is not supported.');
      state.token=result.token;state.role=claims.role;state.email=claims.email||values.email;
      state.mode='live';state.page='overview';state.selectedClass='';state.enrollmentId='';state.query='';
    }else if(kind==='student-link'){
      state.enrollmentId=values.enrollmentId;state.selectedClass=values.classId;
    }else if(state.mode==='live'){
      if(kind==='create-class')await post('classes',values);
      if(kind==='create-student')await post('students',values);
      if(kind==='enroll')await post('enrollments',{...values,studentId:Number(values.studentId),classId:Number(values.classId)});
      if(kind==='mark')await post('attendance',{...values,enrollmentId:Number(values.enrollmentId),status:Number(values.status)});
    }else{throw new Error('Sign in to MiniSchool before saving records.')}
    closeDialog();await load();
  }catch(e){if(error)error.textContent=e.message;if(button)button.disabled=false}
}

document.addEventListener('click',async event=>{
  const target=event.target;
  if(target.matches('[data-backdrop]')){closeDialog();return}
  const el=target.closest('button');
  if(!el)return;
  if(el.dataset.page){
    if(state.mode==='disconnected'&&el.dataset.page!=='overview'){connectionDialog();return;}
    if(!currentNav().some(n=>n[0]===el.dataset.page))return;
    state.page=el.dataset.page;state.query='';state.menu=false;closeDialog();
    if(state.page==='overview'&&state.month!==today().slice(0,7)){state.month=today().slice(0,7);await load()}else render();
    window.scrollTo(0,0);return;
  }
  if(el.dataset.class){
    const c=state.data.classes.find(c=>String(c.id)===el.dataset.class);
    if(!c)return;
    const es=state.data.enrollments.filter(e=>e.classId===c.id);
    dialog(c.name,'<p class="subtitle" style="margin-bottom:12px">Class roster · '+es.length+' enrollment(s)</p>'+
      (es.length?es.map(e=>'<div class="class-row"><span class="avatar">'+esc(initials(e.studentName))+'</span><div class="class-info"><strong>'+esc(e.studentName)+'</strong><small>'+esc(e.academicYear)+'</small></div></div>').join(''):'<div class="empty">No enrollments.</div>'));return;
  }
  const action=el.dataset.action;
  if(action==='menu'){state.menu=!state.menu;render()}
  else if(action==='close')closeDialog();
  else if(action==='profile')profileDialog();
  else if(action==='connection')connectionDialog();
  else if(action==='search'){
    dialog('Search pages','<input class="input" id="nav-search" placeholder="Type a page name…" aria-label="Search pages"><div id="nav-results" style="margin-top:10px">'+navResults('')+'</div>');
  }
  else if(action==='updates'){
    dialog('Workspace updates','<p class="subtitle">Workspace information</p><div class="class-row" style="margin-top:15px"><div class="class-tile violet">'+icon('check',18)+'</div><div class="class-info"><strong>'+(state.mode==='disconnected'?'Workspace not connected':'API workspace connected')+'</strong><small>'+(state.mode==='disconnected'?'Sign in to load school records.':'Signed in as '+esc(state.role))+'</small></div></div>');
  }
  else if(action==='signout'){
    Object.assign(state,{mode:'disconnected',role:'Admin',page:'overview',token:'',email:'',selectedClass:'',enrollmentId:'',query:'',month:today().slice(0,7)});
    closeDialog();await load();
  }
  else if(action==='refresh')await load();
  else if(['create-class','create-student','enroll','mark'].includes(action)){if(state.mode!=='live')connectionDialog();else showForm(action)}
});
function navResults(q){
  const n=currentNav().filter(x=>x[1].toLowerCase().includes(q.toLowerCase()));
  return n.length?n.map(([id,label,ic])=>'<button class="menu-option" data-page="'+id+'">'+icon(ic,18)+esc(label)+'</button>').join(''):'<div class="empty">No matching pages.</div>';
}
document.addEventListener('input',event=>{
  if(event.target.id==='nav-search')document.getElementById('nav-results').innerHTML=navResults(event.target.value);
  if(event.target.id==='list-search'){
    const pos=event.target.selectionStart;state.query=event.target.value;render();
    const field=document.getElementById('list-search');field.focus();field.setSelectionRange(pos,pos);
  }
});
document.addEventListener('change',async event=>{
  const select=event.target.dataset.select;
  if(select==='trend-class'||select==='attendance-class'){state.selectedClass=event.target.value;await load()}
  if(select==='month'&&event.target.value){state.month=event.target.value;await load()}
});
document.addEventListener('submit',event=>{
  const form=event.target.closest('form[data-form]');
  if(form){event.preventDefault();submitForm(form)}
});
document.addEventListener('keydown',event=>{
  if((event.metaKey||event.ctrlKey)&&event.key.toLowerCase()==='k'){event.preventDefault();document.querySelector('[data-action="search"]')?.click()}
  if(event.key==='Escape'){if(overlay.innerHTML)closeDialog();else if(state.menu){state.menu=false;render()}}
  if(event.key==='Tab'&&overlay.innerHTML){
    const items=[...overlay.querySelectorAll('button:not([disabled]),input:not([disabled]),select:not([disabled]),textarea:not([disabled]),a[href]')];
    if(!items.length)return;
    if(event.shiftKey&&document.activeElement===items[0]){event.preventDefault();items.at(-1).focus()}
    else if(!event.shiftKey&&document.activeElement===items.at(-1)){event.preventDefault();items[0].focus()}
  }
});
load();




