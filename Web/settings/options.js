const defaultKeys={KeyW:'前进',KeyS:'后退',KeyA:'左移',KeyD:'右移',KeyE:'互动',KeyF:'换层',KeyM:'地图',KeyH:'向导',Tab:'手记',KeyT:'一键切时',F1:'鼠标',F3:'隐藏',ShiftLeft:'快走'};
let bindings={},capture='',prefs={},frames=0,frameStart=0,slow=0,lastStep=0,soundBus,previousQuality;
const reduced=()=>!data.motion||matchMedia('(prefers-reduced-motion: reduce)').matches;
const pretty=k=>k.replace(/^Key/,'').replace('ShiftLeft','Shift');
function download(name,obj){
  const a=document.createElement('a');a.href=URL.createObjectURL(new Blob([JSON.stringify(obj,null,2)],{type:'application/json'}));
  a.download=name;a.click();setTimeout(()=>URL.revokeObjectURL(a.href),2000);
}
function validateSave(raw){
  if(raw?.version!==2||!Array.isArray(raw.ids)||!Number.isInteger(raw.selected)||!raw.ids.includes(raw.ids[raw.selected])||new Set(raw.ids).size!==raw.ids.length||!raw.ids.every(id=>stories.some(q=>q.id===id)))throw Error();
  const d=migrate(raw);
  if(!['free','training'].includes(d.mode))throw Error();
  const safe=fresh();
  for(const k of ['steps','selected','hour','day','mode','plaza','motion','sound','conflict','explore','ids'])if(typeof safe[k]===typeof d[k])safe[k]=d[k];
  for(const k of ['replies','recent','saved','review','history','visited'])if(Array.isArray(d[k])&&d[k].every(x=>typeof x==='string'&&x.length<=1000))safe[k]=d[k].slice(0,200);else throw Error();
  for(const k of ['窗口','材料','流程','表达','复习','时间'])if(Number.isSafeInteger(d.mistakes?.[k])&&d.mistakes[k]>0)safe.mistakes[k]=d.mistakes[k];
  if(!safe.visited.every(id=>sites.some(s=>s.id===id)))throw Error();
  if(!safe.review.every(id=>safe.ids.includes(id)))throw Error();
  if(d.other){
    const other=validateSave({...fresh(),...d.other,ids:d.ids,other:null,version:2});
    safe.other=Object.fromEntries(Object.keys(activeProgress()).map(k=>[k,other[k]]));
  }
  return safe;
}
function restoreProfile(next){
  try{localStorage.setItem(storageKey+'.backup',JSON.stringify(data))}catch{return notify('备份失败','未修改档案')}
  data=next;prepared='';place(currentSite('dorm'),floors.find(f=>f.Id===campusData.home));applyOptions();
}
function settings(){
  popup('设置与存档','只处理当前档案。网页与直接打开的文件不共享存档。');
  btn('导出 JSON',()=>download('青禾进度.json',validateSave(data)));
  if(storageKey){
  const file=element(panel,'input');file.type='file';file.accept='.json';file.hidden=true;
  btn('导入 JSON',()=>file.click());
  file.onchange=async()=>{
    try{
      if(file.files[0].size>1000000)throw Error();
      const next=validateSave(JSON.parse(await file.files[0].text()));
      if(confirm('已校验。备份并覆盖当前档案？'))restoreProfile(next);
    }catch{alert('文件格式或版本错误，当前进度未改动。')}
  };
  btn('恢复上次备份',()=>{try{const b=validateSave(JSON.parse(readLocal(storageKey+'.backup')));if(confirm('恢复上次备份？'))restoreProfile(b)}catch{alert('没有可用备份')}});
  btn('清空当前档案',()=>{if(confirm('将重置本角色两种模式的学习进度。')&&confirm('确定备份并清空？'))restoreProfile(fresh())});
  }else element(panel,'small','游客进度仅限本次体验，可以手动导出。');
  heading('画面与操作');
  for(const [i,n] of ['低','中','高'].entries())btn(n+'画质',()=>{prefs.quality=i;slow=0;applyOptions();settings()},i===prefs.quality?'on':'');
  for(const [k,n] of Object.entries({auto:'自动降级',fps:'FPS',contrast:'高对比',big:'大字号',mute:'静音',reduce:'减少动态'}))
    btn(n+' · '+(prefs[k]?'开':'关'),()=>{prefs[k]=!prefs[k];applyOptions();settings()},prefs[k]?'on':'');
  for(const [key,name,min,max] of [['volume','总音量',0,100],['sensitivity','灵敏度',20,250],['fov','视野',48,95]]){
    const l=element(panel,'label',name,'pick'),slider=element(l,'input');Object.assign(slider,{type:'range',min,max,value:prefs[key]});
    const out=element(l,'output',slider.value);slider.oninput=()=>{out.value=slider.value;prefs[key]=+slider.value;applyOptions()};
  }
  heading('改键 · 点按钮后按新键，Esc 取消');
  for(const [k,name] of Object.entries(defaultKeys))btn(name+' '+pretty(bindings[k]||k),()=>{capture=k;heading('请按新键…')});
  btn('恢复默认键位',()=>{bindings={};applyOptions();settings()});
}
function mapKey(code){
  return Object.keys(defaultKeys).find(k=>(bindings[k]||k)===code)||(defaultKeys[code]?'':code);
}
function remap(e){
  e.preventDefault();
  const code=e.code;
  if(code!=='Escape'){
    if(!/^(Key[A-Z]|ShiftLeft|F[13]|Tab|Space|Arrow(Up|Down|Left|Right))$/.test(code)||Object.keys(defaultKeys).some(k=>k!==capture&&(bindings[k]||k)===code))
      return notify('按键冲突','请选择未被占用的字母或方向键');
    bindings[capture]=code;
  }
  capture='';applyOptions();settings();
}
function applyOptions(){
  document.body.classList.toggle('large',!!prefs.big);
  document.body.classList.toggle('contrast',!!prefs.contrast);
  document.body.classList.toggle('reduced',prefs.reduce||reduced());
  eye.fov=prefs.fov;
  if(previousQuality!==prefs.quality){
    previousQuality=prefs.quality;
    renderer.setPixelRatio(Math.min(devicePixelRatio,[1,1.6,2][prefs.quality]));
    renderer.shadowMap.enabled=prefs.quality!==0;
    const size=prefs.quality===2?4096:2048;
    light.shadow.map?.dispose();light.shadow.map=null;light.shadow.mapSize.set(size,size);
    renderer.shadowMap.needsUpdate=true;
  }
  resize();
  if(soundBus)soundBus.gain.value=prefs.mute?0:prefs.volume/100;
  try{localStorage.setItem('qinghe.settings',JSON.stringify({prefs,bindings}))}catch{}
  for(const el of document.querySelectorAll('nav kbd')){
    el.dataset.origin??=el.textContent;
    if(el.dataset.origin==='WASD')el.textContent=[...'WASD'].map(v=>pretty(bindings['Key'+v]||v)).join('');
    else {const k=Object.keys(defaultKeys).find(k=>pretty(k)===el.dataset.origin);if(k)el.textContent=pretty(bindings[k]||k)}
  }
}
function firstVisit(){
  let prior={};try{prior=JSON.parse(readLocal('qinghe.settings'))||{}}catch{}
  prefs={volume:15,quality:1,sensitivity:100,fov:68,auto:true,...prior.prefs};
  bindings=prior.bindings||{};applyOptions();
  if(!readLocal('qinghe.tour')){
    const tip=$('quickStart');tip.hidden=false;tip.replaceChildren();
    element(tip,'p','欢迎入住 301！按 F 出楼，M 看地图，H 找果冻橙子。Tab 手记可切训练模式。');
    action(tip,'跳过引导',()=>tip.hidden=true);
    try{localStorage.setItem('qinghe.tour','1')}catch{}
    setTimeout(()=>tip.hidden=true,7000);
  }
}
function performanceTick(now){
  if(panel.open||document.hidden){frames=0;frameStart=now;return}
  frames++;
  if(now-frameStart>=1500){
    const fps=Math.round(frames*1000/(now-frameStart));frames=0;frameStart=now;
    $('fps').textContent=prefs.fps?fps+' FPS':'';
    slow=fps<27?slow+1:0;
    if(slow>=3&&prefs.auto&&prefs.quality){prefs.quality--;slow=0;applyOptions();notify('性能','已降低画质，可在设置中关闭自动降级。')}
  }
  if(keys.size&&now-lastStep>400&&['KeyW','KeyA','KeyS','KeyD'].some(k=>keys.has(k))){lastStep=now;tone(95,.085,.17)}
  if(!room&&now-lastBird>8200){lastBird=now;tone(1440,.22,.07)}
}
let lastBird=0;
function tone(freq,length,vol){
  if(!audioContext||!soundBus||prefs.mute)return;
  const osc=audioContext.createOscillator(),g=audioContext.createGain();
  const now=audioContext.currentTime;
  osc.frequency.setValueAtTime(freq,now);osc.frequency.linearRampToValueAtTime(freq*1.22,now+length);
  g.gain.setValueAtTime(vol,now);g.gain.exponentialRampToValueAtTime(.0001,now+length);
  osc.connect(g).connect(soundBus);osc.start();osc.stop(now+length);
}
document.addEventListener('click',e=>{
  if(!e.isTrusted||!window.AudioContext)return;
  if(!soundBus){
    audioContext??=new AudioContext();soundBus=audioContext.createGain();
    soundBus.gain.value=prefs.mute?0:(prefs.volume??15)/100;soundBus.connect(audioContext.destination);
  }
  audioContext.resume().catch(()=>{});
  if(e.target.closest('button'))tone(520,.06,.09);
},true);
$('help').onclick=()=>{popup('按键说明');for(const [k,v] of Object.entries(defaultKeys))element(panel,'span',pretty(bindings[k]||k)+' '+v+'　');btn('设置',settings)};
