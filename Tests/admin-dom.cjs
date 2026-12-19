const assert = require('node:assert/strict');
const fs = require('node:fs');
const { JSDOM } = require('jsdom');
const html = fs.readFileSync(__dirname + '/../Web/config.html', 'utf8');
const dom = new JSDOM(html, {url:'https://test.local/',runScripts:'outside-only'});
const w = dom.window, d = w.document;
const id = 'aaaaaaaa000000000000000000000001';
let saved;
w.ApiClient = {accessToken:()=> 'test', getCurrentUserId:()=> 'user', getUrl:p=>p, ajax:async o=>{
    switch(o.url){
        case 'StudioCollections/admin/groups': return [{id,name:'Marvel',studioIds:[id],visible:true,logoMode:'none',videoMode:'none'}];
        case 'StudioCollections/settings': return {sectionTitle:'Studios',hoverDelayMs:180};
        case 'StudioCollections/daily': return {palette:[]};
        case 'StudioCollections/presets/catalog': return {names:['marvel-studios'],aliases:[{key:'marvel',preset:'marvel-studios'}]};
        case 'Studios': return {Items:[{Id:id,Name:'Marvel Studios'}],TotalRecordCount:1};
        case 'StudioCollections/admin/configuration': saved=JSON.parse(o.data);return {};
        case 'StudioCollections/admin/diagnostics': return {hssRegistered:true,groups:1};
        default: throw Error(o.url);
    }
}};
const until = async fn=>{for(let i=0;i<50;i++){if(fn())return;await new Promise(r=>setTimeout(r,20))}throw Error('timed out: '+d.querySelector('#scConfigStatus').textContent);};
(async()=>{
    w.eval(d.querySelector('script').textContent);
    await until(()=>!d.querySelector('#scConfigSave').disabled);
    assert.equal(d.querySelectorAll('.sc-list').length,0);
    const toggle=d.querySelector('button[aria-label="Déplier"]');toggle.click();
    assert.equal(d.querySelectorAll('.sc-list').length,2);
    assert.ok([...d.querySelectorAll('option')].some(o=>o.value==='marvel-studios'));
    toggle.click();toggle.click();assert.equal(d.querySelectorAll('.sc-list').length,2);
    const delay=d.querySelector('input[type="number"]');delay.value='750';delay.dispatchEvent(new w.Event('input'));
    d.querySelector('#scConfigSave').click();
    await until(()=>saved);
    assert.equal(saved.settings.HoverDelayMs,750);assert.equal(saved.groups[0].name,'Marvel');
    assert.equal(saved.groups[0].order,0);
    console.log('PASS: lazy admin editors, shared preset catalog and combined save');
})().catch(e=>{console.error(e);process.exitCode=1}).finally(()=>w.close());
