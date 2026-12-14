let account='',storageKey='',user=null,profileFolder=null,saveQueue=Promise.resolve();
function fresh(){
  return {version:2,mode:"free",other:null,recent:[],saved:[],review:[],mistakes:{},history:[],day:0,visited:['dorm'],sound:false,conflict:false,explore:false,ids:stories.map(q=>q.id),steps:stories.map(()=>0),hour:9,motion:true,selected:0,plaza:false,replies:[]};
}
function migrate(old){
  if(!old)return fresh();
  const ids=old.ids||stories.slice(0,old.steps?.length).map(s=>s.id);
  if(!Number.isInteger(old.selected)||!ids[old.selected]||!Array.isArray(ids)||new Set(ids).size!==ids.length||!ids.every(id=>stories.some(s=>s.id===id))||!Array.isArray(old.steps)||ids.length!==old.steps.length||!hours.includes(old.hour))throw Error();
  const d={...fresh(),...old,ids:stories.map(q=>q.id)};
  d.selected=Math.max(0,d.ids.indexOf(ids[old.selected]));
  d.steps=stories.map(q=>{
    const pos=ids.indexOf(q.id),n=pos<0?0:old.steps[pos];
    if(!Number.isInteger(n)||n<0||n>q.steps.length)throw Error();
    return n;
  });
  if(!Array.isArray(d.visited)||!Array.isArray(d.replies)||!Number.isInteger(d.day)||d.day<0)throw Error();
  if(!d.mistakes||Array.isArray(d.mistakes)||!["free","training"].includes(d.mode)||!["history","recent","review","saved"].every(k=>Array.isArray(d[k])))throw Error();
  d.replies=Array.from(d.replies,x=>x??"");
  if(d.other){
    const other=migrate({...fresh(),...d.other,ids,other:null});
    d.other=activeProgress(other);
  }
  return d;
}
const readLocal=k=>{try{return localStorage.getItem(k)}catch{return null}};
function saveProgress(){
  if(!storageKey){$('saveStatus').textContent='游客 · 不保存进度';return;}
  const key=storageKey,json=JSON.stringify(data),folder=chosenFolder;
  const status=$('saveStatus');status.textContent='保存中…';
  let saved=false;
  try{localStorage.setItem(key,json);saved=true}catch{}
  status.textContent=saved?'✓ 已保存':'未保存 · 请导出';

  saveQueue=saveQueue.then(async()=>{
    if(!folder){
      if(!navigator.storage?.getDirectory)return;
      profileFolder??=await (await navigator.storage.getDirectory()).getDirectoryHandle('Accounts',{create:true});
    }
    const file=await (folder||profileFolder).getFileHandle(fileName(key),{create:true});
    const stream=await file.createWritable();
    await stream.write(json);
    await stream.close();if(storageKey===key)status.textContent="✓ 已保存";
  }).catch(()=>{profileFolder=null;if(folder)notify('存档提醒','无法写入所选目录，本次使用浏览器缓存。')});
}
let chosenFolder;
const fileName=key=>'campus-'+Array.from(new TextEncoder().encode(key),v=>v.toString(16).padStart(2,'0')).join('')+'.json';
async function startProfile(name,online){
  if(chosenFolder){
    await saveQueue;
    const k=(online?'player-':'student-')+name;
    try{
      const file=await chosenFolder.getFileHandle(fileName(k));
      const saved=await (await file.getFile()).text();
      const profile=JSON.parse(saved);
      migrate(profile);
      localStorage.setItem(k,saved);
    }catch(e){
      if(e.name!=='NotFoundError'){$('error').textContent='档案读取失败，请检查所选文件夹。';return}
    }
  }
  account=name;user=online;
  storageKey=(online?'player-':'student-')+name;
  data=fresh();
  try{
    const old=JSON.parse(readLocal(storageKey)||(!online&&name==='林晨'?readLocal('qinghe.preview.v1'):null));
    data=migrate(old);
  }catch{storageKey='';user=null;$('error').textContent='档案无法读取，原档未覆盖。';return}
  try{localStorage.setItem('qinghe.last',name)}catch{}
  modeMenu();
}
function welcome(title,step){
  panel.className='login';
  panel.setAttribute('aria-label',title);
  panel.innerHTML='<img src="ui/orange.svg" alt="果冻橙子"><small>青禾大学　/　新生手记　·　'+step+' / 2</small><h2>'+title+'</h2>';
  panel.scrollTop=0;
}
function option(title,detail,run){
  const b=action(panel,title,run,'entry');
  element(b,'span',detail);
}
function modeMenu(){
  welcome('选择模式',2);
  option('档案模式','查看校园手册与办事流程',openArchive);
  option('游戏模式','进入 3D 校园，体验任务',enterCampus);
  btn('返回登录方式',()=>{
    if(user)request('logout',{token:user.token}).catch(()=>{});
    login();
  });
  panel.querySelector('button').focus();
}
function enterCampus(){
  prepared='';peer='';freeCursor=false;hidden=false;
  place(data.plaza?null:currentSite('dorm'),data.plaza?null:floors.find(f=>f.Id===campusData.home));
  firstVisit();
  notify('果冻橙子',campusData.friends[0].greeting);
}
function login(online=null){
  storageKey='';user=null;keys.clear();unlockMouse();
  site=room=npc=null;
  Object.assign(player,{x:0,z:-8,pitch:0,yaw:0});
  buildWorld(null,null,9);
  $('toast').hidden=true;
  if(online===null){
    welcome('选择登录方式',1);
    option('账号登录','登录或注册，使用好友聊天',()=>login(true));
    option('游客访问','直接体验，本次进度不保存',()=>{
      account='游客';data=fresh();modeMenu();
    });
    option('离线本地模式','按昵称在本机保存进度',()=>login(false));
    if(!panel.open)panel.showModal();
    panel.querySelector('button').focus();
    update();return;
  }
  welcome(online?'账号登录':'离线本地模式',1);
  panel.insertAdjacentHTML('beforeend',
   '<form><label>昵称<input id="nickname" maxlength="12" required autocomplete="username"></label>'+
   (online?'<label>密码<input type="password" id="password" minlength="8" maxlength="80" required autocomplete="current-password"></label>':'')+
   '<p id="error"></p><button class="on" type="submit">'+(online?'登录':'下一步')+'</button>'+
   (online?'<button type="submit" value="register">注册并登录</button>':'')+'</form>'+
   '<small>'+(online?'仅共享好友与聊天，进度独立。请用测试昵称和独立测试密码。':'输入不同昵称可新建或切换本地档案。')+'</small>');
  $('nickname').value=readLocal('qinghe.last')||'林晨';

  if(online&&location.protocol==='file:'){
    $('error').textContent='请先运行「Start-Local-Server.cmd」，再打开联机入口。';
    panel.querySelector('form').insertAdjacentHTML('beforeend','<a href="http://127.0.0.1:17326/">联机入口 ↗</a>');
    panel.querySelectorAll('form button').forEach(b=>b.disabled=true);
  }
  if(window.showDirectoryPicker){
    const choose=document.createElement('button');
    choose.textContent=chosenFolder?'存档目录 · '+chosenFolder.name:'选择存档文件夹（可选）';
    choose.onclick=async()=>{
      try{
        const parent=await window.showDirectoryPicker({mode:'readwrite'});
        chosenFolder=await parent.getDirectoryHandle('QingheProfiles',{create:true});
        choose.textContent='存档目录 · '+chosenFolder.name;
      }catch(err){if(err.name!=='AbortError')$('error').textContent='无法访问所选目录。'}
    };
    panel.append(choose);
  }
  btn('返回登录方式',()=>login());
  const form=panel.querySelector('form');
  form.onsubmit=async e=>{
    e.preventDefault();
    const name=$('nickname').value.trim();
    if(!/^[\p{L}\p{Nd}_-]{1,12}$/u.test(name))return $('error').textContent='昵称支持汉字、字母、数字、短横线和下划线。';
    const buttons=panel.querySelectorAll('button');
    buttons.forEach(b=>b.disabled=true);
    try{
      if(!online)return await startProfile(name,null);
      const result=await request(e.submitter?.value||'login',{name,password:$('password').value});
      if(form.isConnected){$('password').value='';await startProfile(name,result);}
    }catch(err){if(form.isConnected)$('error').textContent=err.message}
    finally{buttons.forEach(b=>b.disabled=false)}
  };
  if(!panel.open)panel.showModal();
  $('nickname').focus();
  update();
}

