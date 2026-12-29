// WizWorld local release smoke tests. Node 22+, installed Edge, no test dependencies.
// node new/browser-test.mjs status
// node new/browser-test.mjs door book    (or outside, path, cavern, seal, watcher ...)
// All play tests use an isolated, silent browser and leave the player's save alone.
import fs from 'node:fs';
import path from 'node:path';
import {pathToFileURL} from 'node:url';
import {spawn} from 'node:child_process';
import {setTimeout as wait} from 'node:timers/promises';

const [place = 'status', test = 'view', duration = '40'] = process.argv.slice(2);
const places = ['outside','glass','wall','gold','path','cavern','seal','end','chapter2','cave','bridge','door','watcher','intro','live','status','showcase','encounter','flight'];
const artwork = ['showcase','encounter','flight'].includes(place);
if (!places.includes(place) || !['book','view','cast','auto','film','walk'].includes(test))
    throw Error('Unknown smoke test');
const origin = port => 'http://localhost:' + port + '/';
async function sizes(port) {
    const result = {port};
    for (const url of ['', 'Build/Web.data.unityweb','Build/Web.wasm.unityweb','Build/Web.framework.js.unityweb']) {
        const r = await fetch(origin(port) + url, {method:'HEAD',signal:AbortSignal.timeout(5000)});
        if (!r.ok) throw Error(url + ' HTTP ' + r.status);
        result[url.split('.')[1] || 'html'] = Number(r.headers.get('content-length'));
    }
    console.log(new Date().toLocaleTimeString(), result);
    return result;
}
if (place === 'status') {
    await Promise.all([8130,8131].map(sizes));
    await wait(400);
    process.exit(0);
}
const port = place === 'live' ? 8130 : 8131;
let build = artwork? null : await sizes(port);
if(port===8131&&build && process.argv[5]==='wait') {
    for(let i=0;i<80&&build.html===6385;i++) {
        await wait(15000);
        try {build=await sizes(port);} catch { console.log('Waiting for staging page'); }
    }
    await wait(10000);
    const confirmed=await sizes(port);
    if(build.data!==confirmed.data||build.wasm!==confirmed.wasm) throw Error('Package still changing');
}
if (build && (build.data < 100000000 || build.wasm < 1000000 || build.html === 6385))
    throw Error('Staging is still being assembled');
const url = origin(port) + (['live','intro'].includes(place) ? '' : '#go=' + place + (test === 'auto' ? '&auto=1' : ''));
const root = path.join(import.meta.dirname,'qa');
const dir = path.join(root, place+'-'+test+'-'+Date.now());
fs.mkdirSync(dir,{recursive:true});
console.log(dir);
const exe = [process.env['ProgramFiles(x86)'],process.env.ProgramFiles]
    .filter(Boolean).map(d=>path.join(d,'Microsoft','Edge','Application','msedge.exe')).find(f=>fs.existsSync(f));
if (!exe) throw Error('Edge is not installed');
const profile = fs.mkdtempSync(path.join(root,'test-profile-'));
const browser = spawn(exe, ['--user-data-dir='+profile,'--headless=new','--no-first-run','--no-default-browser-check',
    '--disable-background-networking','--disable-sync','--disable-extensions','--disable-background-mode','--remote-debugging-address=127.0.0.1',
    '--remote-debugging-port=0','--mute-audio','--window-size=1280,720','--enable-gpu','--disable-background-timer-throttling',
    '--disable-renderer-backgrounding','--hide-scrollbars','about:blank'], {windowsHide:true,stdio:['ignore','ignore','pipe']});
