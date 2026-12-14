const library=campusData.articles;
const topicsList=[...new Set(library.map(a=>a.section))];
function element(parent,tag,text='',cls=''){
  const node=document.createElement(tag);
  node.textContent=text;node.className=cls;parent.append(node);return node;
}
function action(parent,text,fn,cls=''){
  const b=element(parent,'button',text,cls);b.onclick=fn;return b;
}
function searchArticles(value){
  const q=value.trim().toLowerCase().replace(/[\s？！?，。]/g,'');
  if(!q)return library;
  const rank=a=>{
    const title=a.q.toLowerCase().replace(/[\s、/？]/g,'');
    let score=title.includes(q)?20:0;
    for(const t of a.tags.toLowerCase().split(' ')){
      if(t.length<2)continue;
      if(t===q)score+=50;
      else if(q.includes(t))score+=t.length*4;
      else if(q.length>=2&&t.includes(q))score+=2;
    }
    if(!score&&q.length>=4){
      const pieces=new Set();
      for(let j=0;j<q.length-1;j++){
        const part=q.slice(j,j+2);
        if(!/怎么|什么|办理|如何|申请|时候|哪里|补办|在哪|找谁/.test(part)&&title.includes(part))pieces.add(part);
      }
      if(pieces.size>=2)score=pieces.size;
    }
    return score;
  };
  return library.map(a=>[a,rank(a)]).filter(r=>r[1]>0).sort((a,b)=>b[1]-a[1]).map(r=>r[0]);
}
function articleView(root,a){
  element(root,'small',a.id+' · '+a.section);
  element(root,'h2',a.q);
  element(root,'b','先找 '+a.desk);
  element(root,'p',a.answer);
  const link=element(root,'a','查阅参考资料 ↗');
  link.href=a.url;link.target='_blank';link.rel='noopener noreferrer';
  element(root,'small','　资料核对 '+a.checked+' · 以本校当年通知为准');
}
function cardText(n){
  const q=campusData.stories[n];
  const lines=campusData.handbook[n].tips.map((t,i)=>{
    const f=campusData.floors.find(f=>f.Id===t.room),s=campusData.sites.find(s=>s.id===f.site);
    const p=campusData.people.find(p=>p.id===f.person);
    const hours=p.hours.filter(h=>s.hours.includes(h)&&f.hours.includes(h));
    return (i+1)+' · '+s.name+' '+f.level+'F '+f.room+' / '+p.name+'（'+hours.map(h=>h+':00').join('、')+'）\n'+q.instructions[i];
  });
  return ['材料　'+q.materials.join('、'),'节点　'+q.deadline+'　·　游戏练习约 '+q.steps.length*3+' 分钟',...lines,
    '避坑　'+(q.practice?q.practice[1]+' → '+q.practice[2]:q.steps[0].pause),'结果　'+q.end,'青禾大学虚构演练 · 以本校当年通知为准'].join('\n\n');
}
function issue(a){
  popup('校园问答');
  articleView(panel,a);
  btn(data.saved.includes(a.id)?'取消收藏':'收藏',()=>{data.saved=data.saved.includes(a.id)?data.saved.filter(id=>id!==a.id):[...data.saved,a.id];issue(a)});
  const n=stories.findIndex(q=>q.id===a.caseId);
  if(n>=0)btn('追踪 · '+stories[n].title,()=>track(n),'on');
  btn('继续搜索',()=>choose(2));
}
function remember(q){
  if(!q)return;
  data.recent=[q,...data.recent.filter(r=>r!==q)].slice(0,6);
  saveProgress();
}
function directory(){
  popup('找谁办理','先分清事情归谁管，再选窗口。');
  library.filter(a=>a.id.startsWith('K')).forEach(a=>btn(a.q+'　·　'+a.desk,()=>issue(a),'line'));
  btn('窗口小测',()=>quiz(campusData.tests.filter(t=>t.question.includes('第一步'))),'on');
}
function showHelp(list,q,chat,category){
  list.replaceChildren();
  const articles=searchArticles(q).filter(a=>category==='全部'||a.section===category);
  const direct=chat&&q&&articles.length;
  const matches=stories.map((s,n)=>({s,n})).filter(({s,n})=>
    direct?articles[0].caseId===s.id:(category==='全部'||s.category===category)&&(!q||entries[n].keywords.toLowerCase().includes(q)||
    articles.some(a=>a.caseId===s.id)||s.tags.split(' ').some(t=>t.length>1&&!['老师','申请','丢失','找不到','预约','请假'].includes(t)&&q.includes(t))));
  const fill=t=>{const input=panel.querySelector('input');input.value=t;input.oninput()};
  if(chat&&/^(我该|我|当前任务|这个任务)?(下一步|什么时候去|下一步怎么做|几点去)[？?]?$/.test(q)){
    guide(list,'当前任务 · '+stories[data.selected].title+'\n'+advice(data.selected));return;
  }
  if(chat&&/^(你好|你喜欢什么|你喜欢吃什么)[？?]?$/.test(q))return guide(list,'我喜欢吃果冻橙，窗边那颗是给我的吗？');
  if(chat&&/^(怎么回宿舍|怎么回寝室|出生点)[？?]?$/.test(q))return guide(list,'按 M 到学生公寓，按 E 选 3F 进入 301。');
  if(!q&&chat){
    ['我该什么时候去？','怎么回寝室？','你喜欢什么？',...data.recent].forEach(t=>action(list,t,()=>fill(t)));return;
  }
  if(!q&&data.recent.length){element(list,'small','最近搜索　');data.recent.forEach(t=>action(list,t,()=>fill(t)))}
  if(chat&&q&&articles.length)guide(list,articles[0].desk+'\n'+articles[0].answer);
  if(chat&&q&&matches.length===1)guide(list,advice(matches[0].n));
  if(!matches.length&&!articles.length){
    guide(list,'我还没学会这个问题。试试下面的分类，或去学生事务大厅咨询。');
    ['学习','教务','生活','住宿','资助','社交'].forEach(c=>action(list,c,()=>showHelp(list,'',false,c)));
    element(list,'h4','你可能想找');
    library.filter(a=>['A1','A2','G6'].includes(a.id)).forEach(a=>action(list,a.q,()=>issue(a),'line'));
    action(list,'人工咨询 · 学生事务大厅',()=>travelTo(currentSite('hub')));return;
  }
  if(matches.length)element(list,'h4','可玩任务 · '+matches.length);
  matches.forEach(({s,n})=>action(list,s.category+'　·　'+s.title+'　/　'+(target(n)?'追踪任务':'已完成 · 回顾'),()=>{remember(q);track(n)},'line'));
  if(articles.length)element(list,'h4','手册问答 · '+articles.length);
  articles.forEach(a=>action(list,a.id+'　'+a.q,()=>{remember(q);issue(a)},'line'));
}
