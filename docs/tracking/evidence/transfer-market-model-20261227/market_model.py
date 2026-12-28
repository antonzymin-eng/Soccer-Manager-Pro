"""Rough model behind docs/tracking/clubs-and-transfers-design.md. Created December 27, 2026.

Not the game's code: no matches, injuries, morale, training, playing time or human manager.
Growth, intake and retirement follow evidence/youth-growth-model-20261226. Money is in millions: a rating-10 player
aged 24 to 28 with three years of contract is worth 0.5, and earns 0.15 a year. Run: python3 market_model.py
(about 25 seconds on four cores, seeds 0-7, 30 seasons). The first run printed is the design's proposal.
"""
import random, statistics as st, math
from multiprocessing import Pool
N=16; NEED=[2,6,6,4]; WANT=[3,7,7,4]; XI=[1,4,4,2]; COH=6; TOP=25
g=lambda a:max(0,min(1,(26-a)/4)); d=lambda a:max(0,min(1,(a-29)/4))
AGEP=[(28,1.),(29,.85),(30,.7),(31,.55),(32,.4),(33,.25),(34,.12),(99,.05)]
CON={0:.4,1:.7,2:.9,3:1.,4:1.05,5:1.1}
# board type: share of spare money it lets the manager spend, wage limit as share of income, refuse-line for a forced sale
BOARD={'careful':(.4,.60,1.75),'balanced':(.6,.65,2.0),'ambitious':(.85,.72,2.5),'trading':(.5,.60,1.5)}
class P: __slots__=('p','a','r','pot','ret','con','w','club','src','last','fo','n')
def value(q,yrs=None):
    e=q.r+.5*max(0,q.pot-q.r)*max(0,min(1,(26-q.a)/5))   # half the room up to 21, fading to none at 26
    ag=next(m for k,m in AGEP if q.a<k+1)
    return .5*2**((e-10)/VD)*ag*CON[max(0,min(5,q.con if yrs is None else yrs))]
VD=1.25
wage=lambda r:.15*2**((r-10)/1.5)
def mk(r,p,age,rating,pot,src):
    q=P();q.n=r.getrandbits(30);q.p=p;q.a=age;q.r=rating;q.pot=pot;q.ret=36+(3 if p==0 else 0)+r.uniform(-1.5,1.5);q.con=0;q.w=0;q.club=None;q.src=src;q.last=-9;q.fo=0;return q
def full(a):
    s=0
    while a<26: s+=g(a)*.05;a+=.05
    return s
F16=full(16.5)
def newc(r,p,age,base,yd,exc):
    z=r.gauss(0,.8)
    if r.random()<exc: z+=r.uniform(1.5,3.5)
    room=max(.6,2.9+.55*z+r.gauss(0,.6));pot=min(19,base+yd+z);return mk(r,p,age,pot-room,pot,1)
def senior(r,p,age,dl):
    ad=10+dl+r.gauss(0,.7);room=(1+r.random()*3)*full(age)/F16
    return mk(r,p,age,ad-.8*room if age<26 else ad,ad+.2*room,0)
def grow(q):
    for _ in range(4):
        if q.pot>q.r: q.r+=(q.pot-q.r)*.2*g(q.a)/4
        q.r-=5/31*d(q.a)/4;q.a+=.25
