// Node 24，默认只在本机提供游戏页面与聊天服务。
const http = require('node:http');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const {promisify} = require('node:util');
const {DatabaseSync} = require('node:sqlite');
const derive = promisify(crypto.scrypt);
const web = path.resolve(__dirname,'../Web');
const assets = new Set(['index.html','style.css','data.js','world.js','play.js','vendor/three.min.js',
  'guide/guide.css','guide/assistant.js','campus/routines.js','guide/library.js','guide/library.css','settings/options.js','settings/options.css','training/study.js','maps/maps.js','social/social.js','accounts/login.js','input/controls.js','ui/panels.css','ui/orange.svg']);
const types = {'.html':'text/html','.css':'text/css','.js':'text/javascript','.svg':'image/svg+xml'};

function createService(folder=path.resolve(__dirname,'../Accounts/Server'),tls=null){
  fs.mkdirSync(folder,{recursive:true});
  const db = new DatabaseSync(path.join(folder,'campus.sqlite'));
  db.exec(`
    CREATE TABLE IF NOT EXISTS students(name TEXT PRIMARY KEY, salt BLOB, hash BLOB);
    CREATE TABLE IF NOT EXISTS invites(sender TEXT, recipient TEXT, PRIMARY KEY(sender,recipient));
    CREATE TABLE IF NOT EXISTS messages(id INTEGER PRIMARY KEY, sender TEXT, recipient TEXT, body TEXT);
    CREATE INDEX IF NOT EXISTS received ON messages(recipient,id);
    CREATE INDEX IF NOT EXISTS posted ON messages(sender,id);
  `);
  const sessions=new Map(), attempts=new Map();
  function mutual(a,b){
    return db.prepare('SELECT count(*) AS n FROM invites WHERE (sender=? AND recipient=?) OR (sender=? AND recipient=?)').get(a,b,b,a).n===2;
  }
  function snapshot(name,token){
    const sent=db.prepare('SELECT recipient FROM invites WHERE sender=?').all(name).map(r=>r.recipient);
    const received=db.prepare('SELECT sender FROM invites WHERE recipient=?').all(name).map(r=>r.sender);
    const friends=sent.filter(n=>received.includes(n));
    const messages=db.prepare('SELECT * FROM messages WHERE sender=? OR recipient=? ORDER BY id DESC LIMIT 120').all(name,name).reverse();
    return {name,token,friends,incoming:received.filter(n=>!sent.includes(n)),pending:sent.filter(n=>!received.includes(n)),messages};
  }
  const valid=n=>typeof n==='string' && /^[\p{L}\p{Nd}_-]{1,12}$/u.test(n) && n.length<=12;
  async function api(op,q,address){
    const now=Date.now();
    for(const [id,s] of sessions)if(s.until<now)sessions.delete(id);
    if(op==='register'||op==='login'){
      const {name,password}=q;
      if(!valid(name)||typeof password!=='string'||password.length<8||password.length>80)
        return {error:'昵称限 1–12 个字母、汉字、数字、短横线或下划线，密码 8–80 位。'};
      const recent=(attempts.get(address)||[]).filter(t=>now-t<60000);
      if(recent.length>=15)return {error:'尝试次数过多，请稍后再试。'};
      attempts.set(address,[...recent,now]);
      const account=db.prepare('SELECT * FROM students WHERE name=?').get(name);
      const salt=account?.salt||crypto.randomBytes(16);
      const hash=await derive(password,salt,32);
      if(op==='register'){
        if(!db.prepare('INSERT OR IGNORE INTO students VALUES(?,?,?)').run(name,salt,hash).changes)
          return {error:'该昵称已注册。'};
      }else if(!account||!crypto.timingSafeEqual(hash,account.hash))return {error:'账号或密码不正确。'};
      const token=crypto.randomBytes(32).toString('hex');
      sessions.set(token,{name,until:now+86400000});
      return snapshot(name,token);
    }
    const session=sessions.get(q.token);
    if(!session)return {error:'请重新登录。'};
    const {name}=session;
    const {peer,body}=q;
    if(op==='logout'){sessions.delete(q.token);return {}}
    if(op==='invite'){
      if(!valid(peer)||peer===name||!db.prepare('SELECT name FROM students WHERE name=?').get(peer))
        return {error:'请填写另一位已注册玩家的昵称。'};
      db.prepare('INSERT OR IGNORE INTO invites VALUES(?,?)').run(name,peer);
    }else if(op==='send'){
      if(!valid(peer)||!mutual(name,peer))return {error:'需要双方确认好友。'};
      if(typeof body!=='string'||!body.trim()||body.length>200)return {error:'消息限 1–200 字。'};
      db.prepare('INSERT INTO messages(sender,recipient,body) VALUES(?,?,?)').run(name,peer,body.trim());
    }else if(op!=='poll')return {error:'未知请求'};
    return snapshot(name,q.token);
  }
  const handle=async(req,res)=>{
    res.setHeader('Cache-Control','no-store');
    res.setHeader('X-Content-Type-Options','nosniff');
    res.setHeader('X-Frame-Options','DENY');
    const pathOnly=req.url.split('?')[0];
    const file=pathOnly==='/'?'index.html':pathOnly.replace(/^\/Preview\//,'/').slice(1);
    if(req.method==='GET'&&['mobile/','mobile/index.html','mobile/content.js','mobile/mobile.js','mobile/style.css','mobile/orange.svg','mobile/library.js'].includes(file)){
      const name=file==='mobile/'?'index.html':file.slice(7);
      res.setHeader('Content-Type',types[path.extname(name)]+'; charset=utf-8');
      fs.createReadStream(path.join(web,'../Mobile',name)).on('error',()=>res.destroy()).pipe(res);return;
    }
    if(req.method==='GET'&&assets.has(file)){
      res.setHeader('Content-Type',types[path.extname(file)]+'; charset=utf-8');
      fs.createReadStream(path.join(web,file)).on('error',()=>res.destroy()).pipe(res);
      return;
    }
    if(req.method!=='POST'||!file.startsWith('api/')||!req.headers['content-type']?.startsWith('application/json')||
      (req.headers.origin && !['http://'+req.headers.host,'https://'+req.headers.host].includes(req.headers.origin))){
      res.writeHead(404);res.end();return;
    }
    res.setHeader('Content-Type','application/json; charset=utf-8');
    try {
      let data='';
      req.setEncoding('utf8');
      for await(const chunk of req){data+=chunk;if(data.length>4096)throw Error()}
      res.end(JSON.stringify(await api(file.slice(4),JSON.parse(data),req.socket.remoteAddress)));
    }catch{res.end(JSON.stringify({error:'请求未完成，请稍后再试。'}))}
  };
  const server=tls?require('node:https').createServer(tls,handle):http.createServer(handle);
  server.on('close',()=>db.close());
  return server;
}
module.exports={createService};
if(require.main===module){
  const host=process.env.QINGHE_HOST||'127.0.0.1';
  const tls=host==='127.0.0.1'?null:{
    cert:fs.readFileSync(process.env.QINGHE_CERT),key:fs.readFileSync(process.env.QINGHE_KEY)
  };
  const url=(tls?'https':'http')+'://'+host+':17326/';
  const server=createService(undefined,tls);
  server.on('error',e=>{
    if(e.code!=='EADDRINUSE')throw e;
    console.error('Port in use: '+url);
  });
  server.listen(17326,host,()=>{
    console.log('Open '+url+'  |  Ctrl+C to stop');
    if(process.argv.includes('--open')&&!tls)
      require('node:child_process').execFile('explorer.exe',[url]);
  });
}
