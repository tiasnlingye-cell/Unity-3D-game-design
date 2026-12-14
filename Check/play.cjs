const {chromium}=require('playwright');
const {pathToFileURL}=require('node:url');
const assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
 try{
  const page=await browser.newPage({viewport:{width:1280,height:770}});
  const errors=[];
  page.on('pageerror',e=>{errors.push(e.message);console.error(e.message)});
  page.setDefaultTimeout(6000);
  await page.goto(pathToFileURL(require('path').resolve('Web/index.html')).href);
  const press=k=>page.keyboard.press(k);
  const click=text=>page.locator('dialog button').filter({hasText:text}).first().click();
  const snap=name=>page.screenshot({path:'Check/obj/'+name+'.jpg',quality:80});
  await click('离线本地模式');await click('下一步');await click('游戏模式');
  await snap('dorm');
  await press('m');await snap('map');await click('行政楼');
  await snap('campus');
  await press('F3');
  assert(await page.locator('nav').isHidden());
  await press('F3');
  assert(await page.locator('nav').isVisible());
  async function visit(site,floor){
    await press('m');await click(site);await press('e');await click(floor[0]+'F');await snap('plan');await click('进入 '+floor);
  }
  async function chat(choice,first=false){
    await page.keyboard.down('w');
    await page.waitForFunction(()=>document.querySelector('#tip').textContent.includes('交谈'));
    await page.keyboard.up('w');
    await press('e');
    if(await page.locator('dialog.talk').count()===0)console.log(await page.evaluate(()=>[room?.Id,player,document.querySelector('dialog').className,document.querySelector('#tip').innerText]));
    if(first){await click('捞一下');await page.waitForTimeout(500);await snap('talk')}
    await click(choice);
    await press('Escape');
  }
  await visit('一号教学楼','201');
  await chat('计科一班',true);
  await press('f');await click('离开大楼');
  await visit('行政楼','201');
  await chat('成绩页面');
  await press('f');await click('1F');await click('进入 101');await chat('一食堂');
  await visit('学生公寓','101');await chat('三晚');
  await press('Tab');await click('15:00');
  await visit('行政楼','301');await chat('一起聊');
  await press('Tab');await click('19:00');
  await page.reload();await click('离线本地模式');await click('下一步');await click('游戏模式');
  await press('Tab');
  assert.equal(await page.locator('dialog button').filter({hasText:'✓'}).count(),3);
  assert.deepEqual(errors,[]);
  console.log('PASS: F3, movement, all three tasks, floor changes, reload');
 }finally{await browser.close()}
})();

