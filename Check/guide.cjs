const {chromium}=require('playwright');
const {createService}=require('../Server/server.cjs');
const assert=require('node:assert/strict');
(async()=>{
 const server=createService('Check/obj/guide');
 await new Promise(ok=>server.listen(0,'127.0.0.1',ok));
 const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
 try{
  const page=await browser.newPage({viewport:{width:1280,height:770}});
  page.setDefaultTimeout(4000);
  const errors=[];
  page.on('pageerror',e=>errors.push(e.message));
  const press=k=>page.keyboard.press(k);
  const click=t=>page.locator('dialog button').filter({hasText:t}).first().click();
  const see=t=>page.locator('dialog').filter({hasText:t}).waitFor();
  await page.goto('http://127.0.0.1:'+server.address().port);
  await click('离线本地模式');await click('下一步');await click('游戏模式');await press('h');
  assert.equal(await page.locator('.orbit i').count(),28);
  await page.waitForTimeout(265);
  await page.screenshot({path:'Check/obj/wheel.jpg'});
  await press('1');await see('李老师');await see('现在就能去');
  await press('Escape');await press('h');await press('2');
  await click('住宿');await click('两点还没熄麦');await see('张阿姨');
  await click('轮盘');await press('3');
  await page.fill('.manual input','挂失');
  await click('饭卡去哪了');await see('周老师');
  await click('切换时间');await click('12:00');
  await press('h');await press('4');await page.fill('.manual input','饭卡丢了怎么办');
  await see('切到 15:00');
  await page.screenshot({path:'Check/obj/answer.jpg'});
  await click('饭卡去哪了');await click('前往行政楼门口');
  assert.deepEqual(await page.evaluate(()=>[player.x,player.z,data.selected]),[0,29,1]);
  assert.deepEqual(errors,[]);
  console.log('PASS guide, particles, categories, search, time and destination');
 }finally{await browser.close();server.close()}
})();
