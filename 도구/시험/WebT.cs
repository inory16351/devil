using System; using System.Linq; using System.Collections.Generic; using Pact;
static class WebT { public static void Run(Words W){ var r=new Random(3); int bad=0; void Bad(string s){ if(bad++<20)Console.WriteLine("문제 "+s); }
 var sum=new int[12]; foreach(var n in HeroWeb.All)foreach(int s in n.Stats)sum[s]++; for(int s=0;s<12;s++)if(sum[s]!=HeroWeb.Top(s))Bad($"합 {s} {sum[s]}≠{HeroWeb.Top(s)}");
 foreach(var A in new[]{HeroWeb.All,DemonWeb.All})for(int i=0;i<A.Length;i++)foreach(int j in A[i].To)if(!A[j].To.Contains(i))Bad("한쪽 실");
 double soul=0,echo=0,half=0,steps=0,dsoul=0; for(int t=0;t<400;t++){ int lean=t%6; var g=new SaveData{Soul=1000000,Progress=9999,ContractDays=999,Demon=t%10}; for(int i=0;i<4;i++)g.Hero.Lean[i]=new[]{0,4,10,18,28,40}[lean]; var h=new Hub(W,g,()=>r.NextDouble());
  for(;;){ var c=Enumerable.Range(0,HeroWeb.N).Where(h.CanWeave).ToList(); if(c.Count==0)break; int i=c[r.Next(c.Count)]; h.Weave(i); steps++; if(h.Echo>=0)echo++; if(HeroWeb.All[i].Knot&&!HeroWeb.Full(g.Hero,i))half++; if(steps>1e6){Bad("끝없음");break;}
   var q=new int[12]; for(int k=0;k<HeroWeb.N;k++)for(int z=0;z<g.Hero.Web[k];z++)q[HeroWeb.All[k].Stats[z]]++; for(int s=0;s<12;s++)if(q[s]!=HeroWeb.Stat(g.Hero,s))Bad("능력치 어긋남"); Rules.Hero(g.Hero); }
  for(int k=0;k<HeroWeb.N;k++)if(!HeroWeb.All[k].Free&&!HeroWeb.Full(g.Hero,k))Bad("닿지 않는 마디 "+k); soul+=1000000-g.Soul; int s0=g.Soul;
  for(int st=0;st<2000;st++){ var c=Enumerable.Range(0,DemonWeb.N).Where(h.CanRaise).ToList(); if(c.Count==0)break; h.Raise(c[r.Next(c.Count)],r.Next(2)); for(int s=0;s<7;s++)if(g.Threads.Skip(s*3).Take(3).Sum()!=g.Nodes[DemonWeb.Slots[s]])Bad("악마 단계 어긋남"); var S=Rules.Demon(g.Demon,g.Nodes,g.Branch); if(double.IsNaN(S.D+S.R+S.T))Bad("NaN"); }
  for(int k=0;k<DemonWeb.N;k++)if(!DemonWeb.Full(g,k))Bad("악마 그물 닿지 않음 "+k); dsoul+=s0-g.Soul; }
 // 예전 저장 옮기기
 int back=0; for(int t=0;t<500;t++){ var w=new HeroGrowth(); var v=new int[12]; for(int s=0;s<12;s++)HeroWeb.Stat(w,s)=v[s]=t==0?HeroWeb.Top(s):r.Next(HeroWeb.Top(s)+1); int b=HeroWeb.Migrate(w); back+=b; var q=new int[12]; for(int k=0;k<HeroWeb.N;k++)for(int z=0;z<w.Web[k];z++)q[HeroWeb.All[k].Stats[z]]++; for(int s=0;s<12;s++)if(q[s]!=HeroWeb.Stat(w,s))Bad("옮긴 뒤 어긋남"); int lost=Enumerable.Range(0,12).Sum(s=>v[s]-HeroWeb.Stat(w,s)); if(lost*80!=b)Bad("환불"); if(HeroWeb.Migrate(w)!=0)Bad("두 번 옮김"); }
 foreach(var e in W.events)foreach(var o in e.o)for(int k=0;k<2;k++){ }
 Console.WriteLine($"그물 문제 {bad} 주인공 조각 평균 {soul/400:0} 악마 {dsoul/400:0} 공명 {echo/steps:P0} 반만 엮임 {half/steps:P0} 옮길 때 환불 평균 {back/500}"); } }