function openArchive(){
  panel.className='login archive';
  panel.setAttribute('aria-label','档案模式');
  panel.replaceChildren();
  btn('返回模式选择',modeMenu,'back');
  element(panel,'h2','档案模式');
  const input=element(panel,'input');
  input.type='search';input.placeholder='搜索校园手册与办事卡';
  input.setAttribute('aria-label',input.placeholder);
  const list=element(panel,'section'),detail=element(panel,'section');
  function view(show){
    list.hidden=input.hidden=true;detail.hidden=false;
    detail.replaceChildren();action(detail,'‹ 返回列表',render);
    show();panel.scrollTop=0;
  }
  function render(){
    detail.hidden=true;list.hidden=input.hidden=false;list.replaceChildren();
    const q=input.value.trim().toLowerCase(),results=searchArticles(q);
    const matches=stories.filter((s,i)=>entries[i].keywords.toLowerCase().includes(q)||results.some(a=>a.caseId===s.id));
    element(list,'h4','办事卡 · '+matches.length);
    matches.forEach(s=>action(list,s.title,()=>view(()=>{
      element(detail,'h3',s.title);element(detail,'p',cardText(stories.indexOf(s)));reference(s);
    })));
    element(list,'h4','校园手册 · '+results.length);
    results.forEach(a=>action(list,a.q,()=>view(()=>articleView(detail,a)),'line'));
  }
  input.oninput=render;render();input.focus();
}