def income(o,s,place): return o['equal']+o['prize']*(N-place)/(N-1)+o['st']*2**((s-450)/o['dbl'])
def run(t):
    o,seed,S=t;r=random.Random(seed);D=[3-6*i/(N-1) for i in range(N)];r2=list(BOARD);
    typ=[r2[(i*7+seed)%4] for i in range(N)];stand=[450+100*x for x in D];yd=[x*o['ramp'] for x in D];exc=[.02*(1+x/4) for x in D]
    sq=[[senior(r,p,r.uniform(18.5,35),D[i]) for p in range(4) for _ in range([3,8,8,4][p])] for i in range(N)]
    pos=lambda:r.choices(range(4),[3,8,8,4])[0];yt=[]
    for i in range(N):
        y=[]
        for k in range(4):
            for _ in range(COH):
                q=newc(r,pos(),16.3+r.random(),o['base'],yd[i],exc[i])
                for _ in range(k): grow(q)
                y.append(q)
        yt.append(y)
        for q in sq[i]: q.con=r.randint(1,4);q.w=wage(q.r)
    place=list(range(1,N+1));bal=[.5*income(o,stand[i],place[i]) for i in range(N)];free=[];log=[];C=dict(buy=0,forb=0,fors=0,force=0,trouble=0,bail=0,free=0,ask=0,refuse=0,lapse=0,bids=[],fee=[],short=0,net=0.,renew=0,big=0,sink=0.,star=0)
    def best(c): return [q for p in range(4) for q in sorted([q for q in c if q.p==p],key=lambda q:-q.r)[:XI[p]]]
    lev=lambda c:st.mean(q.r for q in best(c))
    bill=lambda i:sum(q.w for q in sq[i])
    T={k:[] for k in BOARD};C['T']=T;champs=[];wsh=[];resv=lambda i:.25*bill(i)
    for s in range(S+1):
        L=[lev(c) for c in sq];x=sorted(L,reverse=True);A=[q for c in sq for q in best(c)]
        log.append(dict(level=st.mean(L),gap=st.mean(x[:4])-st.mean(x[-4:]),u21=sum(q.a<21 for q in A)/len(A),size=min(map(len,sq)),bal=sorted(bal)[N//2]/st.mean(income(o,450,8) for _ in[0]),minb=min(bal[i]/income(o,stand[i],place[i]) for i in range(N)),maxb=max(bal[i]/income(o,stand[i],place[i]) for i in range(N)),corr=L[:],bestp=x[0],fo=st.mean(sum(q.fo for q in c) for c in sq),old=st.mean(q.a for q in A)))
        if s==S: break
        # --- season played: results, money
        perf=[L[i]+r.gauss(0,.45) for i in range(N)];o2=sorted(range(N),key=lambda i:-perf[i])
        for k,i in enumerate(o2): place[i]=k+1
        champs.append(o2[0])
        for i in range(N):
            inc=income(o,stand[i],place[i]);bal[i]+=inc*(1-o['run'])-bill(i);wsh.append(bill(i)/inc)
            cap=o['cap']*inc;C['sink']+=max(0,bal[i]-cap);bal[i]=min(bal[i],cap)
            stand[i]+=.2*(150+600*(N-place[i])/(N-1)-stand[i])
        for c in sq+yt:
            for q in c: grow(q)
        for q in free: grow(q)
        # --- June 30: retirement, contracts end, renewals were agreed in the last year
        for i in range(N):
            lv=lev(sq[i]);keep=[]
            lim=BOARD[typ[i]][1]*(income(o,stand[i],place[i])+o['rich']*max(0,bal[i]-.5*income(o,stand[i],place[i])));b=0
            for q in sorted(sq[i],key=lambda q:-q.r-(.5*max(0,q.pot-q.r) if q.a<24 else 0)):
                if q.a>=q.ret: continue
                q.con-=1
                if q.con<=0:
                    same=sum(k.p==q.p for k in keep);want=same<WANT[q.p] and q.r>lv-3 and b+wage(q.r)<=lim*1.05
                    stay=not(q.r>lv+1.2 and q.a<30 and r.random()<.5)   # too good for the club: half will not renew
                    if want and stay: q.con=4 if q.a<26 else 3 if q.a<30 else 1;q.w=wage(q.r);C['renew']+=1
                    else: C['lapse']+=1;free.append(q);q.con=0;continue
                b+=q.w;keep.append(q)
            sq[i]=keep
            for q in [q for q in yt[i] if q.a>=20]: yt[i].remove(q);free.append(q)
            for _ in range(COH): yt[i].append(newc(r,pos(),16.3+r.random(),o['base'],yd[i],exc[i]))
        free=[q for q in free if q.a<34 and (q.a<23 or q.r>7)]
        # --- budgets
        over=[0]*N;sbid=[0]*N;bids=[0]*N;tr=[False]*N
        def budget(i):
            sh,wl,_=BOARD[typ[i]];return max(0,sh*(bal[i]-resv(i)))-0
        for i in range(N):
            f=bal[i]+income(o,stand[i],place[i])*(1-o['run'])-bill(i)
            tr[i]=bal[i]<0 or f<0
            C['trouble']+=tr[i]
        av=[budget(i) for i in range(N)]   # set once on July 1; a fee comes off in full, a sale adds the board's share
        def sold(i,fee): bal[i]+=fee;av[i]+=BOARD[typ[i]][0]*max(0,min(fee,bal[i]-resv(i)))
        # promotion of youngsters who already help
        def promote(i,must):
            lv=lev(sq[i]) if len(sq[i])>11 else 0
            for q in sorted(yt[i],key=lambda q:-q.r):
                if len(sq[i])>=TOP: return
                w=sorted((k.r for k in sq[i] if k.p==q.p),reverse=True)
                if q.a>=17.8 and (len(w)<NEED[q.p] and must or len(w)>=NEED[q.p] and q.r+.5*(q.pot-q.r)>w[NEED[q.p]-1]+.3): yt[i].remove(q);sq[i].append(q);q.con=3;q.w=wage(q.r)*.8
        for i in range(N): promote(i,False)
        # --- summer window: nine weekly rounds. Everyone decides on the same picture, then clashes are settled
        fl=[]
        if o['foreign']:
            for _ in range(o['nfor']):
                a=r.uniform(20,31);q=mk(r,pos(),a,r.gauss(o['fmean'],1.7),0,2);q.pot=q.r+(r.random()*2*full(a)/F16*2 if a<26 else 0);q.con=2;q.fo=1;fl.append(q)
        for wk in range(9 if o['trade'] else 0):
            LV=[lev(c) if len(c)>=14 else 8 for c in sq];offers={}
            rank=[{q.n:k for p in range(4) for k,q in enumerate(sorted([q for q in c if q.p==p],key=lambda q:-q.r))} for c in sq]
            def asking(q,i):
                k=rank[i][q.n];n=XI[q.p];imp=.8 if k>=NEED[q.p] else 1. if k>=n else 1.3
                if q.r>LV[i]+1 and k<n: imp=1.7
                return value(q)*imp*(.85 if tr[i] else 1)
            for i in range(N):
                wl=BOARD[typ[i]][1]*(income(o,stand[i],place[i])+o['rich']*max(0,bal[i]-.5*income(o,stand[i],place[i])))-bill(i);bud=min(av[i],bal[i]);cand=[]
                for p in range(4):
                    own=sorted((q.r for q in sq[i] if q.p==p),reverse=True);n=XI[p]
                    slot_start=own[n-1] if len(own)>=n else 5; slot_back=own[WANT[p]-1] if len(own)>=WANT[p] else 5
                    for j,L2 in [(None,free),(-1,fl)]+[(j,sq[j]) for j in range(N) if j!=i]:
                        if j==-1 and sum(q.fo for q in sq[i])>=7: continue
                        for q in L2:
                            if q.p!=p or q.a>32 or q.last==s: continue
                            op=q.r+o['noise']*(((q.n*7919+i*40503+s*104729)%1000)/500-1)+(.3*max(0,q.pot-q.r) if q.a<23 else 0)
                            gain=(op-slot_start) if op>slot_start+o['step'] else 0
                            back=(min(op,LV[i])-slot_back)*.3 if op>slot_back+o['step'] else 0
                            u=max(gain,back)
                            if u<=.1: continue
                            w=wage(q.r)*(1.1 if j is not None else 1)
                            if w>wl: continue
                            if len(sq[i])>=TOP and gain<=0: continue
                            cost=0 if j is None else value(q)*1.15 if j==-1 else asking(q,j)
                            if cost>bud: continue
                            if j is not None and j>=0 and stand[i]<stand[j]-150 and rank[j][q.n]<XI[p]: C['refuse']+=0; continue
                            cand.append((u-cost/max(.01,bal[i]+.01)*.5,q.n,q,j,cost,w))
                if cand:
                    b=max(cand,key=lambda c:(c[0],-c[1]));offers.setdefault(b[2].n,[]).append((i,)+b[2:])
            if o['foreign']:                                  # foreign clubs bid for good players
                for j in range(N):
                    for q in sq[j]:
                        if q.a<30 and q.last!=s and r.random()<o['fbuy']*2**(min(q.r,14)-12): offers.setdefault(q.n,[]).append((-1,q,j,value(q)*(.9+1.6*r.random()**2),0))
            for k,of in offers.items():
                q=of[0][1];j=of[0][2]
                if j is not None and j>=0 and q not in sq[j]: continue   # he has already left: every deal is checked again
                if j is not None and j>=0:
                    bids[j]+=len(of);a=asking(q,j);line=BOARD[typ[j]][2]
                    top=max(of,key=lambda z:z[3]);ok=top[3]>=a-1e-9
                    same=sum(z.p==q.p for z in sq[j])
                    if rank[j][q.n]<XI[q.p]: sbid[j]+=len(of);over[j]|=top[3]>=value(q)*line
                    if same<=XI[q.p] or len(sq[j])<=18: continue
                    if not ok:
                        need=1. if tr[j] else line
                        if top[3]>=value(q)*need: ok=True
                    elif rank[j][q.n]<XI[q.p] and value(q)>0 and top[3]<value(q)*line and not tr[j]: C['ask']+=1
                    if not ok: continue
                    if top[3]>=value(q)*line and rank[j][q.n]<XI[q.p]: C['big']+=1
                    fee=top[3];i=top[0]
                    sq[j].remove(q);sold(j,fee);C['net']+=fee if i<0 else 0
                    if i<0: C['fors']+=1;C['star']+=rank[j][q.n]<XI[q.p];C['fee'].append(fee);continue
                    bal[i]-=fee;av[i]-=fee;C['buy']+=1;C.setdefault('rel',[]).append(fee/income(o,stand[i],place[i]));C['fee'].append(fee)
                else:
                    top=max(of,key=lambda z:(stand[z[0]],));i=top[0];fee=top[3];bal[i]-=fee;av[i]-=fee
                    if j==-1: fl.remove(q);C['forb']+=1;C['net']-=fee
                    else: free.remove(q);C['free']+=1
                if len(sq[i])>=TOP:
                    z=min((z for z in sq[i] if sum(k.p==z.p for k in sq[i])>NEED[z.p]),key=lambda z:z.r,default=min(sq[i],key=lambda z:z.r));sq[i].remove(z);free.append(z);z.con=0
                sq[i].append(q);q.last=s;q.con=3 if q.a<29 else 2;q.w=wage(q.r)
            # board in trouble: puts its most valuable spare player up at a cut price, abroad if nobody else wants him
            for i in range(N):
                if tr[i] and wk>=5 and bal[i]+income(o,stand[i],place[i])*(1-o['run'])-bill(i)<0 and len(sq[i])>19:
                    z=[q for q in sq[i] if sum(k.p==q.p for k in sq[i])>NEED[q.p]-1 and q.a<31]
                    if z: q=max(z,key=value);sq[i].remove(q);sold(i,.7*value(q));C['force']+=1;C['net']+=.7*value(q)
        for i in range(N):
            promote(i,True)
            for p in range(4):
                while sum(q.p==p for q in sq[i])<NEED[p]:
                    z=[q for q in free if q.p==p]
                    if z:
                        ok=[q for q in z if q.r<=10+(stand[i]-450)/100+.5] or z;q=max(ok,key=lambda q:q.r);free.remove(q)
                    else: q=newc(r,p,18.5,o['base'],yd[i],0);C['short']+=1
                    q.con=1;q.w=wage(q.r)*.7;sq[i].append(q)
            if bal[i]<-.25*income(o,stand[i],place[i]): bal[i]=0;C['bail']+=1
        C['bids']+=bids
        for i in range(N): T[typ[i]].append((over[i],sbid[i],L[i],i))
    rk=lambda L:sorted(range(N),key=lambda i:-L[i])
    a=log[0]['corr'];b=log[-1]['corr'];mean=st.mean;cor=sum((x-mean(a))*(y-mean(b)) for x,y in zip(a,b))/math.sqrt(sum((x-mean(a))**2 for x in a)*sum((y-mean(b))**2 for y in b))
    return log,C,len(set(champs)),max(champs.count(i) for i in range(N)),cor,wsh
def rep(name,o,S=30,n=8,pool=None):
    X=pool.map(run,[(o,s,S) for s in range(n)]);f=lambda k,t:st.mean(x[0][t][k] for x in X)
    c=lambda k:st.mean(x[1][k] for x in X)/S/N;fee=sorted(z for x in X for z in x[1]['fee']) or [0];b=[z for x in X for z in x[1]['bids']]
    print(name)
    print('  best-eleven level s0,10,20,30: '+' '.join('%.2f'%f('level',t) for t in(0,10,20,30))+' | gap top4-bottom4 '+' '.join('%.1f'%f('gap',t) for t in(0,5,10,20,30))+' | order kept (corr) %.2f'%st.mean(x[4] for x in X))
    print('  champions in 30 seasons %.1f, most titles %.1f | U21 s0 %.1f%% later %.1f%% | smallest squad %d'%(st.mean(x[2] for x in X),st.mean(x[3] for x in X),100*f('u21',0),100*st.mean(f('u21',t) for t in range(5,S+1)),min(x[0][t]['size'] for x in X for t in range(1,S+1))))
    print('  per club a season: bought at home %.2f, from abroad %.2f, sold abroad %.2f, free %.2f, lapsed %.2f, renewed %.2f, bids received %.1f (p90 %d), short %.3f, foreigners in squad %.1f'%(c('buy'),c('forb'),c('fors'),c('free'),c('lapse'),c('renew'),st.mean(b),sorted(b)[9*len(b)//10],c('short'),st.mean(f('fo',t) for t in range(10,S+1))))
    print('  money: wages/income med %.0f%%; reserves/income, poorest %.2f richest %.2f at s30; in trouble %.1f%% of club-seasons, sold by the board %.2f, bailed out %.2f%%; board line crossed on a starter %.2f; fee med %.2f p90 %.2f max %.0f; net from abroad %.2f; set aside %.2f; starters sold abroad %.2f'%(100*st.median(z for x in X for z in x[5]),f('minb',S),f('maxb',S),100*c('trouble'),c('force'),100*c('bail'),c('big'),fee[len(fee)//2],fee[9*len(fee)//10],fee[-1],c('net'),c('sink'),c('star')),flush=True)
    print('  a bid on a starter above the board\'s line, share of club-seasons: '+', '.join('%s %.0f%%'%(k,100*st.mean(z[0] for x in X for z in x[1]['T'][k])) for k in BOARD)+' | bids for starters a season %.1f'%st.mean(z[1] for x in X for k in BOARD for z in x[1]['T'][k]),flush=True)
    z=sorted(v for x in X for v in x[1].get('rel',[0]));print('  fee at home as a share of the buyer\'s yearly income: med %.2f p90 %.2f'%(z[len(z)//2],z[9*len(z)//10]),flush=True)
B=dict(ramp=1.,trade=1,foreign=1,nfor=60,fmean=9.5,fbuy=.02,noise=.5,equal=.6,prize=1.2,st=2.6,dbl=120,run=.30,rich=.25,cap=1.5,step=.25,base=9.15)
CASES=[('A proposed',{}),('B no transfers at all',dict(trade=0)),('C no foreign clubs',dict(foreign=0)),('D academy effect halved',dict(ramp=.5)),('E flatter income (doubles every 150 points, not 120)',dict(dbl=150,st=3.2))]
if __name__=='__main__':
    import sys
    with Pool() as pl:
        A=dict(B)
        for name,ch in CASES: rep(name,dict(A,**ch),pool=pl)
