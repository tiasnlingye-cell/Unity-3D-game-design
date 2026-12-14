const $=id=>document.getElementById(id);
const {sites,floors,people,stories,hours}=campusData;
const canvas=$('view');
const renderer=new THREE.WebGLRenderer({canvas,antialias:true});
renderer.setPixelRatio(Math.min(1.6,devicePixelRatio));
renderer.shadowMap.enabled=true;
renderer.shadowMap.type=THREE.PCFShadowMap;
renderer.shadowMap.autoUpdate=false;
const eye=new THREE.PerspectiveCamera(68,1,.035,130);
const scene=new THREE.Scene(), models=new THREE.Group();
scene.add(models);
const light=new THREE.DirectionalLight(0xfff2dc,2);
light.castShadow=true;
light.shadow.mapSize.set(2048,2048);
Object.assign(light.shadow.camera,{top:48,bottom:-48,left:-48,right:48,near:.5,far:155});
light.shadow.normalBias=.035;
const ambient=new THREE.HemisphereLight(0xfffcfc,0xffebdc,1.9);
scene.add(light,ambient);
const shapes=[new THREE.BoxGeometry(),new THREE.IcosahedronGeometry(.5,1)];
const material=new THREE.MeshStandardMaterial({flatShading:true});
let solids=[],face,markers=[];
function resize(){
  renderer.setSize(innerWidth,innerHeight);
  eye.aspect=innerWidth/innerHeight;
  eye.updateProjectionMatrix();
}
resize();
window.addEventListener('resize',resize);

function lettering(value,x,y,z,w,h,background){
  const c=document.createElement('canvas');
  c.width=768;c.height=Math.round(c.width*h/w);
  const ctx=c.getContext('2d');
  if(background){ctx.fillStyle=background;ctx.fillRect(0,0,c.width,c.height)}
  ctx.fillStyle='#252a38';
  ctx.textAlign='center';ctx.textBaseline='middle';
  ctx.font='bold '+Math.round(c.height*.72)+'px Microsoft YaHei, sans-serif';
  ctx.fillText(value,384,c.height*.52,715);
  const map=new THREE.CanvasTexture(c);
  map.colorSpace=THREE.SRGBColorSpace;
  const plane=new THREE.Mesh(new THREE.PlaneGeometry(w,h),new THREE.MeshBasicMaterial({map,transparent:true}));
  plane.position.set(x,y,-z);
  (actor||models).add(plane);
  return plane;
}
function removePart(m){
  if(m.isInstancedMesh) m.dispose();
  else {m.geometry.dispose();m.material.map.dispose();m.material.dispose()}
  m.parent.remove(m);
}
function expression(value){
  if(!actor)return; if(face)removePart(face);
  face=lettering(value,0,1.558,-.214,.43,.207);
}
const sceneCache=new Map();
let actor,viewYaw,viewPitch;
function batches(parent,parts){
  for(const round of [false,true]){
    const list=parts.filter(p=>p.round===round);
    if(!list.length)continue;
    const batch=new THREE.InstancedMesh(shapes[Number(round)],material,list.length);
    batch.castShadow=batch.receiveShadow=true;
    list.forEach((p,i)=>{
      batch.setMatrixAt(i,new THREE.Matrix4().makeScale(p.w,p.h,p.d).setPosition(p.x,p.y,-p.z));
      batch.setColorAt(i,new THREE.Color('#'+p.color));
    });
    parent.add(batch);
  }
}
function buildWorld(room,npc,hour){
  if(actor)[...actor.children].forEach(removePart);
  models.clear();face=actor=null;
  const key=room?.Id||'campus'+hour;
  if(!sceneCache.has(key)){
    const parts=room?campusData.rooms[key]:[...campusData.campus,...campusData.life[hour]];
    const group=new THREE.Group();
    batches(group,parts);
    sceneCache.set(key,{group,solids:parts.filter(p=>p.solid)});
  }
  const cached=sceneCache.get(key);
  models.add(cached.group);solids=cached.solids;
  if(npc){
    actor=new THREE.Group();models.add(actor);
    batches(actor,campusData.actors[npc.id]);
    solids=solids.concat(campusData.actors[npc.id].filter(p=>p.solid));
    expression('・_・');
    lettering(npc.name,.08,1.12,-.183,.303,.115,'#fffefa');
  }
  if(room&&!cached.sign){
    cached.sign=new THREE.Group();
    cached.sign.add(lettering(room.room,0,3.4,6.65,4,.56,'#dfecdb'));
    cached.group.add(cached.sign);
  }
  viewYaw=viewPitch=0;
  if(!prefs.reduce&&!reduced())canvas.animate([{opacity:.75},{opacity:1}],150);
  const dark=hour===19&&!room;
  scene.background=new THREE.Color(dark?0x334766:0x94d4fb);
  scene.fog=new THREE.Fog(scene.background,24,93);
  light.position.set(-26,hour===12?80:41,38);
  light.intensity=room?0:dark?.4:2.15;
  ambient.intensity=room?2.55:dark?.95:1.68;
  renderer.shadowMap.needsUpdate=true;
  $('labels').replaceChildren();
  markers=room?[]:sites.map(s=>{
    const tag=document.createElement('div');
    tag.textContent=s.name;
    $('labels').append(tag);
    return {s,tag,pos:new THREE.Vector3(s.x,3.3,2-s.z)};
  });
}
function blocked(x,z){
  return solids.some(p=>Math.abs(p.x-x)<p.w/2+.32 && Math.abs(p.z-z)<p.d/2+.32);
}
function draw(player,talking,lean,goal,frameSeconds=.016){
  const animate=!prefs.reduce&&!reduced();
  if(actor&&(!panel.open||talking)){
    const t=performance.now()/1000;
    actor.rotation.y=talking||!animate?0:Math.max(-.65,Math.min(.65,Math.atan2(player.x,-player.z)));
    actor.position.y=animate?.009*Math.sin(t*2.5):0;
    if(face)face.scale.y=animate&&t%4<.1?.12:1;
  }
  if(talking){
    eye.position.set(0,1.52,1.64);
    eye.rotation.set(-.14,0,lean,'YXZ');
  }else{
    eye.position.set(player.x,1.55,-player.z);
    const alpha=animate?1-Math.exp(-40*Math.max(.001,frameSeconds)):1;
    viewPitch+=(player.pitch-viewPitch)*alpha;
    viewYaw+=(player.yaw-viewYaw)*alpha;
    eye.rotation.set(viewPitch,-viewYaw,0,'YXZ');
  }
  renderer.render(scene,eye);
  for(const {s,tag,pos} of markers){
    const v=pos.clone().project(eye);
    tag.hidden=v.z>1||v.z<0||Math.abs(v.x)>1||Math.abs(v.y)>1;
    if(tag.hidden)continue;
    tag.className='tag'+(s.id===goal?' goal':'');
    tag.style.left=(1+v.x)*50+'%';
    tag.style.top=(1-v.y)*50+'%';
  }
}
