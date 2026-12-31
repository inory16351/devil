const {chromium}=require('playwright'),fs=require('fs'),path=require('path');(async()=>{const D=__dirname+'/',O=D+'리깅_출력/';fs.rmSync(O,{recursive:true,force:true});fs.mkdirSync(O);
const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist']});const p=await b.newPage();p.on('pageerror',e=>console.log(e));p.on('console',m=>console.log(m.text()));
await p.setContent(fs.readFileSync(fs.existsSync(D+'preview.html')?D+'preview.html':D+'../shader/preview.html','utf8'));
const names=['legL','legR','head','head_blink','dress','armR','handR','cuffR','armL','lamp','handL','cordL','cuffL'];const src={};for(const n of names)src[n]='data:image/png;base64,'+fs.readFileSync(D+'리깅_부위/'+n+'.png').toString('base64');
await p.evaluate(async src=>{
 window.W=820;window.H=1050;const OX=170,OY=22,TW=560,TH=1024;const k=document.createElement('canvas');k.width=W;k.height=H;window.K=k;
 const g=k.getContext('webgl',{alpha:true,premultipliedAlpha:true,antialias:true,preserveDrawingBuffer:true});const pr=g.createProgram();
 for(const[t,s]of[[g.VERTEX_SHADER,`attribute vec4 a;varying vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/${W/2}.-1.,1.-a.y/${H/2}.,0,1);}`],[g.FRAGMENT_SHADER,'precision mediump float;varying vec2 v;uniform sampler2D t;void main(){vec4 c=texture2D(t,v);gl_FragColor=vec4(c.rgb*c.a,c.a);}']]){const x=g.createShader(t);g.shaderSource(x,s);g.compileShader(x);if(!g.getShaderParameter(x,g.COMPILE_STATUS))console.log(g.getShaderInfoLog(x));g.attachShader(pr,x)}
 g.linkProgram(pr);g.useProgram(pr);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);g.viewport(0,0,W,H);const T={};
 for(const n in src){const i=new Image();i.src=src[n];await i.decode();T[n]=g.createTexture();g.bindTexture(g.TEXTURE_2D,T[n]);g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,i);for(const q of[g.TEXTURE_WRAP_S,g.TEXTURE_WRAP_T])g.texParameteri(g.TEXTURE_2D,q,g.CLAMP_TO_EDGE);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR)}
 const buf=g.createBuffer();g.bindBuffer(g.ARRAY_BUFFER,buf);g.enableVertexAttribArray(0);g.vertexAttribPointer(0,4,g.FLOAT,false,0,0);
 const S=Math.sin,ss=(a,b,x)=>{x=Math.min(1,Math.max(0,(x-a)/(b-a)));return x*x*(3-2*x)};
 const rot=(q,c,r)=>{const dx=q[0]-c[0],dy=q[1]-c[1],C=Math.cos(r),s=S(r);return[c[0]+dx*C-dy*s,c[1]+dx*s+dy*C]};
 const mesh=(n,f)=>{const st=10,v=[];const P=(x,y)=>{const q=f([x,y]);return[q[0]+OX,q[1]+OY,x/TW,y/TH]};for(let y=0;y<TH;y+=st)for(let x=0;x<TW;x+=st){const X=Math.min(TW,x+st),Y=Math.min(TH,y+st),A=P(x,y),B=P(X,y),C=P(x,Y),D=P(X,Y);v.push(...A,...B,...C,...B,...D,...C)}
  g.bindTexture(g.TEXTURE_2D,T[n]);g.bufferData(g.ARRAY_BUFFER,new Float32Array(v),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,v.length/4)};
 // t: 0~1 한 바퀴. 자세 값은 pose(t)에서 정한다
 window.frame=t=>{const w=2*Math.PI*t;
  // 패링: 웅크림 -> 빠르게 들어올림 -> 살짝 되튐 -> 천천히 복귀
  const cr=ss(.40,.49,t)-ss(.49,.535,t);const up=ss(.49,.545,t)*(1-ss(.70,.88,t));const lag=(d)=>ss(.49+d,.56+d,t)*(1-ss(.70+d,.90+d,t));
  const kick=up*Math.exp(-Math.max(0,t-.545)*22)*S((t-.545)*70)*(t>.545?1:0);
  const idle=1-up,br=S(w*2);window.flame=up*(.75+.25*S(t*90))+0;
  const root=[320,975],lean=-.035*cr+.055*up+kick*.02;const dy=br*1.6*idle+cr*16-up*5;
  const body=q=>{let[x,y]=q;const h=Math.min(1,Math.max(0,(870-y)/520));y+=dy*Math.min(1,Math.max(0,(960-y)/140));x+=(x-320)*.012*br*idle*ss(700,450,y);const r=lean*ss(960,700,q[1]);return rot([x,y],root,r)};
  const leg=side=>q=>{const wt=ss(960,860,q[1]);const sp=(up*13+cr*5)*side;return body([q[0]+sp*(1-wt*.6),q[1]])};
  const hd=-.02*S(w*2-.7)*idle-.05*cr+.035*up-kick*.04;
  const head=q=>{const c=[326,322];const d=Math.hypot(q[0]-322,q[1]-190);const tip=ss(95,200,d);const sw=.045*S(w*2-1.6)*idle-.10*lag(.02)+.09*lag(.09)-.06*cr;return body(rot(rot(q,[322,190],sw*tip),c,hd))};
  const dress=q=>{const k=ss(470,860,q[1]);const wave=S(w*2-1.2-q[1]*.006+q[0]*.004)*5*idle;const fl=(-20*lag(.0)+27*lag(.07))*k;const wid=(q[0]-320)*k*(.05*cr+.09*lag(.03));return body([q[0]+wave*k*k+fl+wid,q[1]-Math.abs(q[0]-320)*.05*k*lag(.03)])};
  const arm=(s,q0,part)=>{const L=s<0;const sh=L?[252,378]:[396,378],el=L?[188,470]:[440,470],wr=L?[154,528]:[460,532];
   const a=L?(.03*S(w*2-.5)*idle-.16*cr+.72*up+kick*.08):(-.03*S(w*2-.5)*idle+.10*cr-.30*lag(.015));
   const e=L?(.03*S(w*2-1)*idle+.34*cr+1.02*up+kick*.10):(-.03*S(w*2-1)*idle-.18*cr-.36*lag(.03));
   const h=L?(-.25*up+.1*cr):(-.05*S(w*2-1.4)*idle-.3*lag(.05));
   let q=q0;const ax=[wr[0]-sh[0],wr[1]-sh[1]],n=Math.hypot(...ax),al=(q[0]-el[0])*ax[0]/n+(q[1]-el[1])*ax[1]/n;
   if(part>=2)q=rot(q,wr,h);const we=part>=1?1:ss(-42,42,al);q=rot(q,el,e*we);const ws=part>=1?1:ss(-108,-60,al);q=rot(q,sh,a*(.35+.65*ws));return body(q)};
  // 등불은 손에 매달려 늘 아래로 처진다
  const piv=[105,612],lamp=q=>{const P=arm(-1,piv,2);const sw=.07*S(w*2-1.8)*idle+.95*up*Math.exp(-Math.max(0,t-.53)*13)*Math.cos((t-.53)*48)-.12*cr;const r=rot(q,piv,sw);return[P[0]+r[0]-piv[0],P[1]+r[1]-piv[1]]};
  g.clearColor(0,0,0,0);g.clear(g.COLOR_BUFFER_BIT);
  mesh('legL',leg(-1));mesh('legR',leg(1));mesh((t>.20&&t<.235)?'head_blink':'head',head);
  mesh('dress',dress);
  mesh('handR',q=>arm(1,q,2));mesh('armR',q=>arm(1,q,0));mesh('cuffR',q=>arm(1,q,1));
  mesh('lamp',lamp);mesh('handL',q=>arm(-1,q,2));mesh('armL',q=>arm(-1,q,0));mesh('cordL',q=>arm(-1,q,2));mesh('cuffL',q=>arm(-1,q,1));
  const l=lamp([104,718]);return[l[0]+OX,l[1]+OY]}},src);
const N=+process.argv[2]||48,only=process.argv[3];for(let f=0;f<N;f++){if(only&&!only.split(',').includes(String(f)))continue;const[d,raw]=await p.evaluate(async t=>{const l=window.frame(t);const r=K.toDataURL();return[await draw(r,l[0],l[1],1),r]},f/N);fs.writeFileSync(O+String(f).padStart(3,'0')+'.png',Buffer.from(d.split(',')[1],'base64'))}
await b.close()})()
