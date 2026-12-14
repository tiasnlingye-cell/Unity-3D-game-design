const {chromium}=require('playwright');
const {createService}=require('../Server/server.cjs');
const fs=require('node:fs');
const assert=require('node:assert/strict');
(async()=>{
 const dir=fs.mkdtempSync('Check/obj/online-');
 const server=createService(dir);
 await new Promise(ok=>server.listen(0,'127.0.0.1',ok));
 const base='http://127.0.0.1:'+server.address().port;
 const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
 const errors=[];
 try{
  const click=(p,text)=>p.locator('dialog button').filter({hasText:text}).first().click();
  async function register(name){
    const p=await browser.newPage({viewport:{width:1280,height:770}});
    p.setDefaultTimeout(6500);
    p.on('pageerror',e=>{errors.push(e.message);console.error(e.message)});
    await p.goto(base);
    await click(p,'账号登录');
    await p.fill('#nickname',name);
    await p.fill('#password','demo1234');
    await click(p,'注册并登录');await click(p,'游戏模式');
    await p.waitForSelector('nav');
    await p.keyboard.press('Escape');
    await p.waitForSelector('.side');
    await click(p,'好友聊天');
    return p;
  }
  const a=await register('明月'),b=await register('小禾');
  const store=await a.evaluate(async()=>{await saveQueue;return profileFolder?.name});
  assert.equal(store,'Accounts');
  await a.fill('#invite input','小禾');await click(a,'加好友');
  await click(b,'接受 明月');
  await a.waitForSelector('#roster .on');
  await a.fill('#draft','明天去图书馆吗？');await click(a,'发送');
  await b.locator('#log').getByText(/图书馆/).waitFor();
  await b.locator('#toast').getByText(/图书馆/).waitFor();
  await b.screenshot({path:'Check/obj/social.jpg'});
  await b.fill('#draft','好，九点见！');await click(b,'发送');
  await a.locator('#log').getByText(/九点见/).waitFor();
  assert.equal((await a.locator('.side').boundingBox()).width,960);
  assert.equal((await fetch(base+'/Accounts/Server/campus.sqlite')).status,404);
  await a.evaluate(()=>card(0));await click(a,'分享给好友');await click(a,'发送给 小禾');
  await b.locator('#log').getByText(/青禾办事卡/).waitFor();
  assert.deepEqual(errors,[]);
  console.log('PASS: two accounts, invite, accept, two-way chat, notification, 75% panel');
 }finally{await browser.close();server.close()}
})();
