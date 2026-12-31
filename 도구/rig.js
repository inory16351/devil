const {chromium}=require('playwright'),fs=require('fs');(async()=>{const D=__dirname+'/../이미지/주인공_부위/정면/',O=__dirname+'/리깅_출력/';fs.rmSync(O,{recursive:true,force:true});fs.mkdirSync(O,{recursive:true});
const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist']});const p=await b.newPage();p.on('pageerror',e=>console.log(e));await p.setContent(fs.readFileSync(__dirname+'/preview.html','utf8'));
const parts=[...Array(32).keys()].map(i=>'data:image/png;base64,'+fs.readFileSync(D+String(i).padStart(2,'0')+'.png').toString('base64'));
await p.evaluate(async s=>{window.P=await Promise.all(s.map(async u=>{const i=new Image();i.src=u;await i.decode();return i}))},parts);
const N=+process.argv[2]||30;for(let f=0;f<N;f++){const d=await p.evaluate(async([f,N])=>{
 const W=760,H=940,k=document.createElement('canvas');k.width=W;k.height=H;const g=k.getContext('2d');g.shadowColor='rgba(58,44,36,.95)';g.shadowBlur=3;const t=f/N,S=Math.sin,PI=Math.PI;
 const ease=(a,b,x)=>{x=Math.min(1,Math.max(0,(x-a)/(b-a)));return x*x*(3-2*x)};
 const pr=ease(.45,.52,t)*(1-ease(.72,.9,t)); const cr=(ease(.36,.44,t)-ease(.45,.5,t));
 const br=S(t*PI*4)*(1-pr),y=br*2+cr*10-pr*4,X=100;
 const im=(i,x,y,r=0,px=0,py=0)=>{g.save();g.translate(x,y);g.rotate(r);g.drawImage(P[i],-px,-py);g.restore()};
 g.translate(X,20);const lean=-.05*pr+.02*S(t*PI*4);
 const legs=()=>{im(15,222,478,.05+.10*pr,38,10);im(16,338,478,-.05-.14*pr,38,10);const a=.05+.10*pr,c=-.05-.14*pr;im(17,222-S(a)*215,478+215*Math.cos(a),0,55,20);im(18,338-S(c)*215,478+215*Math.cos(c),0,55,20)};
 let lamp;const arm=(side,u,fo,h,lampOn)=>{g.save();g.translate(280+side*66,316);g.rotate(u);
   g.save();g.translate(side*16,102);g.rotate(fo);
   g.save();g.translate(0,132);g.rotate(h);const hi=lampOn?10:9;
   if(lampOn){g.save();g.translate(0,92);const m=g.getTransform();const ang=Math.atan2(m.b,m.a);g.rotate(-ang+.10*S(t*PI*4+1)*(1-pr)+.5*pr*S(t*40)*(1-ease(.5,.75,t)));g.drawImage(P[20],-40,-14);const q=g.getTransform();lamp=[q.a*0+q.c*105+q.e,q.b*0+q.d*105+q.f];g.restore()}
   if(side>0){g.scale(1,1)}else if(!lampOn)g.scale(-1,1);g.drawImage(P[hi],-38,-8);
   if(lampOn){g.save();g.scale(.62,.62);g.drawImage(P[21],-37,-22);g.restore()}
   g.restore();g.drawImage(P[side<0?7:8],-63,-12);g.restore();
   g.drawImage(P[side<0?5:6],side<0?-61:-45,-16);g.restore()};
 im(14,280,400+y,0,140,0);legs();
 g.save();g.translate(280,600);g.rotate(lean);g.translate(-280,-600+y);
 const hd=.03*S(t*PI*4+.6)+.05*pr;const H1=fn=>{g.save();g.translate(280,285);g.rotate(hd);g.translate(-280,-285);fn();g.restore()};
 H1(()=>im(2,116,42));
 const sw=.03*S(t*PI*4+1.5)+.10*pr;
 im(11,265,372,sw,157,4);im(13,295,372,sw,5,4);im(12,280,365,sw*.4,128,0);
 arm(1,-.28-.35*pr,-.05-.4*pr,.1,false);
 H1(()=>{im(0,176,72)});
 g.drawImage(P[4],203,275);g.save();g.translate(262,335);g.scale(.72,.72);g.drawImage(P[19],0,0);g.restore();
 H1(()=>{const bl=(t>.2&&t<.25);const L=pr>.3?26:(bl?24:22),R=L+1;const ey=186;im(L,236-P[L].width/2,ey+(bl?14:0));im(R,324-P[R].width/2,ey+(bl?14:0));im(28,236-23,170+(pr>.3?4:0),pr*.28);im(29,324-23,170+(pr>.3?4:0),-pr*.05);
   im(pr>.3?31:30,280-14,238);im(1,119,42);g.save();g.translate(196,72);g.rotate(-.35+.06*S(t*PI*4+2)-.12*pr);g.scale(.72,.72);g.drawImage(P[3],-137,-66);g.restore()});
 arm(-1,.30-cr*.3+pr*.75,.08+cr*.5+pr*1.25,-.1,true);
 g.restore();
 window.flame=pr;const o=await draw(k.toDataURL(),lamp[0],lamp[1],1);return o},[f,N]);fs.writeFileSync(O+String(f).padStart(3,'0')+'.png',Buffer.from(d.split(',')[1],'base64'))}
await b.close()})()
