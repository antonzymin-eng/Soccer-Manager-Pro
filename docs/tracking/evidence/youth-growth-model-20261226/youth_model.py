"""Rough model behind docs/tracking/youth-growth-facilities-design.md. Created December 26, 2026.

Ability is the plain mean of 31 attributes (1-20). This is not the game's code: no transfers, injuries,
matches, training or playing time. Run: python3 youth_model.py   (about 5 seconds, seeds 0-7, 30 seasons)
"""
import random, statistics as st, sys
from multiprocessing import Pool
NEED=[3,8,7,5]; XI=[1,4,4,2]; N=16; COH=6; R=.20
g=lambda a:max(0,min(1,(26-a)/4)); d=lambda a:max(0,min(1,(a-29)/4))
PB=[24/31,9/31,9/31,9/31]                      # position bias lifts the plain mean
def full(a):
    s=0
    while a<26: s+=g(a)*.05;a+=.05
    return s
import math
FULL={i:full(i/2) for i in range(30,53)}
rem=lambda a:FULL[max(30,min(52,round(a*2)))]
class P: __slots__=('p','a','r','pot','ret','r0','a0','h','src')
def ret(r,p): return 36+(3 if p==0 else 0)+r.uniform(-1.5,1.5)
def newcomer(r,p,age,base,yd,o,exc):
    q=P();z=r.gauss(0,.8)
    if r.random()<exc: z+=r.uniform(1.5,3.5)
    room=max(.6,2.9+.55*z+r.gauss(0,.6))
    q.p=p;q.a=age;q.pot=min(19,base+PB[p]+yd+z);q.r=q.pot-room;q.r0=q.r;q.a0=age;q.ret=ret(r,p);q.h=[];q.src=1
    return q
def senior(r,p,age,dl):
    q=P();ad=10+PB[p]+dl+r.gauss(0,.42);room=(1.0+r.random()*3)*(rem(age)/rem(16.5))
    q.p=p;q.a=age;q.pot=ad+.2*room;q.r=ad-.8*room if age<26 else ad-(0 if age<29 else .0);q.r0=q.r;q.a0=age;q.ret=ret(r,p);q.h=[];q.src=0
    return q
def grow(q,E=1.):
    for _ in range(4):
        q.r+=(q.pot-q.r)*R*E*g(q.a)/4 if q.pot>q.r else 0
        q.r-=5/31*d(q.a)/4; q.a+=.25
    q.h.append((q.a,q.r))
