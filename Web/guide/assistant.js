const entries=campusData.handbook;
const options=['下一步怎么做','校园手册','搜索任务','聊一聊','找谁办理','收藏复习'];
function advice(i){
  return entries[i].tips[data.steps[i]]?.advice[hours.indexOf(data.hour)]||'已完成。'+stories[i].end;
}
function summon(){
  popup('果冻橙子','','wheel');
  $('toast').hidden=true;
  const ring=document.createElement('div');
  ring.className='orbit';
  ring.innerHTML='<img src="ui/orange.svg" alt="果冻橙子">';
  panel.append(ring);
  options.forEach((title,i)=>{
    const b=document.createElement('button');
    b.innerHTML='<b>'+(i+1)+'</b> '+title;
    b.onclick=()=>choose(i);
    ring.append(b);
  });
  const caption=document.createElement('p');
  caption.textContent='我来啦！按 1–6 或点击，想先问什么？';
  panel.append(caption);
  if(data.motion&&!prefs.reduce&&!matchMedia('(prefers-reduced-motion: reduce)').matches){
    for(let j=0;j<28;j++){
      const spark=document.createElement('i'),a=j*Math.PI/14,r=110+j%4*38;
      spark.textContent=j%2?'✦':'●';
      ring.append(spark);
      spark.animate([{transform:'translate(-50%,-50%) scale(.4)',opacity:0},
        {opacity:1,offset:.25},{transform:'translate('+Math.cos(a)*r+'px,'+Math.sin(a)*r+'px) rotate(120deg)',opacity:0}],
        {duration:710+j%5*66,easing:'ease-out'}).onfinish=()=>spark.remove();
    }
  }
}
function choose(i){
  if(i===4)return directory();if(i===5)return collection();
  popup('果冻橙子　/　'+options[i],'','manual');
  btn('‹ 轮盘',summon);
  if(i===0){
    const n=data.selected,t=entries[n].tips[data.steps[n]];
    heading(stories[n].title+'　·　'+data.hour+':00');
    guide(panel,advice(n));
    reference(stories[n]);
    btn("办事卡",()=>card(n));
    if(t){
      const here=room?.Id===t.room;
      const same=room?.site===t.site;
      const s=currentSite(t.site);
      btn(here?'继续探索':same?'查看目标楼层':'前往'+s.name+'门口',()=>{
        if(here)return closePanel();
        if(same)return floorMenu(s,floors.find(f=>f.Id===t.room));
        travelTo(s);
      },'on');
      const h=nextSlot(goal());if(h&&h!==data.hour)btn(timeAction(h),()=>advance(h),'on');
      btn('切换时间',journal);
    }
    btn('查看手册',()=>choose(1));
    return;
  }
  const chat=i===3;
  guide(panel,chat?'我最爱吃果冻橙！可以问我「饭卡丢了怎么办」或「什么时候去」。':'选中任务会开始追踪，已完成的可以回顾。');
  const input=document.createElement('input');
  input.placeholder=chat?'问果冻橙子…':'搜索事情、老师、楼号…';
  input.maxLength=60;input.setAttribute('aria-label',input.placeholder);
  panel.append(input);
  const bar=document.createElement('div'),list=document.createElement('div');
  panel.append(bar,list);
  let category='全部';
  function show(){
    const q=input.value.trim().toLowerCase();
    showHelp(list,q,chat,category);
  }
  if(!chat){
    const picker=element(bar,'select');picker.setAttribute('aria-label','手册分类');
    for(const c of ['全部',...topicsList])element(picker,'option',c);
    picker.onchange=()=>{category=picker.value;show()};
    for(const c of ['全部',...new Set(entries.map(e=>e.category))])action(bar,c,()=>{picker.selectedIndex=0;category=c;show()});
  }
  input.oninput=show;
  input.onkeydown=e=>{if(e.key==='Enter')remember(input.value.trim())};
  show();
  if(i!==1)input.focus();
}
