const assert = require('node:assert/strict');
const fs = require('node:fs');
const { JSDOM } = require('jsdom');
const id = 'c73e497d-5362-4c43-9505-c63f1c1eaa02';
const dom = new JSDOM('<style>.hide{display:none!important}.homeSectionsContainer{display:flex;flex-direction:column}</style><main id="indexPage"><div class="homeSectionsContainer"><div id="a" style="order:2">A</div><div id="b" style="order:4">B</div></div></main>',{url:'https://sc-test.local/#/home',runScripts:'outside-only',pretendToBeVisual:true});
const w = dom.window, d = w.document;
const errors = [];
dom.virtualConsole.on('jsdomError',e=>errors.push(e.message));
w.HTMLElement.prototype.getClientRects=function(){return this.closest('[hidden]')?[]:[{}]};
w.matchMedia=()=>({matches:false});
w.ResizeObserver=class{observe(){}disconnect(){}};
w.IntersectionObserver=class{observe(){}disconnect(){}unobserve(){}};
const groups = [
  {Id:'aaaaaaaa-0000-0000-0000-000000000001',Name:'Alpha',StudioIds:['aa000000000000000000000000000001'],Order:0,Visible:true,LogoMode:'none',VideoMode:'none'},
  {Id:'aaaaaaaa-0000-0000-0000-000000000002',Name:'Beta',StudioIds:['aa000000000000000000000000000002'],Order:1,Visible:true,LogoMode:'none',VideoMode:'none'}
];
const state={revision:'one',groups,calls:0};
w.ApiClient={accessToken:()=> 'test',getCurrentUserId:()=> 'user1',serverAddress:()=>w.location.origin,getUrl:p=>w.location.origin+'/'+p,
 ajax:async ({url})=>{
   const p=new URL(url).pathname;
   if(p.endsWith('/home')){state.calls++;return {groups:state.revision==='one'?state.groups:[...state.groups].reverse(),settings:{SectionTitle:'Studios',VideoDevices:'none',RandomOrder:true,ShowCounts:false,HideEmptyGroups:false},revision:state.revision,palette:[{Bg:'linear-gradient(red,blue)',Shadow:'red'},{Bg:'linear-gradient(green,black)',Shadow:'green'}]};}
   if(p.endsWith('/groups'))return state.groups;
   if(p.endsWith('/settings'))return {SectionTitle:'Studios',VideoDevices:'none',RandomOrder:true,ShowCounts:false,HideEmptyGroups:false};
   if(p.endsWith('/daily/status'))return {revision:state.revision};
   if(p.endsWith('/daily'))return {revision:state.revision,order:(state.revision==='one'?state.groups:[...state.groups].reverse()).map(g=>g.Id),palette:[{Bg:'linear-gradient(red,blue)',Shadow:'red'},{Bg:'linear-gradient(green,black)',Shadow:'green'}]};
   throw Error('unexpected '+p);
 }};
const wait = ms=>new Promise(r=>setTimeout(r,ms));
async function until(fn){for(let i=0;i<30;i++){if(fn())return;await wait(100)}throw Error('timed out')}
const row=()=>d.querySelector('.sc-row'), cards=()=>d.querySelectorAll('.sc-card');
(async()=>{
  w.eval(fs.readFileSync(__dirname+'/../Web/studio.js','utf8'));
  await wait(600);
  assert.equal(row(),null);assert.equal(state.calls,0);
  const slot = d.createElement('div');slot.className='verticalSection '+id+' hide section1';slot.dataset.page='2';slot.style.order='3';slot.innerHTML='<h2>Native HSS placeholder</h2><div class="itemsContainer"></div>';
  d.querySelector('.homeSectionsContainer').append(slot);
  await until(()=>cards().length===2);
  assert.equal(row().parentElement,slot);
  assert.equal(d.querySelectorAll('.sc-row').length,1);
  assert.equal(slot.style.order,'3');
  assert.equal(cards()[0].getAttribute('aria-label'),'Alpha');assert.equal(state.calls,1);
  assert.ok(slot.matches('.verticalSection.'+id+'[data-page]:has(> .sc-row:not([hidden]))'));
  slot.style.order='1';
  assert.equal(row().parentElement,slot);
  state.revision='two';w.dispatchEvent(new w.Event('focus'));
  await until(()=>row()?.dataset.scRevision==='two');
  assert.equal(cards()[0].getAttribute('aria-label'),'Beta');
  assert.equal(slot.style.order,'1');
  slot.innerHTML='<h2>Reloaded</h2><div class="itemsContainer"></div>';
  await until(()=>cards().length===2);
  assert.equal(d.querySelectorAll('.sc-row').length,1);
  w.location.hash='#/home?tab=2&jeTab=hidden-content';await until(()=>!row());
  w.location.hash='#/home';await until(()=>cards().length===2);
  state.groups=[];w.dispatchEvent(new w.Event('studio-collections-updated'));
  await until(()=>row()?.hidden===true);
  assert.ok(!slot.matches('.verticalSection.'+id+'[data-page]:has(> .sc-row:not([hidden]))'));
  slot.remove();await wait(500);assert.equal(row(),null);
  assert.deepEqual(errors,[]);
  console.log('PASS: absent HSS, HSS slot, one row, configured order, manual rotation, HSS rebuild, hidden-content, empty groups and section removal (jsdom)');
})().catch(e=>{console.error(e);process.exitCode=1}).finally(()=>w.close());
