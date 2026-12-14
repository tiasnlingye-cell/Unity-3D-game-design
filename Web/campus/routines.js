function calendar(){
  return '第'+(1+Math.floor(data.day/7))+'周 周'+'一二三四五六日'[data.day%7];
}
function advance(hour,sleep=false){
  if(sleep||hour<data.hour)data.day++;
  data.hour=hour;
  const outdoor=!room,previous={...player};
  place(site,room&&open(site)&&open(room)?room:null);
  if(outdoor)Object.assign(player,previous);
  if(data.sound)bell();
  notify('校园广播',bulletin());
}
function whereabouts(p){
  return data.hour===12?'午休 · 食堂':data.hour===19?'今日已下班':
    p.id==='li'?'正在授课':p.id==='wang'?'正在走访宿舍':'暂未到岗';
}
function bulletin(){
  return ({9:'上午好，李老师今天上午在一号楼 201 答疑。',12:'午休时间。行政楼 15 点重新开放。',15:'王老师正在行政楼 301 接待同学，机房也开放了。',19:'晚间有疑问可以去二号楼找林学姐。'})[data.hour];
}
function lockedSite(s){return (data.mode==="training"||data.explore)&&!data.visited.includes(s.id)}
function travelTo(s){
  if(!lockedSite(s))return place(s);
  popup('首次步行 · '+s.name,'到门口按 E 即可解锁。以钟楼为北，'+
    (s.x<0?'向左侧':s.x>0?'向右侧':'向正北')+'走，'+(s.z<0?'经过南路。':'经过北路。'));
  btn('回到广场出发',()=>place(),'on');
}
function reference(q){
  if(!q.url)return;
  const link=document.createElement('a');
  link.href=q.url;link.target='_blank';link.rel='noopener noreferrer';
  link.textContent='流程参考 · '+q.source+'（游戏改编，以本校通知为准）';
  link.style.display='block';panel.append(link);
}
function topics(p){
  popup('想问'+p.name+'哪件事？');
  stories.forEach((q,i)=>{
    if(target(i)?.person===p.id)btn(q.title,()=>{data.selected=i;talk()},'line');
  });
}
let audioContext;
function bell(){
  if(prefs.mute||!window.AudioContext)return;
  audioContext??=new AudioContext();
  audioContext.resume();
  [659,523].forEach((frequency,i)=>{
    const osc=audioContext.createOscillator(),gain=audioContext.createGain();
    const t=audioContext.currentTime+i*.6;
    osc.frequency.value=frequency;
    gain.gain.setValueAtTime(0,t);
    gain.gain.linearRampToValueAtTime(.075,t+.02);
    gain.gain.exponentialRampToValueAtTime(.0001,t+1.3);
    osc.connect(gain).connect(soundBus||audioContext.destination);
    osc.start(t);osc.stop(t+1.35);
  });
}
