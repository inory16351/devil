const {chromium}=require('playwright'),fs=require('fs');(async()=>{const D=__dirname+'/',[,,out,n,seq,off,skip,rgn]=process.argv;fs.rmSync(D+out,{recursive:true,force:true});fs.mkdirSync(D+out);
const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist']});const p=await b.newPage();p.on('pageerror',e=>console.log('ERR',e.message));
await p.addInitScript(s=>{window.MANUAL=1;window.RGN=s[0];window.DMN=s[1]},[+rgn||0,+process.argv[8]||0]);await p.goto('file://'+D+'play.html');
await p.evaluate(async([s,off])=>{await ready;auto=s.split('');N=window.NF||3;region(window.RGN||0);if(+off)all.click()},[seq,off]);
if(+skip)await p.evaluate(k=>{for(let i=0;i<k;i++)tick()},+skip);for(let i=0;i<+n;i++){const[d,l]=await p.evaluate(()=>{tick();render();return[shot(),[P.st,P.t.toFixed(1),P.dir,foes.map(f=>f.st+f.t.toFixed(0)),freeze,imp,JSON.stringify(cnt)].join(' ')]});fs.writeFileSync(D+out+'/'+String(i).padStart(4,'0')+'.jpg',Buffer.from(d.split(',')[1],'base64'));fs.appendFileSync(D+out+'/log.txt',i+' '+l+'\n')}
console.log(JSON.stringify(await p.evaluate(()=>cnt)));await b.close()})()
