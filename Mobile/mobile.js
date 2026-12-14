const root=document.querySelector('main'),nav=document.querySelector('nav');
let fav=[];
try{fav=JSON.parse(localStorage.getItem('qinghe.mobile'))||[]}catch{}
function bookmark(key,open){
  action(root,fav.includes(key)?'移除收藏':'收藏',()=>{
    fav=fav.includes(key)?fav.filter(i=>i!==key):[...fav,key];
    try{localStorage.setItem('qinghe.mobile',JSON.stringify(fav))}catch{}
    open();
  },'solid');
}
function article(a){
  root.replaceChildren();
  action(root,'‹ 返回检索',()=>select(0));
  articleView(root,a);
  bookmark(a.id,()=>article(a));
  const n=campusData.stories.findIndex(q=>q.id===a.caseId);
  if(n>=0)action(root,'查看办事卡',()=>card(n));
  window.scrollTo(0,0);
}
function card(n){
  const q=campusData.stories[n];
  root.replaceChildren();
  action(root,'‹ 全部办事卡',()=>select(1));element(root,'h2',q.title);
  element(root,'p',cardText(n));
  bookmark(q.id,()=>card(n));
  const link=element(root,'a',q.source+' ↗');link.href=q.url;
  action(root,'打印',()=>print());
  window.scrollTo(0,0);
}
function practice(n=0){
  root.replaceChildren();
  const pool=campusData.tests,q=pool[n%pool.length];
  element(root,'small','第 '+(n%pool.length+1)+' / '+pool.length+' 题');
  element(root,'h2',q.question);
  for(const t of [q.right,q.wrong].sort())action(root,t,()=>{
    feedback.textContent=(t===q.right?'答对了。':'再试试。')+q.why;
    if(t===q.right)next.hidden=false;
  },'row');
  const feedback=element(root,'p');feedback.setAttribute('role','status');
  const next=action(root,'下一题',()=>practice(n+1),'solid');next.hidden=true;
}
let query='',category='全部';
function select(tab){
  [...nav.children].forEach((b,i)=>b.className=i===tab?'solid':'');
  root.replaceChildren();
  if(tab===2)return practice();
  if(tab===1||tab===3){
    element(root,'h2',tab===1?'20 张办事卡':'我的收藏 · '+fav.length);
    campusData.stories.forEach((q,n)=>{
      if(tab===1||fav.includes(q.id))action(root,q.category+'　'+q.title,()=>card(n),'row');
    });
    if(tab===3)library.filter(a=>fav.includes(a.id)).forEach(a=>action(root,a.q,()=>article(a),'row'));
    return;
  }
  const input=element(root,'input');input.placeholder='搜军训服、转专业、医保…';input.value=query;
  input.setAttribute('aria-label','搜索手册');
  const choice=element(root,'select');choice.setAttribute('aria-label','分类');
  ['全部',...topicsList].forEach(t=>element(choice,'option',t));choice.value=category;
  const list=element(root,'section');
  function show(){
    query=input.value;category=choice.value;list.replaceChildren();
    const matches=searchArticles(query).filter(a=>category==='全部'||a.section===category);
    element(list,'small',matches.length?matches.length+' 条问答':'没找到，试试缩短关键词或调整分类。');
    matches.forEach(a=>action(list,a.id+'　'+a.q,()=>article(a),'row'));
  }
  input.oninput=choice.onchange=show;show();
}
['手册','办事卡','练习','收藏'].forEach((t,i)=>action(nav,t,()=>select(i)));select(0);
