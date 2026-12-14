const {createService}=require('../Server/server.cjs');
const assert=require('node:assert/strict');
const fs=require('node:fs');
(async()=>{
 const dir=fs.mkdtempSync('Check/obj/persistence-');
 let server,base;
 const run=async()=>{
   server=createService(dir);
   await new Promise(ok=>server.listen(0,'127.0.0.1',ok));
   base='http://127.0.0.1:'+server.address().port;
 };
 const call=async(op,body)=>(await fetch(base+'/api/'+op,{method:'POST',headers:{'content-type':'application/json'},body:JSON.stringify(body)})).json();
 const login=name=>({name,password:'mock-pw-4567'});
 await run();
 try{
   const a=await call('register',login('小许'));
   const b=await call('register',login('小云'));
   const c=await call('register',login('小鹿'));
   assert((await call('login',{name:'小许',password:'badpass1234'})).error);
   assert((await call('register',login('小许'))).error);
   const msg={token:a.token,peer:b.name,body:'约好下午见'};
   assert((await call('send',msg)).error);
   await call('invite',msg);
   assert((await call('send',msg)).error);
   await call('invite',{token:b.token,peer:a.name});
   await call('send',msg);
   assert.equal((await call('poll',{token:c.token})).messages.length,0);
   await call('logout',{token:a.token});
   assert((await call('poll',{token:a.token})).error);
   await new Promise(ok=>server.close(ok));await run();
   const result=await call('login',login('小云'));
   assert.deepEqual(result.friends,['小许']);
   assert.equal(result.messages[0].body,msg.body);
   console.log('PASS: real login, mutual consent, isolation, logout, persistence after restart');
 } finally{server.close()}
})();