def run(t):
    o,seed,S=t;r=random.Random(seed);D=[3-6*i/(N-1) for i in range(N)]
    yd=[x*o['ramp'] for x in D] if o['ramp'] else [0]*N
    exc=[o['exc']*(1+x/4) for x in D]
    pos=lambda:r.choices(range(4),NEED)[0]
    sq=[[senior(r,p,r.uniform(18.5,35),D[i]) for p in range(4) for _ in range(NEED[p])] for i in range(N)]
    yt=[]
    for i in range(N):
        y=[]
        for k in range(4):
            for _ in range(COH):
                q=newcomer(r,pos(),16.3+r.random(),o['base'],yd[i],o,exc[i])
                for _ in range(k): grow(q)
                y.append(q)
        yt.append(y)
    out=[];allp=[];sh=0;vac=0;pool=[];made=0;tot=0;ysz=[]
    def xi(c): return [q for p in range(4) for q in sorted([q for q in c if q.p==p],key=lambda q:-q.r)[:XI[p]]]
    def snap():
        X=[xi(c) for c in sq];m=[st.mean(q.r for q in x) for x in X];A=[q for x in X for q in x]
        top=[q for x in sorted(X,key=lambda x:-st.mean(q.r for q in x))[:4] for q in x]
        f=lambda L,a,b:sum(a<=q.a<b for q in L)/len(L)
        s=sorted(m,reverse=True)
        yy=[q.r for y in yt+sq for q in y if q.a<18.99] or [0];pr=[q.r for c in sq for q in c if 24<=q.a<30]
        return dict(level=st.mean(m),gap=st.mean(m[:4])-st.mean(m[-4:]),u21=f(A,0,21),u19=f(A,0,19),tu19=sum(q.a<19 for q in top),tu21=f(top,0,21),young=st.mean(yy),prime=st.mean(pr) if pr else 0,best=sorted((q.r for q in A),reverse=True)[4],size=st.mean(len(c) for c in sq),old=f([q for c in sq for q in c],33,99))
    out.append(snap());weak=[]
    for s in range(S):
        for c in sq+yt:
            for q in c: grow(q)
        for q in pool: grow(q,.5)
        pool=[q for q in pool if q.a<23]
        nxt=[]
        if o.get('direct'): yt=[[] for _ in range(N)]
        for i in range(N):
            gone=[q for q in sq[i] if q.a>=q.ret];allp+=gone
            sq[i]=[q for q in sq[i] if q.a<q.ret]
            # clubs judge a youngster on ability now plus a noisy half of the room left
            sc=lambda q:q.r+.5*max(0,q.pot-q.r)+r.gauss(0,.3)
            for p in range(4):
                while sum(q.p==p for q in sq[i])<NEED[p]:
                    vac+=1
                    if o.get('direct'): sq[i].append(newcomer(r,p,16.3+r.random(),o['base'],yd[i],o,exc[i]));made+=1;tot+=1;continue
                    C=[q for q in yt[i] if q.p==p and q.a>=o.get('minage',17.8)]
                    if C: q=max(C,key=sc);yt[i].remove(q);sq[i].append(q);made+=1
                    else:
                        C=[q for q in pool if q.p==p]
                        if C: q=min(C,key=lambda q:abs(q.r-(10+PB[p]+yd[i]-1)));pool.remove(q);sq[i].append(q)
                        else: sh+=1;q=newcomer(r,p,18.5,o['base'],yd[i],o,0);sq[i].append(q)
            for q in sorted(yt[i],key=lambda q:-q.r):
                if len(sq[i])>=25: break
                w=sorted(x.r for x in sq[i] if x.p==q.p)
                if q.a>=o.get('minage',17.8) and q.r>w[0]+.0: yt[i].remove(q);sq[i].append(q);made+=1
            for q in [q for q in yt[i] if q.a>=20]: yt[i].remove(q);pool.append(q);allp.append(q)
            for _ in range(0 if o.get('direct') else COH):
                yt[i].append(newcomer(r,pos(),16.3+r.random(),o['base'],yd[i],o,exc[i]));tot+=1
            ysz.append(len(yt[i]))
        out.append(snap())
        if s>11:
            for c in sq:
                x=xi(c);m=st.mean(q.r for q in x);b=[q for q in c if q not in x];weak.append(sum(q.r<m-3 for q in b))
    allp+=[q for c in sq+yt for q in c]
    G=sorted(next(m for a,m in q.h if a>=24)-q.r0 for q in set(allp) if q.src and q.a>=24 and q.h[0][0]<18.5)
    return out,G,(vac/S/N,sh/S/N,made/max(1,tot),max(ysz),st.mean(ysz),st.mean(weak))
