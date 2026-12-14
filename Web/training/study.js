const chapter=n=>campusData.tests.find(t=>t.id===stories[n].id).section;
const chapters=['入学','学习','生活','发展'];
let prepared='',hintLevel=0;
function track(n){data.selected=n;hintLevel=0;choose(0)}
function activeProgress(record=data){
  const {steps,selected,visited,mistakes,review,day,hour,history,completed,conflict}=record;
  return {steps,selected,visited,mistakes,review,day,hour,history,completed,conflict};
}
function swapMode(){
  const current=activeProgress(),toTraining=data.mode!=='training';

  const next=data.other||{steps:stories.map(()=>0),selected:toTraining?stories.findIndex(s=>s.id==='drill'):0,
    visited:['dorm'],mistakes:{},review:[],history:[],day:0,hour:9,completed:[],conflict:false};
  Object.assign(data,next,{other:current,mode:toTraining?'training':'free'});
  prepared='';
  place(currentSite('dorm'),floors.find(f=>f.Id===campusData.home));
  journal();
}
function journalList(){
  const done=stories.filter((_,i)=>!target(i)).length;
  element(panel,'b',(data.mode==='training'?'办事训练':'自由探索')+' · 已完成 '+done+'/'+stories.length);
  const progress=element(panel,'progress');progress.max=stories.length;progress.value=done;
  progress.setAttribute('aria-label','任务完成度');
  btn(data.mode==='free'?'切到办事训练':'回到自由探索',swapMode);
  btn('收藏与复习',collection);
  btn('找谁办理',directory);
  const row=element(panel,'div'),input=element(row,'input');
  input.placeholder='搜索任务 / 老师 / 材料';input.setAttribute('aria-label','搜索任务');
  const filter=element(row,'select');filter.setAttribute('aria-label','按主题或章节筛选');
  for(const text of ['全部',...new Set(stories.map(q=>q.category)),...chapters.map(c=>'篇章 · '+c)])element(filter,'option',text);
  const list=element(panel,'div','','scroll-list');
  function render(){
    list.replaceChildren();
    const q=input.value.toLowerCase().trim();
    const matches=q?searchArticles(q):[];
    const end=element(document.createDocumentFragment(),'details');
    element(end,'summary','查看已完成');
    const indices=stories.map((_,i)=>i).sort((a,b)=>chapters.indexOf(chapter(a))-chapters.indexOf(chapter(b)));
    for(const i of indices){
      const item=stories[i];
      if(!['全部',item.category,'篇章 · '+chapter(i)].includes(filter.value))continue;
      if(q&&!entries[i].keywords.toLowerCase().includes(q)&&!matches.some(a=>a.caseId===item.id))continue;
      const label=(target(i)?(data.steps[i]?'进行中 · ':chapter(i)+' · '):'✓ ')+item.title;
      action(target(i)?list:end,label,()=>{data.selected=i;journal()},i===data.selected?'on':'');
    }
    if(end.children.length>1)list.append(end);
    if(!list.children.length)list.textContent='未找到任务，按 H 查看更多问答。';
  }
  filter.onchange=input.oninput=render;render();
  const next=stories.findIndex((_,n)=>target(n)&&chapter(n)==='入学');
  if(data.mode==='training'){
    element(panel,'small','入学 → 学习 → 生活 → 发展 · 首次需步行，办事前选窗口和材料。');
    if(next>=0)btn('推荐 · '+stories[next].title,()=>track(next));
    if(!data.conflict)btn('时间冲突 · 同一天两件事',conflict);
  }
}
function conflict(){
  popup('两个窗口都要去','下午 3 点必须找王老师交材料，行政楼卡中心上午 9 点和下午 3 点都有人。两个窗口各需一个时段。');
  btn('上午办卡，下午交材料',()=>{data.conflict=true;advance(15);notify('时间规划','两个窗口都赶上了。')});
  btn('下午同时去两个窗口',()=>{mistake(data.selected,'时间');guide(panel,'王老师只在下午，先把可提前的事安排在上午。')});
}
function mistake(i,type){
  const id=stories[i].id;
  data.mistakes[type]=(data.mistakes[type]||0)+1;
  if(!data.review.includes(id))data.review.push(id);
  saveProgress();
}
function trainingGate(i){
  const q=stories[i],key=q.id+':'+data.steps[i];
  hintLevel=0;
  if(data.mode!=='training'||prepared===key)return false;
  data.selected=i;
  const correct=person(target(i).person).role;
  popup('选窗口 · '+q.title,q.message);
  const options=[correct,...people.filter(p=>p.role!==correct).slice(0,2).map(p=>p.role)].sort();
  const info=element(panel,'p');
  options.forEach(role=>btn(role,()=>{
    if(role!==correct){mistake(i,'窗口');info.textContent='这里主要负责'+role+'相关事项。再看目标和材料，或按返回查手册。';return}
    popup('出发前 · 选择材料','只选这件事需要的材料。');
    const selected=new Set();
    [...q.materials,'社团招新海报','无关课程笔记'].sort().forEach(m=>{
      const label=element(panel,'label',m,'pick'),check=element(label,'input');check.type='checkbox';
      check.onchange=()=>check.checked?selected.add(m):selected.delete(m);
    });
    const note=element(panel,'p');
    btn('提交核对',()=>{
      const missing=q.materials.filter(m=>!selected.has(m));
      if(missing.length||selected.size!==q.materials.length){
        mistake(i,'材料');note.textContent=missing.length?'还缺 '+missing.join('、')+'，备齐后再试。':'只带必要材料，避免提供无关资料。';return;
      }
      prepared=key;talk();
    },'on');
  }));
  return true;
}
function reviewSpeech(){
  const log=element(panel,'p',data.history.slice(-5,-1).join('\n')||'这是第一轮。');
  log.scrollIntoView({block:'nearest'});
}
function clue(i){
  const q=stories[i];
  const text=hintLevel++===0?'先找出事情的时间、对象和遇到的困难。':'核对 '+q.materials.join('、')+'。'+q.deadline+'。';
  guide(panel,text);panel.lastChild.scrollIntoView({block:'nearest'});
}
function completeCase(i,reply){
  prepared='';
  const section=chapter(i);
  const chapterDone=stories.every((_,j)=>chapter(j)!==section||!target(j));
  if(stories.every((_,j)=>!target(j))){summary();btn('本章复习 · 3 题',()=>quiz(campusData.tests.filter(t=>t.section===section)));btn('最后一张办事卡',()=>card(i));return}
  card(i,reply);
  if(chapterDone){
    const test=()=>quiz(campusData.tests.filter(t=>t.section===section));
    if(data.mode==='training')quizAfter(test,i);
    else btn('本章复习 · 3 题',test);
  }
}
function quizAfter(test,i){
  const b=action(panel,'完成本章 · 进入复盘',test,'on');panel.prepend(b);
}
function card(i,reply=''){
  const q=stories[i];
  popup('办事卡 · '+q.title);
  if(reply)element(panel,'b',reply);
  const save=data.saved.includes(q.id);
  btn(save?'取消收藏':'收藏',()=>{data.saved=save?data.saved.filter(id=>id!==q.id):[...data.saved,q.id];card(i)});
  btn('打印',()=>printCards([i]));
  if(user&&user.friends.length)btn('分享给好友',()=>{
    popup('选择接收人','只发送此卡的通用流程，不包含成绩或个人记录。');
    user.friends.forEach(n=>btn('发送给 '+n,async()=>{
      const msg=('【青禾办事卡】'+q.title+' · '+q.materials.join('、')+' · '+q.end+' · H 搜索「'+q.title+'」').slice(0,200);
      await sync('send',{peer:n,body:msg});
      if(user?.messages.some(m=>m.recipient===n&&m.body===msg))notify('分享完成',n);
    }));
  });
  element(panel,'p',cardText(i));reference(q);
  btn('追踪任务',()=>track(i));btn('学习总结',summary);
}
function collection(){
  popup('收藏与复习');
  btn('学习总结',summary);
  btn('三道反向题',()=>quiz(campusData.tests.filter(t=>t.question.includes('找错'))));
  heading('待复习 · '+data.review.length);
  for(const id of data.review)btn(stories.find(s=>s.id===id).title,()=>quiz(campusData.tests.filter(t=>t.id===id)));
  heading('收藏 · '+data.saved.length);
  for(const id of data.saved){
    const n=stories.findIndex(q=>q.id===id);
    if(n>=0)btn(stories[n].title,()=>card(n));
    else {const a=library.find(a=>a.id===id);if(a)btn(a.q,()=>issue(a))}
  }
  if(data.saved.some(id=>stories.some(q=>q.id===id)))btn('打印收藏卡',()=>printCards(stories.flatMap((q,n)=>data.saved.includes(q.id)?[n]:[])));
  for(const section of chapters)btn(section+'篇',()=>quiz(campusData.tests.filter(t=>t.section===section)));
}
function quiz(pool){
  const queue=[...pool].sort(()=>Math.random()-.5).slice(0,3);
  function next(){
    const q=queue.shift();
    if(!q)return collection();
    popup('小测 · '+q.section,q.question);
    const line=element(panel,'p');
    for(const label of [q.right,q.wrong].sort())btn(label,()=>{
      if(label!==q.right){mistake(stories.findIndex(s=>s.id===q.id),'复习');line.textContent='再想想。'+q.why;return}
      data.review=data.review.filter(id=>id!==q.id);
      popup('答对了',q.why);btn(queue.length?'下一题':'完成复盘',next,'on');
    },'line');
  }next();
}
function summary(){
  const done=stories.filter((s,i)=>!target(i));
  popup(done.length===stories.length?'全部完成 · 青禾大学新生手册':'学习总结');
  element(panel,'p','第 '+(data.day+1)+' 天　完成 '+done.length+'/'+stories.length+'　错选 '+Object.values(data.mistakes).reduce((a,b)=>a+b,0)+' 次\n掌握主题：'+[...new Set(done.map(q=>q.category))].join('、')+'\n'+Object.entries(data.mistakes).map(([k,v])=>k+' '+v).join(' · '));
  btn('打印新生办事手册',()=>printCards(stories.map((_,i)=>i)));
  btn('导出匿名统计',()=>download('青禾学习统计.json',{day:data.day+1,mode:data.mode,done:done.map(q=>q.id),mistakes:data.mistakes}));
  btn('回顾办事卡',collection);
  done.forEach(q=>btn(q.title,()=>card(stories.indexOf(q))));
}
function printCards(list){
  const area=element(document.body,'div','','printing');
  for(const n of list){const sheet=element(area,'article');element(sheet,'h2',stories[n].title);element(sheet,'p',cardText(n));element(sheet,'small',stories[n].source+' '+stories[n].url)}
  window.print();area.remove();
}