let socket, session, seq = 0, start = Date.now(), engine = false, last = 0;
const pending = new Map(), events = [];
const seconds = () => ((Date.now()-start)/1000).toFixed(1);
const log = s => {
    const line = seconds()+' '+s.replace(/\s+/g,' ').slice(0,480);
    if (events.length < 2500) { events.push(line); fs.appendFileSync(path.join(dir,'run.txt'),line+'\n'); }
    if (/^test |^frames /i.test(s) || (/initializ|exception|error|crash|failed|pilot|world|GPU|screen/i.test(s) && last++ < 36)) console.log(line);
};
function call(method,params={},target=session) {
    return new Promise((resolve,reject)=>{
        const id=++seq;
        const timeout=setTimeout(()=>{pending.delete(id);reject(Error('Timeout '+method))},180000);
        pending.set(id, msg=>{clearTimeout(timeout); if(msg.error) reject(Error(method+' '+msg.error.message)); else resolve(msg.result);});
        socket.send(JSON.stringify({id,method,params,sessionId:target}));
    });
}
function receive({data}) {
    const {id, method,params:p,...response} = JSON.parse(data);
    if (id) {pending.get(id)?.(response);pending.delete(id);return}
    if (method==='Runtime.consoleAPICalled') {
        const text=p.args.map(a=>a.value??a.description??'').join(' ');
        if (/UnloadTime:|Loading scene|Loaded scene|Unload time|\[Pilot\]/i.test(text)) engine=true;
        log(p.type+' '+text);
    } else if (method==='Runtime.exceptionThrown') log('Exception '+(p.exceptionDetails.exception?.description || p.exceptionDetails.text));
    else if(method==='Log.entryAdded') log(p.entry.level+' '+p.entry.text);
    else if(method==='Inspector.targetCrashed') log('Renderer crash');
    else if(method==='Network.responseReceived' && p.response.status>=400) log('HTTP error '+p.response.status+' '+p.response.url.split('?')[0]);
}
const evaluate = async expression => (await call('Runtime.evaluate',{expression,returnByValue:true})).result.value;
async function shot(name) {
    const {data} = await call('Page.captureScreenshot',{format:'jpeg',quality:84});
    fs.writeFileSync(path.join(dir,name+'.jpg'),Buffer.from(data,'base64'));
    console.log(seconds(),name);
}
async function click(x=640,y=360,button='left',ms=130) {
    const mouse = (type,buttons) => call('Input.dispatchMouseEvent',{type,x,y,button,buttons,clickCount:1});
    await call('Input.dispatchMouseEvent',{type:'mouseMoved',x,y});
    await mouse('mousePressed',button==='left'?1:2); await wait(ms); await mouse('mouseReleased',0);
}
async function key(code,ms=155) {
    const k=code.replace(/^(Key|Digit)/,'');
    const v=({Enter:13,Escape:27,ArrowLeft:37,ArrowRight:39,ArrowDown:40,Tab:9})[k]||k.charCodeAt(0);
    const p={code,key:k.length===1?k.toLowerCase():k,windowsVirtualKeyCode:v};
    await call('Input.dispatchKeyEvent',{...p,type:'rawKeyDown'}); await wait(ms);
    await call('Input.dispatchKeyEvent',{...p,type:'keyUp'});
}
async function frames(label,cast) {
    await evaluate('window.qaFrames=[];window.qaActive=true;requestAnimationFrame(function f(t){qaFrames.push(t);if(qaActive)requestAnimationFrame(f)})');
    if(cast) await click();
    await wait(3000);
    const a=await evaluate('qaActive=false;qaFrames');
    const d=a.slice(1).map((v,i)=>v-a[i]).sort((a,b)=>a-b);
    const p=x=>Math.round(d[Math.floor((d.length-1)*x)]||0);
    log('frames '+label+' count '+d.length+' median '+p(.5)+'ms p95 '+p(.95)+'ms max '+p(1)+'ms');
    fs.writeFileSync(path.join(dir,label+'.json'),JSON.stringify(a));
}
async function exercise() {
    const stop = Math.min(205,Math.max(5,Number(duration)));
    const startTime=Date.now();
    let clicked=false,ready=false,at97=0;
    for(let i=0;i<110;i++) {
        await wait(1800);
        const state=await evaluate(`(()=>{const c=document.querySelector('canvas');return {title:document.title,text:document.body.innerText.slice(0,350),canvas:c&&[c.width,c.height,c.clientWidth,c.clientHeight],locked:!!document.pointerLockElement}})()`);
        if(i===0||i%6===0) log('test '+JSON.stringify(state));
        if(i===0) await shot('00-start');
        if(!clicked && /play|start|begin|enter|click/i.test(state.text)) {
            const pos=await evaluate(`[...document.querySelectorAll('button,a,[role=button]')].filter(b=>!b.disabled&&b.offsetWidth&&/play|start|begin|enter/i.test(b.innerText)).map(b=>{const r=b.getBoundingClientRect();return [r.x+r.width/2,r.y+r.height/2]})[0]`);
            if(pos) {await click(...pos); clicked=true;log('test clicked start');}
        }
        if(!clicked&&i===3 && state.text && !/loading|%/i.test(state.text)) {await click();clicked=true;}
        const visible=await evaluate(`document.elementFromPoint(innerWidth/2,innerHeight/2)?.tagName==='CANVAS'`);
        at97 = /ready 97%/i.test(state.text) ? at97+1 : 0;
        if(state.canvas?.[0]>400 && (visible || state.locked || at97>=5 || !/getting ready|loading|\d+%|first start|first time/i.test(state.text))
           && (engine||!state.text.trim()) && Date.now()-startTime>15000) {
            ready=true;break;
        }
        if(i===10||i===23||i===40||i===65||i===90)await shot('load-'+i);
    }
    await shot('01-engine');
    if(!ready) throw Error('No scene detected within loading deadline');
    if(test==='book'||test==='cast'||test==='walk') {
        await wait(7000);await shot('02-game');
        if(!await evaluate('!!document.pointerLockElement')) {await click();await wait(1400);}
        log('test pointer capture '+await evaluate('!!document.pointerLockElement'));
        if(test==='book') {
            await key('Digit1');
            for(const [code,name] of [['KeyT','03-book'],['ArrowRight','04-next'],['ArrowRight','05-locked'],['Enter','06-refusal'],['ArrowLeft','07-back'],['Enter','08-chosen'],['KeyT','09-reopen']]) {
                await key(code);await wait(750);await shot(name);
            }
            await click(370,245);await wait(650);await shot('10-mouse');
            await click(843,548);await wait(900);await shot('11-resume');
            log('test pointer capture after book '+await evaluate('!!document.pointerLockElement'));
            await key('Digit4');await wait(400);await shot('12-refused');
            if(!await evaluate('!!document.pointerLockElement')) {await click(); await wait(900);}
            await key('Digit2');
            await wait(1200);await shot('13-selected');
            await frames('baseline',false);
            for(let i=1;i<=3;i++)await frames('cast-'+i,true);
            await shot('14-after');
        } else if(test==='cast') {
            await key('Digit1');
            await frames('baseline',false);
            await call('Input.dispatchMouseEvent',{type:'mousePressed',x:640,y:360,button:'right',buttons:2,clickCount:1});
            await wait(900);
            await shot('aim');
            await call('Input.dispatchMouseEvent',{type:'mousePressed',x:640,y:360,button:'left',buttons:3,clickCount:1});
            await wait(165);
            await call('Input.dispatchMouseEvent',{type:'mouseReleased',x:640,y:360,button:'left',buttons:2,clickCount:1});
            await wait(370);await shot('cast');
            await call('Input.dispatchMouseEvent',{type:'mouseReleased',x:640,y:360,button:'right',buttons:0,clickCount:1});
            for(let i=1;i<=3;i++)await frames('cast-'+i,true);
            await shot('03-after');
        } else {await key('KeyW',2600);await shot('03-moved');}
    } else {
        const t=Date.now();
        for(let i=0;Date.now()-t<stop*1000;i++) {
            await wait(test==='film'?2600:4400);
            await shot('scene-'+String(i).padStart(2,'0'));
        }
    }
}
try {
    browser.stderr.resume();
    let endpoint;
    for (let i=0;i<150;i++) {
        const active = path.join(profile,'DevToolsActivePort');
        if(fs.existsSync(active)) {
            const [number,route] = fs.readFileSync(active,'utf8').split(/\r?\n/);
            if(/^\d+$/.test(number) && /^\/devtools\/browser\/[a-f0-9-]+$/i.test(route)) {
                endpoint = 'ws://127.0.0.1:'+number+route;
                break;
            }
        }
        await wait(200);
    }
    if(!endpoint) throw Error('No test browser endpoint');
    socket=new WebSocket(endpoint);
    await new Promise((resolve,reject)=>{socket.onopen=resolve;socket.onerror=reject;});
    socket.onmessage=receive;
    const {targetId}=await call('Target.createTarget',{url:'about:blank'});
    ({sessionId:session}=await call('Target.attachToTarget',{targetId,flatten:true}));
    for(const domain of ['Page','Runtime','Log','Network']) await call(domain+'.enable');
    await call('Emulation.setDeviceMetricsOverride',{width:1280,height:720,deviceScaleFactor:1,mobile:false});
    await call('Page.bringToFront');
    if(artwork) {
        await call('Page.navigate',{url:pathToFileURL(path.join(import.meta.dirname,place,'index.html')).href});
        for (const [width,height] of [[1440,810],[390,844]]) {
            await call('Emulation.setDeviceMetricsOverride',{width,height,deviceScaleFactor:1,mobile:false});
            await wait(700);
            const ok=await evaluate('document.images[0].naturalWidth>0 && document.body.scrollWidth<=innerWidth');
            if(!ok)throw Error('Missing cover or horizontal overflow at '+width);
            await shot('layout-'+width);
            if(place!=='showcase') fs.copyFileSync(path.join(dir,'layout-'+width+'.jpg'),path.join(import.meta.dirname,place,width>400?'preview.jpg':'mobile.jpg'));
        }
        await call('Emulation.setDeviceMetricsOverride',{width:2560,height:1440,deviceScaleFactor:1,mobile:false});
        await evaluate(`document.body.replaceChildren(document.images[0]); document.body.style='margin:0;display:block;background:#fff'`);
        await wait(700);
        const cover=await call('Page.captureScreenshot',{format:'png'});
        fs.writeFileSync(path.join(import.meta.dirname,place,'cover.png'),Buffer.from(cover.data,'base64'));
        await call('Emulation.setDeviceMetricsOverride',{width:850,height:400,deviceScaleFactor:1,mobile:false});
        await evaluate(`document.body.style.background='#16282b';document.images[0].src='kanan-opening.svg'`);
        await wait(500);
        await shot('mark');
    } else {
        await call('Page.navigate',{url});
        await exercise();
    }
} finally {
    if(socket?.readyState===1) {session=undefined;await call('Browser.close').catch(()=>{});socket.close();}
    for(let i=0;i<60&&browser.exitCode===null;i++)await wait(200);
    await wait(1800);
    if(browser.exitCode!==null && path.dirname(profile)===root && path.basename(profile).startsWith('test-profile-')) {
        try {fs.rmSync(profile,{recursive:true,maxRetries:3});} catch {console.log('Test profile retained in qa');}
    }
}
