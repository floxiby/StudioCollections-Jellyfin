// Studio Collections prototype; group navigation concept adapted from ParticularFlix-JMSFusion (GPL-3.0).
(()=>{'use strict';if(window.__scLoaded)return;window.__scLoaded=true;
const el=(tag,text,cls)=>{const e=document.createElement(tag);if(text)e.textContent=text;if(cls)e.className=cls;return e};
const api=()=>window.ApiClient;const uid=()=>api().getCurrentUserId();const norm=s=>String(s||'').replaceAll('-','').toLowerCase();
const cache=new Map();let countObserver;const countQueue=[];let activeCounts=0;function drainCounts(){while(activeCounts<2&&countQueue.length){const job=countQueue.shift();if(!job.node.isConnected||job.who!==identity)continue;activeCounts++;job.run().finally(()=>{activeCounts--;drainCounts()});}}function observeCount(node,g){if(!countObserver)countObserver=new IntersectionObserver(entries=>{for(const e of entries)if(e.isIntersecting){countObserver.unobserve(e.target);const job=e.target.scCountJob;if(job){countQueue.push(job);drainCounts()}}},{rootMargin:'80px'});const who=identity;node.scCountJob={node,who,run:async()=>{try{const ids=[...new Set(g.studioIds.map(norm))].sort().join(',');const values=await Promise.all(['Movie','Series'].map(type=>cached('count:'+ids+':'+type,async()=>{const r=await request('Items',{UserId:uid(),Recursive:true,IncludeItemTypes:type,StudioIds:ids,Limit:1,EnableTotalRecordCount:true});const n=r.TotalRecordCount??r.totalRecordCount;if(!Number.isFinite(n))throw Error('Count unavailable');return n})));if(node.isConnected&&who===identity)node.textContent=values[0]+' film(s) · '+values[1]+' série(s)';}catch{if(node.isConnected&&who===identity)node.textContent='Compteurs indisponibles'}}};countObserver.observe(node)}function clearCounts(){countObserver?.disconnect();countQueue.length=0;}let settings={SectionTitle:'Studios',VideoDevices:'desktop'};let mediaRevision=Date.now();let identity='',timer,seq=0,retryAfter=0;
async function filterGroups(gs,showCounts,stillCurrent){const keep=gs.map(()=>true);let next=0;async function worker(){while(next<gs.length&&stillCurrent()){const i=next++,g=gs[i],ids=[...new Set(g.studioIds.map(norm))].sort().join(',');if(!ids)continue;try{if(showCounts){const values=await Promise.all(['Movie','Series'].map(type=>cached('count:'+ids+':'+type,async()=>{const r=await request('Items',{UserId:uid(),Recursive:true,IncludeItemTypes:type,StudioIds:ids,Limit:1,EnableTotalRecordCount:true});const n=r.TotalRecordCount??r.totalRecordCount;if(!Number.isInteger(n)||n<0)throw Error('Count unavailable');return n})));keep[i]=values.some(v=>v>0);}else{keep[i]=await cached('exists:'+ids,async()=>{const r=await request('Items',{UserId:uid(),Recursive:true,IncludeItemTypes:'Movie,Series',StudioIds:ids,Limit:1,EnableTotalRecordCount:false});const items=r.Items??r.items;if(!Array.isArray(items))throw Error('Items unavailable');return items.length>0;});}}catch{keep[i]=true;}}}await Promise.all([worker(),worker()]);return keep;}
async function request(path,params={},method='GET',body){const options={url:api().getUrl(path,params),type:method};if(method==='GET')options.dataType='json';if(body!==undefined){options.data=JSON.stringify(body);options.contentType='application/json';}return api().ajax(options);}

async function cached(key,fn){key=identity+':'+key;let c=cache.get(key);if(c&&Date.now()-c.t<60000)return c.p;let p=fn().catch(e=>{cache.delete(key);throw e});cache.set(key,{t:Date.now(),p});if(cache.size>100)cache.delete(cache.keys().next().value);return p}
function normalizeGroup(g){return {id:g.id??g.Id,name:g.name??g.Name??'',studioIds:g.studioIds??g.StudioIds??[],visible:g.visible??g.Visible??true,order:g.order??g.Order??0,logo:g.logo??g.Logo??'',video:g.video??g.Video??'',preset:g.Preset??g.preset??'',logoMode:g.LogoMode??g.logoMode??'',videoMode:g.VideoMode??g.videoMode??''};}
function media(g,k){const m=g[k+'Mode']||(g[k]?'url':'default');if(m==='none')return '';if(m==='url')return g[k];if(m==='local')return ApiClient.getUrl('StudioCollections/media/'+g.id+'/'+k,{v:mediaRevision});const p=g.preset;return p?ApiClient.getUrl('StudioCollections/preset/'+p+'/'+k):'';}
const groups=()=>cached('groups',async()=> (await request('StudioCollections/groups')).map(normalizeGroup));
const HSS_SECTION_ID = 'c73e497d-5362-4c43-9505-c63f1c1eaa02';
const HSS_SLOT = '.verticalSection.' + HSS_SECTION_ID + '[data-page]';
const css=el('style');css.textContent='.sc-row{padding:1em 4%;}.sc-grid{display:flex;gap:12px;overflow-x:auto;overflow-y:hidden;padding:8px;scrollbar-width:none;-ms-overflow-style:none;overscroll-behavior-x:contain}.sc-grid::-webkit-scrollbar{display:none}.sc-carousel{min-width:0}.sc-header{display:flex;align-items:center;justify-content:space-between;gap:12px;padding:0 8px}.sc-header h2{margin:0}.sc-navigation{display:flex;align-items:center;gap:10px;flex-shrink:0}.sc-navigation[hidden]{display:none!important}.sc-arrow{width:36px;height:36px;display:inline-flex;align-items:center;justify-content:center;border:0;padding:0;border-radius:50%;background:transparent;color:inherit;cursor:pointer;opacity:.9}.sc-arrow svg{width:30px;height:30px}.sc-arrow:focus-visible{outline:2px solid currentColor;outline-offset:1px}.sc-arrow[hidden]{visibility:hidden;pointer-events:none}.sc-arrow:hover:not([hidden]){background:rgba(160,160,160,.15);opacity:1}.sc-card{position:relative;flex:0 0 clamp(140px,20vw,225px);aspect-ratio:16/9;background:#25252b;color:white;border:1px solid #777;border-radius:12px;overflow:hidden;cursor:pointer}.sc-card{border-color:var(--sc-card-shadow,rgba(255,255,255,.25));box-shadow:0 3px 0 var(--sc-card-shadow,rgba(0,0,0,.3)),0 8px 18px rgba(0,0,0,.15);transition:box-shadow .25s ease,filter .25s ease}.sc-card:hover{box-shadow:0 4px 0 var(--sc-card-shadow,rgba(0,0,0,.3)),0 12px 24px rgba(0,0,0,.3);filter:brightness(1.13)}.sc-card img,.sc-card video{position:absolute;inset:0;width:100%;height:100%;object-fit:cover;background:transparent;transition:opacity .18s ease}.sc-card img{inset:12%;width:76%;height:76%;object-fit:contain}.sc-card video{object-fit:cover;z-index:2}.sc-card{display:flex;align-items:center;justify-content:center;text-align:center}.sc-tile{flex:0 0 clamp(140px,20vw,225px);min-width:0}.sc-tile .sc-card{width:100%;display:flex}.sc-count{font-size:.85em;text-align:center;padding:.35em 0;opacity:.85}.sc-card span[hidden]{display:none!important}';// HSS hides its native empty item result. Only this specific slot is unhidden,
 // and only while our real cards exist. Leave the slot and its CSS order intact.
css.textContent += `
${HSS_SLOT} { display: none !important; }
${HSS_SLOT}:has(> .sc-row:not([hidden])) { display: block !important; }
${HSS_SLOT} > :not(.sc-row) { display: none !important; }
${HSS_SLOT} > .sc-row[hidden] { display: none !important; }
`;
document.head.append(css);
// Adapted from ParticularFlix-JMSFusion studioGroupShim.js (GPL-3.0).
function groupIds(){if(!/^#\/list\?/i.test(location.hash))return [];const params=new URLSearchParams(location.hash.split('?')[1]);if(!/^[a-f0-9]{32}$/.test(norm(params.get('scGroup'))))return [];const ids=(params.get('studioId')||'').split(',').map(norm);return ids.length>1&&ids.every(x=>/^[a-f0-9]{32}$/.test(x))?ids:[];}
function rewriteStudioUrl(input){const ids=groupIds();if(!ids.length)return null;try{const u=new URL(typeof input==='string'?input:input.url||String(input),location.href);const server=new URL(api().serverAddress(),location.href);if(u.origin!==server.origin)return null;const original=u.href;const joined=ids.join(',');u.pathname=u.pathname.replace(/(\/Items\/|\/JellyfinEnhanced\/studio\/)([^/]+)(?=\/|$)/i,(all,prefix,value)=>decodeURIComponent(value).toLowerCase()===joined?prefix+ids[0]:all);if(/\/Items$/i.test(u.pathname)){for(const key of u.searchParams.keys())if(key.toLowerCase()==='studioids'&&norm(u.searchParams.get(key))===ids[0])u.searchParams.set(key,joined)}return u.href===original?null:u.href}catch{return null}}
const originalFetch=window.fetch;window.fetch=function(input,init){const fixed=(!init?.method||init.method.toUpperCase()==='GET')&&(!(input instanceof Request)||input.method==='GET')?rewriteStudioUrl(input):null;return originalFetch.call(this,fixed?(input instanceof Request?new Request(fixed,input):fixed):input,init)};const originalOpen=XMLHttpRequest.prototype.open;XMLHttpRequest.prototype.open=function(method,url,...rest){return originalOpen.call(this,method,(String(method).toUpperCase()==='GET'&&rewriteStudioUrl(url))||url,...rest)};
function browse(g){const ids=[...new Set(g.studioIds.map(norm))];if(!ids.length)return;const serverId=api().serverId?.()||api().getServerId?.();const params=new URLSearchParams({studioId:ids.join(','),scGroup:norm(g.id)});if(serverId)params.set('serverId',serverId);location.hash='#/list?'+params.toString();}
// Carousel controls match Jellyfin's edge chevrons while retaining touch/trackpad scrolling.
function carouselControls(grid,title){
  const wrap=el('div','','sc-carousel');
  const header=el('div','','sc-header');
  const heading=el('h2',title);
  const navigation=el('div','','sc-navigation');
  navigation.setAttribute('role','group');
  navigation.setAttribute('aria-label','Défilement des studios');
  const createArrow=direction=>{
    const left=direction<0;
    const b=el('button','','sc-arrow sc-arrow-'+(left?'left':'right'));
    b.type='button';
    b.setAttribute('aria-label',left?'Studios précédents':'Studios suivants');
    b.title=left?'Studios précédents':'Studios suivants';
    b.innerHTML=left?'<svg viewBox="0 0 24 24" aria-hidden="true"><path fill="currentColor" d="M15.41 7.41 14 6l-6 6 6 6 1.41-1.41L10.83 12z"/></svg>':'<svg viewBox="0 0 24 24" aria-hidden="true"><path fill="currentColor" d="M8.59 16.59 10 18l6-6-6-6-1.41 1.41L13.17 12z"/></svg>';
    b.onclick=()=>grid.scrollBy({left:direction*Math.max(160,grid.clientWidth*.8),behavior:'smooth'});
    return b;
  };
  const previous=createArrow(-1),next=createArrow(1);
  navigation.append(previous,next);
  header.append(heading,navigation);
  wrap.append(header,grid);
  const update=()=>{
    if(!wrap.isConnected)return;
    const max=Math.max(0,grid.scrollWidth-grid.clientWidth);
    navigation.hidden=max<2;
    previous.hidden=grid.scrollLeft<=2;
    next.hidden=grid.scrollLeft>=max-2;
  };
  grid.addEventListener('scroll',update,{passive:true});
  if(typeof ResizeObserver!=='undefined'){
    const observer=new ResizeObserver(update);
    observer.observe(grid);
    wrap.scDispose=()=>observer.disconnect();
  }else {
    window.addEventListener('resize',update,{passive:true});
    wrap.scDispose=()=>window.removeEventListener('resize',update);
  }
  requestAnimationFrame(update);
  return wrap;
}

function card(g){g={...g,logo:media(g,"logo"),video:media(g,"video")};const b=el('button','','sc-card');const label=el('span',g.name);b.append(label);b.title=g.name;b.setAttribute('aria-label',g.name);const palette={bg:g.autoBg,shadow:g.autoShadow};b.style.background=palette.bg||"#1c1c2e";b.style.setProperty("--sc-card-shadow",palette.shadow||"rgba(0,0,0,.3)");if(g.logo){const im=el('img');im.alt=g.name;im.loading='lazy';im.onload=()=>{label.hidden=true};im.onerror=()=>{im.remove();label.hidden=false};im.src=g.logo;b.append(im)}let v, warmTimer;const eligible=()=>settings.VideoDevices!=='none'&&(settings.VideoDevices==='all'||matchMedia('(pointer:fine)').matches)&&g.video&&matchMedia('(hover:hover) and (prefers-reduced-motion:no-preference)').matches;const stop=()=>{clearTimeout(warmTimer);if(v){v.pause();v.removeAttribute('src');v.load();v.remove();v=null}};b.onpointerenter=()=>{if(!eligible()||v)return;v=el('video');v.muted=true;v.playsInline=true;v.loop=true;v.preload='metadata';v.style.opacity='0';v.src=g.video;b.append(v);const current=v;warmTimer=setTimeout(()=>{if(v!==current||!b.isConnected)return;v.play().then(()=>{if(v===current)v.style.opacity='1'}).catch(()=>{if(v===current)stop()})},settings.HoverDelayMs)};b.scStop=stop;b.onpointerleave=stop;b.onclick=()=>{stop();browse(g)};return b}
// Keep native item metadata intact; customize only the visible list heading.
let titleState=null;
function restoreTitle(){if(!titleState)return;for(const [node,old,applied] of titleState.nodes){if(node.isConnected&&node.textContent===applied)node.textContent=old;}if(document.title===titleState.applied)document.title=titleState.original;titleState=null;}
async function groupTitle(hash){if(!/^#\/list\?/i.test(hash))return;const p=new URLSearchParams(hash.split('?')[1]);if(!/^[a-f0-9]{32}$/.test(norm(p.get('scGroup'))))return;const ids=(p.get('studioId')||'').split(',').map(norm);if(!ids.length||!ids.every(x=>/^[a-f0-9]{32}$/.test(x)))return;const gs=await groups();if(location.hash!==hash)return;const same=g=>{const a=[...new Set(g.studioIds.map(norm))].sort(),b=[...new Set(ids)].sort();return a.join(',')===b.join(',')};const matches=gs.filter(same);const g=matches.find(x=>norm(x.id)===norm(p.get('scGroup')))||(matches.length===1?matches[0]:null);if(!g)return;const item=await cached('studio-title:'+ids[0],()=>request('Items/'+ids[0],{UserId:uid()}));if(location.hash!==hash)return;const native=item.Name??item.name;if(!native)return;if(!titleState)titleState={original:document.title,applied:g.name,nodes:[]};for(const node of document.querySelectorAll('.pageTitle,.headerTitle,.headerTitleText,.listPage h1,.listPage h2,#listPage h1,#listPage h2,header h1,header h2')){if(!node.getClientRects().length||node.textContent.trim()!==native||node.children.length)continue;titleState.nodes.push([node,node.textContent,g.name]);node.textContent=g.name;}if(document.title!==g.name)document.title=g.name;}
// Only render on the native home page. Jellyfin Enhanced uses #/home?jeTab=... for other pages.
function isNativeHome(hash){
  if(!/^#\/?(?:home(?:[?/]|$)|$)/i.test(hash))return false;
  const query=hash.includes('?')?hash.slice(hash.indexOf('?')+1):'';
  const params=new URLSearchParams(query);
  return !params.has('jeTab');
}
// HSS is mandatory. Never create an independent home section or move the slot.
let mountedRow = null;

function findHssSlot() {
  const homes = document.querySelectorAll('#indexPage:not(.hide),#homePage:not(.hide),.homePage:not(.hide)');
  for (const home of homes) {
    if (!home.getClientRects().length) continue;
    for (const slot of home.querySelectorAll(HSS_SLOT)) {
      // The slot itself is deliberately hidden until mounted; check its parent instead.
      const container = slot.closest('.homeSectionsContainer');
      if (container?.getClientRects().length) return slot;
    }
  }
  return null;
}

function disposeRow(row) {
  if (!row) return;
  row.querySelectorAll('.sc-card').forEach(card => card.scStop?.());
  row.querySelectorAll('.sc-carousel').forEach(carousel => carousel.scDispose?.());
  row.remove();
}

function removeStudioHomeRows() {
  clearCounts();
  const rows = new Set(document.querySelectorAll('.sc-row'));
  if (mountedRow) rows.add(mountedRow);
  rows.forEach(disposeRow);
  mountedRow = null;
}

function currentIdentity() {
  return api()?.accessToken?.() && api()?.getCurrentUserId?.()
    ? uid() + ':' + api().serverAddress() : '';
}

async function render() {
  const who = currentIdentity();
  if (!who) {
    removeStudioHomeRows();
    cache.clear();
    identity = '';
    return;
  }

  if (who !== identity) {
    identity = who;
    cache.clear();
    removeStudioHomeRows();
  }

  const n = ++seq;
  const hash = location.hash;
  if (!isNativeHome(hash)) {
    removeStudioHomeRows();
    if (/^#\/list\?/i.test(hash)) await groupTitle(hash);
    return;
  }

  const slot = findHssSlot();
  if (!slot) {
    // When the user disables the section or HSS is absent, do nothing.
    removeStudioHomeRows();
    return;
  }

  if (mountedRow?.isConnected && mountedRow.parentElement === slot) return;
  removeStudioHomeRows();

  const stillCurrent = () => n === seq && hash === location.hash
    && isNativeHome(location.hash) && who === currentIdentity()
    && slot.isConnected && findHssSlot() === slot;

  const daily = await request('StudioCollections/home');
  const st = daily.settings ?? daily.Settings;
  const ordered = (daily.groups ?? daily.Groups ?? []).map(normalizeGroup);
  if (!stillCurrent()) return;

  settings = {
    SectionTitle: st.SectionTitle ?? st.sectionTitle ?? 'Studios',
    VideoDevices: st.VideoDevices ?? st.videoDevices ?? 'desktop',
    HoverDelayMs: Math.max(0, Math.min(5000, st.HoverDelayMs ?? st.hoverDelayMs ?? 180)),
    ShowCounts: st.ShowCounts ?? st.showCounts ?? false,
    HideEmptyGroups: st.HideEmptyGroups ?? st.hideEmptyGroups ?? false,
    RandomOrder: st.RandomOrder ?? st.randomOrder ?? false
  };

  let visible = ordered;
  if (settings.HideEmptyGroups) {
    const keep = await filterGroups(ordered, settings.ShowCounts, stillCurrent);
    if (!stillCurrent()) return;
    visible = ordered.filter((g, i) => keep[i]);
  }

  const row = el('section', '', 'sc-row');
  row.dataset.scRevision = daily.revision ?? daily.Revision ?? '';
  row.hidden = visible.length === 0;
  const grid = el('div', '', 'sc-grid');
  row.append(carouselControls(grid, settings.SectionTitle));

  for (const [i, entry] of visible.entries()) {
    const color = (daily.palette ?? daily.Palette ?? [])[i] ?? {};
    const g = { ...entry, autoBg: color.bg ?? color.Bg, autoShadow: color.shadow ?? color.Shadow };
    if (!settings.ShowCounts) {
      grid.append(card(g));
    } else {
      const tile = el('div', '', 'sc-tile');
      const count = el('div', 'Chargement…', 'sc-count');
      tile.append(card(g), count);
      grid.append(tile);
      observeCount(count, g);
    }
  }

  if (!stillCurrent()) {
    clearCounts();
    disposeRow(row);
    return;
  }

  // Never prepend or recreate the HSS slot; HSS owns its placement.
  slot.append(row);
  mountedRow = row;
}
// A revision changes on every task execution, even on the same calendar day.
let checkingRotation=false;
async function checkRotation(){
  if(checkingRotation||document.hidden||!isNativeHome(location.hash)||!api()?.accessToken?.()||!uid())return;
  const row=mountedRow;
  if(!row)return;
  const who=uid()+':'+api().serverAddress();
  checkingRotation=true;
  try{
    const status=await request('StudioCollections/daily/status');
    const next=status.revision??status.Revision;
    if(next&&row.isConnected&&who===identity&&who===uid()+':'+api().serverAddress()&&isNativeHome(location.hash)&&next!==row.dataset.scRevision){
      cache.delete(identity+':groups');seq++;retryAfter=0;removeStudioHomeRows();schedule();
    }
  }catch(e){console.debug('Studio Collections daily status unavailable',e)}
  finally{checkingRotation=false}
}
setInterval(checkRotation,30000);
document.addEventListener('visibilitychange',checkRotation);
window.addEventListener('focus',checkRotation);
let rendering = false, pending = false;
function schedule() {
  if (rendering) { pending = true; return; }
  if (timer != null) return;
  timer = setTimeout(async () => {
    timer = null;
    if (Date.now() < retryAfter) return;
    rendering = true;
    try {
      await render();
    } catch (e) {
      retryAfter = Date.now() + 15000;
      console.warn('Studio Collections', e);
      setTimeout(schedule, 15000);
    } finally {
      rendering = false;
      if (pending) { pending = false; schedule(); }
    }
  }, 300);
}

window.addEventListener('studio-collections-updated', () => {
  mediaRevision = Date.now();
  cache.clear();
  retryAfter = 0;
  seq++;
  removeStudioHomeRows();
  schedule();
});
window.addEventListener('hashchange', () => {
  seq++;
  restoreTitle();
  retryAfter = 0;
  removeStudioHomeRows();
  schedule();
});
new MutationObserver(records => {
  if (currentIdentity() !== identity) { schedule(); return; }
  if (isNativeHome(location.hash)) {
    if (mountedRow) {
      if (!mountedRow.isConnected) { schedule(); return; }
      const slotChanged = records.some(record => [...record.addedNodes, ...record.removedNodes]
        .some(node => node.nodeType === 1 && (node.matches?.(HSS_SLOT) || node.querySelector?.(HSS_SLOT))));
      if (slotChanged) schedule();
      return;
    }
    if (findHssSlot()) schedule();
    return;
  }
  if (!/^#\/list\?/i.test(location.hash)) return;
  if (!groupIds().length && !new URLSearchParams(location.hash.split('?')[1]).has('scGroup')) return;
  if (records.some(record => [...record.addedNodes, ...record.removedNodes]
      .some(node => node.nodeType === 1))) schedule();
}).observe(document.body, { childList: true, subtree: true });
schedule();
})();
