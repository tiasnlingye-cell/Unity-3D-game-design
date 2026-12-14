let freeCursor=false, last=performance.now(), escapeAt=-1000;
function lockMouse(){
  if(panel.open||document.pointerLockElement===canvas)return;
  freeCursor=false;
  const failed=()=>{freeCursor=true;$('tip').textContent='点击画面重新接管鼠标'};
  try{canvas.requestPointerLock().catch(failed)}catch{failed()}
}
function unlockMouse(){
  if(document.pointerLockElement)document.exitPointerLock();
}
document.onpointerlockchange=()=>{
  if(document.pointerLockElement===canvas){
    if(panel.open||freeCursor)unlockMouse();
  }else if(!panel.open&&!freeCursor){
    escapeAt=performance.now();
    pauseMenu();
  }
};
canvas.onclick=lockMouse;
document.onmousemove=e=>{
  if(document.pointerLockElement!==canvas||panel.open||freeCursor)return;
  player.yaw+=e.movementX*.003*(prefs.sensitivity||100)/100;
  player.pitch=Math.max(-1.3,Math.min(1.3,player.pitch-e.movementY*.003*(prefs.sensitivity||100)/100));
};
$('book').onclick=$('mission').onclick=journal;
$('atlas').onclick=atlas;
panel.oncancel=e=>e.preventDefault();
window.onkeydown=e=>{
  if(capture)return remap(e);
  const code=mapKey(e.code);
  if(e.isComposing&&e.target.tagName==='INPUT')return;
  if(e.isComposing)notify('输入法','请切换到英文输入');
  if(panel.open&&e.code==='Tab'&&(e.shiftKey||!panel.classList.contains('journal')))return;
  if(panel.open&&['INPUT','SELECT','TEXTAREA'].includes(e.target.tagName)&&code!=='Escape')return;
  if(!panel.open&&code==='Tab')e.preventDefault();
  if(['F1','F3','Escape'].includes(code))e.preventDefault();
  if(e.repeat)return;
  if(panel.classList.contains('login')){if(code==='Escape'&&panel.classList.contains('archive'))modeMenu();return;}
  if(code==='Escape'){
    if(performance.now()-escapeAt<150)return;
    return panel.open?closePanel():pauseMenu();
  }
  if(e.target.tagName==='INPUT')return;
  if(code==='KeyH'){
    if(!panel.open)return summon();
    if(['wheel','manual'].includes(panel.className))return closePanel();
  }
  if(panel.className==='wheel'&&/^(Digit|Numpad)[1-6]$/.test(code))return choose(Number(code.slice(-1))-1);
  if(code==='Tab'&&panel.open&&document.activeElement!==panel.querySelector('.back'))return;
  if(code==='Tab')e.preventDefault();
  if(code==='F3'){hidden=!hidden;update();return}
  if(code==='Tab')return panel.open?closePanel():journal();
  if(code==='KeyT'&&!panel.open&&!$('jump').hidden)return $('jump').click();
  if(code==='KeyM')return panel.className==='atlas'?closePanel():atlas();
  if(panel.open)return;
  if(code==='F1'){
    if(document.pointerLockElement){freeCursor=true;unlockMouse()}
    else lockMouse();
    return;
  }
  keys.add(code);
  if(code==='KeyF'&&room)floorMenu(site);
  if(code==='KeyE')interaction()?.[1]();
};
window.onkeyup=e=>keys.delete(mapKey(e.code));
window.onblur=()=>{keys.clear();if(!panel.open)pauseMenu()};
function loop(now){
  const dt=Math.min(.05,(now-last)/1000);
  last=now;
  performanceTick(now);
  if(!panel.open){
    const turn=dt*1.7;
    player.yaw+=turn*(keys.has('ArrowRight')-keys.has('ArrowLeft'));
    player.pitch=Math.max(-1.3,Math.min(1.3,player.pitch+turn*(keys.has('ArrowUp')-keys.has('ArrowDown'))));
    move(dt);
  }
  locationHUD();
  const action=interaction();
  $('tip').textContent=action?'E　'+action[0]:freeCursor?'点击画面接管鼠标':'';
  const remaining=Math.max(0,(shakeUntil-now)/1000);
  if(panel.className!=='side'||dirtyFrame){
    draw(player,panel.className==='talk',Math.sin(42*remaining)*remaining*.05,goal()?.site,dt);
    dirtyFrame=false;
  }
  requestAnimationFrame(loop);
}
let dirtyFrame=true;
window.addEventListener('resize',()=>dirtyFrame=true);
data=fresh();
login();
requestAnimationFrame(loop);
