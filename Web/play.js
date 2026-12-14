const panel=document.querySelector('dialog');
const keys=new Set(),player={x:0,z:-3,pitch:0,yaw:0};
let room=null,npc=null,site=null,hidden=false,shakeUntil=0;
let data;
const person=id=>people.find(p=>p.id===id);
const target=i=>stories[i].steps[data.steps[i]];
const goal=()=>floors.find(f=>f.person && f.person===target(data.selected)?.person);
const times=item=>item.hours.map(h=>h+':00').join('、')+(item.hours.includes(9)&&!item.hours.includes(12)&&item.hours.includes(15)?'（午休关闭）':'');
const open=item=>item.hours.includes(data.hour);
const currentSite=id=>sites.find(s=>s.id===id);
function nextSlot(f){
  if(!f)return null;
  const p=person(f.person),s=currentSite(f.site);
  const slots=hours.filter(h=>s.hours.includes(h)&&f.hours.includes(h)&&(!p||p.hours.includes(h)));
  return slots.find(h=>h>=data.hour)??slots[0];
}
function timeAction(h){return '切到 '+(h<data.hour?'次日 ':'')+h+':00'}
function locationHUD(){
  const door=sites.find(s=>Math.hypot(s.x-player.x,s.z-player.z)<3.6);
  const value=room?site.name+' / '+room.room:door?door.name+' · 门口':'校园广场';
  if($('where').textContent!==value)$('where').textContent=value;
}
function hint(){
  const f=goal();
  if(!f)return stories[data.selected].end;
  const p=person(f.person);
  return currentSite(f.site).name+' · '+f.room+'\n'+p.name+'　'+(nextSlot(f)===data.hour?'现在在岗':timeAction(nextSlot(f))+' 可办');
}
function update(){
  if(panel.open)$('quickStart').hidden=true;
  if(hidden)$('toast').hidden=true;
  $('hud').hidden=$('labels').hidden=hidden||panel.open;
  $('floorKey').hidden=!room;
  $('time').textContent=calendar()+'　'+data.hour+':00';
  locationHUD();
  $('mission').innerHTML='<b>'+stories[data.selected].title+'</b>'+hint().replace('\n','<br>');
  const next=nextSlot(goal());
  $('jump').hidden=!next||next===data.hour;
  if(next){$('jump').textContent=timeAction(next);$('jump').onclick=()=>advance(next)}
  saveProgress();
}
function closePanel(){
  if(panel.className==='talk'&&npc)expression('・_・');
  panel.close();
  if(!freeCursor)lockMouse();
  panel.className='';
  update();
}
function place(s=null,f=null){
  $('tip').textContent='';
  site=s;room=f;
  if(s&&!data.visited.includes(s.id))data.visited.push(s.id);
  npc=person(room?.person);
  if(npc&&!open(npc))npc=null;
  Object.assign(player,{x:f?0:s?.x??0,z:f?-4:s?s.z-3:-8,pitch:0,yaw:0});
  closePanel();
  buildWorld(room,npc,data.hour);
  if(room?.person&&!npc){
    const h=nextSlot(room);
    popup(person(room.person).name+'不在','当前 '+data.hour+':00 · '+whereabouts(person(room.person)));
    if(h)btn(timeAction(h),()=>advance(h),'on');
  }
}
function btn(title,act,style=''){
  const b=document.createElement('button');
  b.className=style;b.textContent=title;b.onclick=act;
  panel.append(b);
}
function popup(title,copy='',style=''){
  keys.clear();
  unlockMouse();
  panel.className=style;panel.setAttribute('aria-label',title);panel.scrollTop=0;
  panel.innerHTML='<h2>'+title+'</h2>'+(copy?'<p>'+copy+'</p>':'');
  btn('返回 Esc',closePanel,'back');
  panel.prepend(panel.lastChild);
  if(!panel.open)panel.showModal();
  update();
}
function heading(value){
  const h=document.createElement('h4');h.textContent=value;panel.append(h);
}
function journal(){
  popup('新生手记　/　'+calendar(),'','journal');
  journalList();
  const q=stories[data.selected];
  panel.insertAdjacentHTML('beforeend','<p>'+q.message+'</p><small>'+hint().replace('\n','<br>')+'</small>');
  reference(q);
  btn('办事卡',()=>card(data.selected));btn('学习总结',summary);btn('设置与存档',settings);
  guide(panel,bulletin());
  heading('时段 · 闭馆时自动回到门外');
  hours.forEach(h=>btn((h<data.hour?'次日 ':'')+h+':00',()=>advance(h),h===data.hour?'on':''));
  if(room?.Id===campusData.home)btn('睡到明早',()=>advance(9,true));
  btn('校铃 · '+(data.sound?'开':'关'),()=>{data.sound=!data.sound;if(data.sound)bell();journal()});
  if(data.mode==='free')btn('首次步行 · '+(data.explore?'开':'关'),()=>{data.explore=!data.explore;journal()});
  heading('偏好设置');
  btn('镜头晃动 · '+(data.motion?'开':'关'),()=>{data.motion=!data.motion;applyOptions();journal()});
  btn('出生点 · '+(data.plaza?'校园广场':'寝室 301'),()=>{data.plaza=!data.plaza;journal()});
  btn('校园地图',atlas);
}
function talk(){
  const i=target(data.selected)?.person===npc.id?data.selected:stories.findIndex((_,j)=>target(j)?.person===npc.id);
  const line=i<0?null:target(i);
  if(i>=0&&trainingGate(i))return;
  const show=(text,face)=>{
    data.history=[...data.history,npc.name+'：'+text].slice(-32);
    expression(face);
    popup(npc.name+' · '+npc.role,text,'talk');
    btn('上一轮',()=>reviewSpeech());if(line)btn('给点提示',()=>clue(i));
  };
  show(line?.opening||npc.smallTalk,'・_・');
  if(!line)return;
  const finish=reply=>{
    if(target(i)!==line)return;
    data.steps[i]++;data.selected=i;
    if(!target(i)){completeCase(i,reply);return}
    show(reply,'＾▽＾');
  };
  const ask=()=>{
    const q=stories[i];
    if(!q.practice||data.steps[i]!==q.steps.length-1)return finish(line.reply);
    const practice=message=>{
      show(message,'・_・');
      for(const index of [i%2,1-i%2])
        btn(q.practice[index],()=>index===0?finish(q.end):(mistake(i,'流程'),practice(q.practice[2])),'line');
    };
    practice(line.reply);
  };
  btn(line.awkward,()=>{
    mistake(i,'表达');show(line.pause,line.expression);
    if(!reduced()&&!prefs.reduce)shakeUntil=performance.now()+320;
    btn(line.ask,ask,'line');
    btn('我先确认一下：'+npc.name+'，我应该怎么准备？',ask,'line');
  },'line');
  btn(line.ask,ask,'line');
  if(stories.some((_,j)=>j!==i&&target(j)?.person===npc.id))btn('我还想问别的事',()=>topics(npc));
}
function interaction(){
  if(!room){
    const s=sites.find(s=>Math.hypot(s.x-player.x,s.z-player.z)<3.6);
    if(s)return ['进入'+s.name,()=>{if(!data.visited.includes(s.id))data.visited.push(s.id);floorMenu(s)}];
  }else{
    if(Math.hypot(player.x,player.z+6.8)<2.3)return ['回到校园',()=>place(site)];
    if(room.person&&Math.hypot(player.x,player.z)<3.2){
      const p=person(room.person);
      return npc?['和'+npc.name+'交谈',talk]:['查看值班表',()=>popup(p.name+'不在',whereabouts(p)+'　值班时间 '+times(p))];
    }
  }
}
function move(dt){
  const y=player.yaw;
  const f=keys.has('KeyW')-keys.has('KeyS'), r=keys.has('KeyD')-keys.has('KeyA');
  const step=dt*(keys.has('ShiftLeft')?7:4)/Math.max(1,Math.hypot(f,r));
  const x=player.x+step*(Math.sin(y)*f+Math.cos(y)*r);
  const z=player.z+step*(Math.cos(y)*f-Math.sin(y)*r);
  if(!blocked(x,player.z))player.x=x;
  if(!blocked(player.x,z))player.z=z;
}