def rep(name,o,S=30,n=8,quiet=False,pool=None):
    X=pool.map(run,[(o,s,S) for s in range(n)]);f=lambda k,t:st.mean(x[0][t][k] for x in X)
    late=lambda k:st.mean(x[0][t][k] for x in X for t in range(12,S+1))
    if quiet: return st.mean(f('level',t) for t in range(20,S+1))-f('level',0)
    G=sorted(sum((x[1] for x in X),[]));k=len(G)
    print(name,{k2:round(v,3) for k2,v in o.items()})
    print('  gain by 24 (players who made a squad): med %.2f p10 %.2f p90 %.2f n%d'%(G[k//2],G[k//10],G[9*k//10],k))
    print('  level '+' '.join('s%d %.2f'%(t,f('level',t)) for t in(0,3,5,10,20,30))+' | gap '+' '.join('s%d %.1f'%(t,f('gap',t)) for t in(0,5,10,20,30)))
    print('  U21 in XI s0 %.1f%% later %.1f%%; top4 later %.1f%%; under-19 starters: league %.2f%%, in the top 4 clubs %.2f a season; youth<19 %.1f prime %.1f best5 %.1f->%.1f; 33+ in squads %.0f%% squad %.1f'%(100*f('u21',0),100*late('u21'),100*late('tu21'),100*late('u19'),late('tu19'),late('young'),late('prime'),f('best',0),late('best'),100*late('old'),late('size')))
    print('  vacancies/club/yr %.2f unfilled by own youth or pool %.4f; share of arrivals ever promoted %.0f%%; youth group max %d mean %.1f'%(*[st.mean(x[2][i] for x in X) for i in(0,1)],100*st.mean(x[2][2] for x in X),max(x[2][3] for x in X),st.mean(x[2][4] for x in X)),'| squad players 3+ below their eleven: %.1f'%st.mean(x[2][5] for x in X),flush=True)
def calib(o,pl):
    lo,hi=6,14
    for _ in range(8):
        o['base']=(lo+hi)/2
        if rep('',o,quiet=True,n=4,pool=pl)>0: hi=o['base']
        else: lo=o['base']
    return o
if __name__=='__main__':
    with Pool() as pl:
        A=calib(dict(ramp=1.,exc=.02),pl)
        rep('A proposed',A,pool=pl)
        rep('B same youth quality at every club',dict(A,ramp=0),pool=pl)
        rep('C youth quality spread halved',dict(A,ramp=.5),pool=pl)
        rep('D promotion allowed from 16',dict(A,minage=16.),pool=pl)
        rep('E twice as many exceptional prospects',dict(A,exc=.04),pool=pl)
        rep('F no youth group: each retiree replaced by a new 16-17-year-old',calib(dict(ramp=1.,exc=.02,direct=1),pl),pool=pl)
    print('--- single-player and academy checks ---')
    # 1. conditions: share of room used by 24 and 26, typical prospect (room 2.9 at 16.8)
    def path(E,room=2.9,a0=16.8):
        r=0.;a=a0;out={}
        while a<27:
            r+=(room-r)*R*E*g(a)*.05;a+=.05
            for k in(18,21,24,26):
                if k not in out and a>=k: out[k]=r
        return out
    for E in(.2,.5,.7,1,1.3,1.4): p=path(E);print('E',E,{k:round(v,2) for k,v in p.items()},'share of potential room by 26 %.0f%%'%(100*p[26]/2.9))
    for rm in (1.8,2.9,4.6): print('room',rm,{k:round(v,2) for k,v in path(1,rm).items()})
    # 2. playing-level fit
    def fit(x): # x = match level minus player's ability, rating points; permille of a useful minute
        if x<=-3: return 100
        if x<0: return 1000+int(x*300)
        if x<=1: return 1000
        if x<4: return 1000-int((x-1)*600)
        return -800
    print('fit',{x:fit(x) for x in(-4,-2,-1,0,1,2,3,3.5,4,5)})
    def E_play(mins,x): return 1000+max(-800,min(300,-300+int(600*mins*fit(x)/1000/2000)))
    for m,x in((0,0),(900,.5),(2000,.5),(2700,.5),(2000,-2),(2000,2),(2000,3),(2700,4)): print('mins',m,'level',x,'E',E_play(m,x), 'gain by 24 %.2f'%path(E_play(m,x)/1000)[24])
    # 3. academy standing: moves toward a target by at most 40 up, 60 down a year
    def stand(s,t,n,up=40,dn=60):
        o=[s]
        for _ in range(n): s=min(t,s+up) if t>s else max(t,s-dn); o.append(s)
        return o
    s=stand(400,900,20);print('mid 400 -> 900 funded: years to 700',next(i for i,v in enumerate(s) if v>=700),'to 900',next(i for i,v in enumerate(s) if v>=900));s=stand(900,300,20);print('900 cut to 300: below 700 after',next(i for i,v in enumerate(s) if v<700))
