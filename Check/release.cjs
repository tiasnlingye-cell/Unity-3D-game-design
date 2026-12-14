const {chromium}=require('playwright');
const {createService}=require('../Server/server.cjs');
const fs=require('node:fs'),assert=require('node:assert/strict');
const {pathToFileURL}=require('node:url');
const fixture=require('./questions.json');
(async()=>{
 const server=createService(fs.mkdtempSync('Check/obj/release-'));
 await new Promise(ok=>server.listen(0,'127.0.0.1',ok));
 const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
 const base='http://127.0.0.1:'+server.address().port;
 const url=pathToFileURL(require('path').resolve('Web/index.html')).href;
 const errors=[];
 try{
  for(const entry of [url,base]){
   const m=await browser.newPage({viewport:{width:390,height:844}});
   m.on('pageerror',e=>errors.push(e.message));
   m.setDefaultTimeout(5000);
   await m.goto(entry).catch(e=>{if(!e.message.includes('interrupted'))throw e});
   await m.waitForSelector('main input');
   await m.fill('main input','军训服');
   await m.getByText(/^A2/).first().click();
   await m.locator('main .solid').click();
   await m.locator('nav button').last().click();
   assert.equal(await m.locator('main .row').count(),1);
   await m.getByText('练习',{exact:true}).click();
   await m.getByText(await m.evaluate(()=>campusData.tests[0].right),{exact:true}).click();
   await m.getByText('下一题').click();
   assert(await m.evaluate(()=>document.documentElement.scrollWidth<=390));
   await m.locator('nav button').first().click();
   await m.screenshot({path:'Check/obj/mobile.jpg'});
   await m.close();
  }
  console.log('PASS mobile offline and HTTP');
  const p=await browser.newPage({viewport:{width:1280,height:770}});
  p.setDefaultTimeout(5000);p.on('pageerror',e=>errors.push(e.message));
  const click=t=>p.locator('dialog button').filter({hasText:t}).first().click();
  await p.goto(url);
  await click('游客访问');await click('档案模式');
  await click('差了四分');assert.match(await p.innerText('dialog'),/材料/);
  await click('返回列表');await p.fill('dialog input','军训服');
  await click('军训服');assert.match(await p.innerText('dialog'),/先找/);
  await click('返回模式选择');await click('游戏模式');
  await p.keyboard.press('Tab');await click('15:00');
  assert(await p.evaluate(()=>data.hour===15&&!storageKey&&!localStorage.getItem('student-游客')));
  await p.reload();await click('离线本地模式');await click('下一步');await click('游戏模式');
  assert.deepEqual(await p.evaluate(rows=>rows.filter(({q,id})=>searchArticles(q)[0]?.id!==id),fixture),[]);
  assert(await p.evaluate(()=>sites.every(dest=>walkingRoute({x:0,z:-8},dest).length>0)));
  await p.keyboard.press('h');await p.waitForTimeout(1100);await p.screenshot({path:'Check/obj/wheel.jpg'});
  await p.keyboard.press('4');
  for(const sample of fixture){
    await p.fill('dialog input',sample.q);
    const hit=await p.evaluate(id=>panel.textContent.includes(library.find(a=>a.id===id).answer),sample.id);
    assert(hit,sample.q);
  }
  for(const q of ['请问老师火星怎么申请','火星怎么租飞船','在哪里学习养海豚','月球气温多少']){
    await p.fill('dialog input',q);
    assert.match(await p.innerText('dialog'),/没学会/);
    assert.doesNotMatch(await p.innerText('dialog'),/差了四分|平时分|李老师/);
  }
  await p.keyboard.press('Escape');
  await p.evaluate(()=>{data.steps[0]=1;journal()});
  await click('切到办事训练');
  assert(await p.evaluate(()=>data.mode==='training'&&data.steps[0]===0&&lockedSite(currentSite('hub'))));
  await p.evaluate(()=>{const f=goal();data.hour=nextSlot(f);place(currentSite(f.site),f);talk()});
  await click(await p.evaluate(()=>npc.role));await click('提交核对');
  for(const m of await p.evaluate(()=>stories[data.selected].materials))await p.getByText(m,{exact:true}).first().click();
  await click('提交核对');
  await p.waitForSelector('dialog.talk');
  await p.keyboard.press('Escape');await p.keyboard.press('Tab');await click('回到自由探索');
  assert(await p.evaluate(()=>data.steps[0]===1&&data.other.mistakes['材料']===1));
  await p.evaluate(()=>{data.replies[2]='hi';settings()});
  const event=p.waitForEvent('download');await click('导出 JSON');const download=await event;
  const file=await download.path();
  assert.doesNotMatch(fs.readFileSync(file,'utf8'),/password|messages|token|nickname/);
  let confirmations=0;
  p.on('dialog',d=>{confirmations++;d.accept()});
  await click('清空当前档案');await p.waitForFunction(()=>data.steps[0]===0);
  assert.equal(confirmations,2);
  await p.evaluate(()=>settings());await p.setInputFiles('input[type=file]',file);
  await p.waitForFunction(()=>data.steps[0]===1);
  assert(await p.evaluate(()=>data.other.mistakes['材料']===1));
  await p.evaluate(()=>{place(currentSite('hub'));advance(12)});
  await p.waitForFunction(()=>document.querySelector('#where').innerText.includes('门口'));
  assert.deepEqual(errors,[]);
  console.log('PASS 24 queries, unknowns, training gate and isolation, backup/reset/import and door');
 }finally{await browser.close();server.close()}
})();
