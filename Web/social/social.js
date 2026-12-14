let peer='',toastTimer,activeTab='talk',contact=0;
function guide(parent,words){
  const block=document.createElement('div');block.className='guide';
  block.innerHTML='<img src="ui/orange.svg" alt="云朵"><div><b>果冻橙子</b><br></div>';
  block.lastChild.append(document.createTextNode(words));
  parent.append(block);
}
function notify(from,body){
  const toast=$('toast');
  toast.innerText=from+'\n'+body;
  toast.hidden=hidden&& !panel.open;
  clearTimeout(toastTimer);
  toastTimer=setTimeout(()=>toast.hidden=true,4500);
}
async function request(op,payload){
  let res;
  try{
    res=await fetch('/api/'+op,{method:'POST',headers:{'Content-Type':'application/json'},
      body:JSON.stringify(payload),signal:AbortSignal.timeout(5000)});
    if(!res.ok)throw Error();
  }catch{throw Error('连接中断，请检查聊天服务。')}
  const result=await res.json();
  if(result.error)throw Error(result.error);
  return result;
}
let pendingRequest=Promise.resolve();
function sync(op='poll',fields={}){
  const token=user?.token;
  if(!token)return;
  pendingRequest=pendingRequest.then(async()=>{
    if(user?.token!==token)return;
    try{
      const next=await request(op,{token,...fields});
      if(user?.token!==token)return;
      const last=user.messages.at(-1)?.id||0;
      for(const msg of next.messages)if(msg.id>last&&msg.recipient===account)notify(msg.sender,msg.body);
      for(const name of next.incoming)if(!user.incoming.includes(name))notify('好友申请',name);
      user=next;
      if($('roster')){
        refreshChat();
        $('netState').textContent='';
        if(op!=='poll'&&$('draft')?.value===fields.body)$('draft').value='';
      }
    }catch(err){if($('netState'))$('netState').textContent=err.message;notify('好友聊天',err.message)}
  });
  return pendingRequest;
}
setInterval(()=>{if(user)sync()},1500);
function refreshChat(){
  const list=$('roster');
  list.replaceChildren();
  const add=(title,fn,on=false)=>{
    const b=document.createElement('button');b.textContent=title;b.onclick=fn;
    if(on)b.className='on';list.append(b);
  };
  for(const n of user.incoming)add('接受 '+n,()=>sync('invite',{peer:n}));
  for(const n of user.pending)add(n+' · 已申请',()=>{});
  if(!user.friends.includes(peer))peer=user.friends[0]||'';
  for(const n of user.friends)add(n,()=>{peer=n;refreshChat()},peer===n);
  const log=$('log');
  const lines=user.messages.filter(m=>m.sender===peer||m.recipient===peer).map(m=>m.sender+'　'+m.body);
  const body=peer?lines.join('\n')||'和 '+peer+' 打个招呼吧。':'填写已注册的玩家昵称，对方接受后即可聊天。';
  if(log.textContent!==body){log.textContent=body;log.scrollTop=log.scrollHeight}
  $('draft').disabled=!peer;
}
function pauseMenu(tab=activeTab){
  activeTab=tab;
  dirtyFrame=true;
  popup('青禾大学　/　已暂停','','side');
  panel.querySelector('.back').textContent='继续游戏　Esc';
  const identity=document.createElement('p');
  identity.textContent=account+'　·　'+(user?'联机账号 · 仅共享好友与聊天，进度独立':storageKey?'本地档案':'游客访问');
  panel.append(identity);
  btn('交谈',()=>pauseMenu('talk'),tab==='talk'?'on':'');
  btn('好友聊天',()=>pauseMenu('friends'),tab==='friends'?'on':'');
  btn('地图 M',atlas);btn('手记 Tab',journal);
  btn('设置与存档',settings);
  btn('切换账号',()=>{
    if(user)request('logout',{token:user.token}).catch(()=>{});
    activeTab='talk';login();
  });
  if(tab==='talk'){
    heading('校园伙伴');
    campusData.friends.forEach((f,i)=>btn(f.name,()=>{contact=i;pauseMenu('talk')},i===contact?'on':''));
    const f=campusData.friends[contact];
    if(!contact)guide(panel,f.greeting);
    else heading(f.name+' · '+f.role+'　'+f.greeting);
    const reply=data.replies[contact];
    if(reply){
      const answer=document.createElement('p');answer.textContent=contact===0?advice(data.selected):reply;panel.append(answer);
    }
    btn(f.question,()=>{
      const answer=contact===0?advice(data.selected):f.answer;
      data.replies[contact]=answer;
      pauseMenu('talk');notify(f.name,answer);
    },'line');
  }else if(!user){
    heading('真人好友');
    panel.insertAdjacentHTML('beforeend','<p>请使用联机账号登录，好友和聊天记录独立保存。</p>');
    btn('联机登录',()=>login(true),'on');
  }else{
    panel.insertAdjacentHTML('beforeend','<h4>真人好友</h4><form id="invite"><input maxlength="12" required placeholder="玩家昵称"><button>加好友</button></form>'+
      '<div id="roster"></div><div id="log"></div><form id="send"><input id="draft" maxlength="200" required placeholder="输入消息"><button class="on">发送</button></form><small id="netState"></small>');
    $('invite').onsubmit=e=>{e.preventDefault();sync('invite',{peer:e.target.elements[0].value.trim()})};
    $('send').onsubmit=e=>{e.preventDefault();if(peer)sync('send',{peer,body:$('draft').value})};
    refreshChat();
  }
}
