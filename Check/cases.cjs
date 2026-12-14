const {chromium}=require('playwright');
const {pathToFileURL}=require('node:url');
const assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
 try{
  const p=await browser.newPage({viewport:{width:1280,height:770}});
  p.setDefaultTimeout(4500);
  const errors=[];
  p.on('pageerror',e=>errors.push(e.message));
  const click=t=>p.locator('dialog button').filter({hasText:t}).first().click();
  const press=k=>p.keyboard.press(k);
  await p.goto(pathToFileURL(require('path').resolve('Web/index.html')).href);
  await p.evaluate(()=>localStorage.setItem('student-林晨',JSON.stringify({steps:[1,1,0],selected:1,hour:9})));
  await click('离线本地模式');await click('下一步');await click('游戏模式');
  assert.deepEqual(await p.evaluate(()=>data.steps.slice(0,4)),[1,1,0,0]);
  await press('Tab');await click('睡到明早');
  assert.equal(await p.evaluate(()=>data.day),1);
  await press('Tab');await click('首次步行');await click('校园地图');await click('行政楼');
  await p.getByText('首次步行 · 行政楼').waitFor();
  await press('Escape');await press('Tab');await click('首次步行');await press('Escape');
  const cases=await p.evaluate(()=>stories.slice(3).map(q=>({title:q.title,practice:q.practice,steps:q.steps.map(s=>{
    const f=floors.find(f=>f.person===s.person);
    return {time:person(s.person).hours[0],building:currentSite(f.site).name,level:f.level,room:f.room.slice(0,3),ask:s.ask};
  })})));
  assert.equal(cases.length,17);
  for(const q of cases){
    await press('h');await press('2');await click(q.title);
    assert.match(await p.locator('dialog a').getAttribute('href'),/\.(?:edu|gov)\.cn\//);
    await press('Escape');
    for(const s of q.steps){
      await press('Tab');await click(s.time+':00');
      await press('m');await click(s.building);await press('e');
      await click(s.level+'F');await click('进入 '+s.room);
      await p.keyboard.down('w');
      await p.waitForFunction(()=>document.querySelector('#tip').textContent.includes('交谈'));
      await p.keyboard.up('w');await press('e');await click(s.ask);
      if(s===q.steps.at(-1)){
        await click(q.practice[1]);
        assert(await p.evaluate(()=>!!target(data.selected)));
        await click(q.practice[0]);
      }
      await press('Escape');
    }
    assert.equal(await p.evaluate(()=>!!target(data.selected)),false);
    console.log('PASS',q.title);
  }
  await p.reload();await click('离线本地模式');await click('下一步');await click('游戏模式');
  assert(await p.evaluate(()=>stories.slice(3).every((q,i)=>!target(i+3))));
  assert.deepEqual(errors,[]);
 }finally{await browser.close()}
})();
