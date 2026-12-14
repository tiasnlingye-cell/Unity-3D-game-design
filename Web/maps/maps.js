// 仅在开地图时按一米网格绕过房屋、花坛和灯柱。
function walkingRoute(start,dest){
  const walls=campusData.campus.filter(p=>p.solid);
  const clear=(x,z)=>!walls.some(p=>Math.abs(p.x-x)<p.w/2+.42&&Math.abs(p.z-z)<p.d/2+.42);
  const queue=[{x:Math.round(start.x),z:Math.round(start.z)}],seen=new Set();
  for(let i=0;i<queue.length;i++){
    const v=queue[i];
    if(v.x===dest.x&&v.z===dest.z-3){
      const path=[];for(let p=v;p;p=p.prev)path.push(p);return path.reverse();
    }
    for(const [dx,dz] of [[0,1],[1,0],[-1,0],[0,-1]]){
      const x=v.x+dx,z=v.z+dz,k=x+','+z;
      if(Math.abs(x)>=35||z<=-30||z>=42||seen.has(k))continue;
      seen.add(k);
      if(clear(x,z)&&clear(x-dx*.5,z-dz*.5))queue.push({x,z,prev:v});
    }
  }
  return [];
}
function atlas(){
  popup('校园地图','选择建筑传送到门口，按 E 查看楼层。','atlas');
  const map=document.createElement('div');
  map.className='campus-map';
  map.innerHTML='<span class="north">北 ↑</span><i class="road"></i><i class="road upper"></i><i class="road lower"></i><span class="field">操场</span>';
  panel.append(map);
  for(const z of [26,-4]){
    const road=element(map,'i','','road upper');road.style.top=(50-(z-5)*1.25-5)+'%';
  }
  function mark(node,x,z){
    node.style.left=(50+x/74*100)+'%';
    node.style.top=(50-(z-5)/80*100)+'%';
    map.append(node);
  }
  for(const s of sites){
    const b=document.createElement('button');
    b.textContent=s.name;
    const state=document.createElement('small');
    state.textContent=(s.id===goal()?.site?'任务 · ':'')+(open(s)?'开放':'已闭馆');
    b.append(state);
    if(lockedSite(s))state.textContent='步行解锁';
    b.onclick=()=>travelTo(s);
    if(s.id===goal()?.site)b.className='dest';
    mark(b,s.x,s.z+3);
  }
  if(goal()){
    const dest=currentSite(goal().site);
    const route=walkingRoute(room?{x:site.x,z:site.z-3}:player,dest);
    const ns='http://www.w3.org/2000/svg';
    const svg=document.createElementNS(ns,'svg'),line=document.createElementNS(ns,'polyline');
    svg.setAttribute('viewBox','0 0 74 80');svg.setAttribute('preserveAspectRatio','none');
    svg.style.cssText='position:absolute;inset:0;width:100%;height:100%;pointer-events:none';
    line.setAttribute('points',route.map(p=>(37+p.x)+','+(45-p.z)).join(' '));
    line.setAttribute('style','stroke:#14576c;stroke-width:.7;stroke-dasharray:1 .7;fill:none');
    svg.append(line);map.append(svg);
    panel.querySelector('p').textContent='目标 '+dest.name+' · '+(route.length?'沿虚线步行约 '+Math.ceil((route.length-1)/4)+' 秒（室外）':'先走到开阔处重新规划')+' · 到门口按 E';
  }
  const dot=document.createElement('b');
  dot.title='当前位置';dot.className='here';
  mark(dot,room?site.x:player.x,room?site.z-3:player.z);
  guide(panel,'蓝点是你的位置。闭馆也能到门口，按 Tab 可以换时段。');
}
function floorMenu(s,selected){
  const list=floors.filter(f=>f.site===s.id);
  const f=selected||room||list[0],p=person(f.person),ok=open(s)&&open(f);
  popup(s.name+'　/　'+f.level+'F','开放时间　'+times({hours:s.hours.filter(h=>f.hours.includes(h))}),'plan');
  const layout=document.createElement('div');
  layout.className='layout';
  const map=document.createElement('div');
  map.className='room-map';
  layout.append(map);
  panel.append(layout);
  // 从碰撞体俯视投影，位置与室内模型共用数据。
  for(const part of campusData.rooms[f.Id]){
    if(!part.solid||part.w>=14||part.d>=14)continue;
    const box=document.createElement('i');
    Object.assign(box.style,{left:(7+part.x-part.w/2)/14*100+'%',top:(7-part.z-part.d/2)/14*100+'%',
      width:part.w/14*100+'%',height:part.d/14*100+'%',background:'#'+part.color});
    map.append(box);
  }
  function zone(text,x,y){
    const tag=document.createElement('span');tag.textContent=text;
    tag.style.left=x+'%';tag.style.top=y+'%';map.append(tag);
  }
  if(f.Id===campusData.home){
    for(const x of [16,84])for(const y of [32,68])zone('床铺',x,y);
    zone('窗边书桌',50,11);
  }else{
    const label=({life:'快递柜',hub:'等候座',health:'等候座',library:'书架',office:'等候座',dorm:'公共区',west:'机位'})[s.id]||'窗边座位';zone(label,21,35);zone(label,79,35);
  }
  zone(p?p.name:'活动区',50,51);zone('↑ 入口',50,91);
  const info=document.createElement('section');layout.append(info);
  info.innerHTML='<small>'+(f===room?'当前楼层':f===goal()?'任务楼层':'楼层导览')+'</small><h2>'+f.room+'</h2><p>'+
    (p?p.name+' · '+(open(p)&&ok?'在岗':'不在岗')+'<br>'+times(p):f.Id===campusData.home?'四人寝 · 可设为出生点':'自由活动')+'</p>';
  function add(parent,label,act,style=''){
    const b=document.createElement('button');b.textContent=label;b.className=style;b.onclick=act;parent.append(b);return b;
  }
  add(info,ok?'进入 '+f.room.split(' ')[0]:'暂未开放',()=>place(s,f),'on').disabled=!ok;
  const h=nextSlot(f);
  if(h&&h!==data.hour)add(info,timeAction(h),()=>{advance(h);floorMenu(s,f)});
  if(room)add(info,'离开大楼',()=>place(s));
  const tray=document.createElement('div');tray.className='floor-select';info.append(tray);
  list.forEach(t=>add(tray,t.level+'F',()=>floorMenu(s,t),t===f?'on':''));
}
