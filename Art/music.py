# /// script
# dependencies = ["numpy>=2.0","soundfile>=0.13"]
# ///
"""Original music and arcade sounds. Run 'uv run Art/music.py' to re-score."""
from pathlib import Path
import numpy as np
import soundfile as sf
from math import pi, sin, cos
import sys

OUT=Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'Audio'
OUT.mkdir(parents=True,exist_ok=True)
SR=32000
TAU=2*pi
rng=np.random.default_rng(588104)
def sec(d):return np.arange(round(SR*d))/SR
def hz(n):return 440*2**((n-69)/12)
def env(t,atk,dec,rel):
    return (1-np.exp(-t/atk))*np.exp(-t/dec)*np.clip((t[-1]-t)/rel,0,1)**1.45
def export(name,signal,peak,music=False):
    signal=signal/max(.001,np.max(np.abs(signal)))*peak
    if music:
        with sf.SoundFile(OUT/(name+'.ogg'),'w',SR,channels=2,subtype='VORBIS',compression_level=.65) as out:
            for start in range(0,len(signal),4096):out.write(signal[start:start+4096])
        assert abs(sf.info(OUT/(name+'.ogg')).frames-len(signal))<2
    else:
        sf.write(OUT/(name+'.wav'),signal,SR,subtype='PCM_16')
def blip(d,a,b,tau=9,bright=.17,dec=.14,atk=.004):
    t=sec(d);f=TAU*(b*t+(a-b)/tau*(1-np.exp(-tau*t)))
    return (np.sin(f)+bright*np.sin(f*2)+bright*.27*np.sin(f*3))*env(t,atk,dec,.038)
def chimes(name,notes,pace,damp,peak=.55):
    line=sec(pace*(len(notes)-1)+damp*2.6+.12)*0
    for i,n in enumerate(notes):
        if not n:continue
        t=sec(damp*2.6)
        p=TAU*t*hz(n)
        a=(np.sin(p)+.32*np.sin(p*2.009)*np.exp(-t*13)+.11*np.sin(p*3.998)*np.exp(-t*21))*env(t,.003,damp,.086)
        start=round(pace*SR*i)
        line[start:start+len(t)]+=a
    export(name,line,peak)
def effects():
    chimes('coins',[83,88],.081,.113,.36)
    chimes('chime',[72,76,79,86,88],.079,.20,.42)
    chimes('power',[65,74,79,81],.06,.18,.38)
    chimes('sweet',[76,81,88],.057,.17,.37)
    chimes('level',[60,64,67,74,0,72,76,79,83,88],.091,.36,.54)
    chimes('rush',[69,74,76,78,81,86],.06,.15)
    for name,params,peak in [('tap',(.104,590,215,24,.24,.043),.32),
              ('boop',(.20,401,142,14,.12,.095),.28),('slip',(.621,767,85,4.7,.2,.46),.38),
              ('pop',(.129,196,841,18,.16,.056),.35),('grab',(.182,244,75,27,.52,.089),.41)]:
        export(name,blip(*params),peak)
    t=sec(.347);f=TAU*(371*t+12*(1-np.exp(-t*10))+.108*np.sin(TAU*t*21))
    export('duck',np.tanh(2.1*(np.sin(f)+.72*np.sin(f*1.98)+.4*np.sin(f*3)))*env(t,.018,.129,.064),.31)
    for index,name in enumerate(['whirr','rise']):
        t=sec(.634)
        phase=TAU*(153*t+(64 if index else -41)*t*t)
        gear=np.sin(phase)*.33+np.sin(phase*3)*.071+np.sin(phase*.5)*.56
        air=rng.normal(0,.05,len(t))
        export(name,(gear*(.74+.27*np.sin(phase*.14))+air)*env(t,.07,1.46,.22),.18)

def note(n,d,voice,grain=1):
    t=sec(d)
    f=hz(n);p=t*f*TAU
    if voice=='pluck':
        return env(t,.008,.29,.091)*(np.sin(p)+.38*np.sin(p*2.006)*np.exp(-12*t)+.13*np.sin(3*p))
    if voice=='bass':
        return env(t,.014,.40,.15)*(.83*np.sin(p)+.49*np.sin(p*2)+.14*np.sin(p*3)*np.exp(-7*t))
    if voice=='keys':
        return env(t,.012,.49,.16)*(.92*np.sin(p+.67*np.exp(-7*t)*np.sin(p*2))+.13*np.sin(p*2.005)+.15*np.sin(p*.997))
    if voice=='bell':
        return env(t,.005,.39,.2)*(.9*np.sin(p)+.21*np.sin(2.011*p)*np.exp(-4*t)+.18*np.sin(3.015*p)*np.exp(-6*t))
    if voice=='wood':
        return env(t,.003,.182,.062)*(np.sin(p)+.32*np.sin(3.93*p)*np.exp(-12*t)+.13*np.sin(6.97*p)*np.exp(-32*t))
    if voice=='pad':
        return env(t,.31,d*.89,.35)*(.9*np.sin(.997*p)+.82*np.sin(1.003*p)+.14*np.sin(p*2))
    if voice=='whistle':
        return env(t,.062,d*1.28,.159)*np.sin(p+.27*np.sin(TAU*t*5.14))
    if voice=='kick':
        return env(t,.002,.09,.013)*np.sin(TAU*(t*58+1.7*(1-np.exp(-30*t))))
    noise=rng.normal(0,.75,len(t))
    if voice=='brush':
        line=(noise-np.roll(noise,1))*.35
        return env(t,.005,.046,.024)*line
    if voice=='rim':
        return env(t,.002,.034,.012)*(.4*noise+.54*np.sin(3*p)+.43*np.sin(1.83*p))

# Cabinet-specific harmonic loops, call-and-response rhythm and voice.
# Scale degrees are relative to a diatonic major scale. 7 is the upper tonic.
SCORES=[
 (103,60,'wood',.096,[0,5,1,4,2,5,3,4], [4,7,9,8,7,4,5,2, 1,2,4,5,4,2,1,0]),
 (116,62,'pluck',.132,[0,2,3,4,5,3,1,4],[2,4,7,5,4,9,8,7, 6,5,4,2,3,5,4,1]),
 (88,58,'keys',.042,[3,4,2,5,1,4,0,0],[5,7,11,9,8,7,4,2, 5,4,2,1,2,4,5,7]),
 (96,65,'wood',.089,[0,4,5,2,3,0,1,4],[0,2,4,2,1,2,4,5, 7,9,7,5,4,2,1,0]),
 (82,59,'bell',.02,[5,3,0,4,2,5,1,4],[9,7,4,5,7,2,4,0, 8,7,4,2,5,4,2,1]),
 (112,63,'bell',.08,[0,1,2,5,3,0,4,0],[2,4,5,7,9,11,9,7, 4,5,4,2,1,0,2,4])
]
def score(i):
    bpm,key,lead,swing,chords,motif=SCORES[i]
    beat=60/bpm
    measure=4*beat
    track=np.zeros((round(SR*measure*32),2))
    def midi(degree):return key+degree//7*12+[0,2,4,5,7,9,11][degree%7]
    def put(at,degree,beats,voice,gain,pan=0):
        if abs((at%1)-.5)<.01:at+=swing
        n=midi(degree)
        start=round(at*beat*SR)%len(track)
        sound=note(n,beats*beat,voice)
        sound=sound[:,None]*np.array([cos((pan+1)*pi/4),sin((pan+1)*pi/4)])*gain*rng.uniform(.91,1.02)
        first=min(len(track)-start,len(sound))
        track[start:start+first]+=sound[:first]
        if first<len(sound):track[:len(sound)-first]+=sound[first:]
    for m in range(32):
        k=m*4;base=chords[m%8];segment=m//8
        if m==31:base=0
        # A small string bass plays roots and fifths, with the fifth occasionally anticipated.
        for off,delta in [(0,0),(2,4)]:
            low=base+delta-14
            if midi(low)<38:low+=7
            put(k+off,low,1.46,'bass',.295 if off==0 else .19,-.03)
        if m%4==3:put(k+3.5,chords[(m+1)%8]-8,.43,'pluck',.115,-.2)
        notes=[base,base+2,base+4,base+6]
        for j,deg in enumerate(notes):
            if deg>=8:deg-=7
            if segment in (1,2) or i in (2,4):put(k+.03*j,deg,4.31,'pad',.042,(j-1.5)*.34)
            for off in ([.5,2.5] if i in (1,5) else [0,2.5]):
                put(k+off+j*.025,deg,1.8,'keys' if segment!=2 else 'pluck',.109 if off==0 else .073,(-1)**j*.39)
        if segment!=2:
            for off in [0,2]:put(k+off,0,.51,'kick',.173,0)
            for off in [1,3]:put(k+off,-4,.31,'rim',.081,.24)
            for off in [.5,1.5,2.5,3.5]:put(k+off,3,.36,'brush',.103,-.29)
        else:
            for j in range(8):
                if j==7 and m%2:continue
                put(k+.5*j,notes[[0,1,2,3,1,3,2,1][j]],1.09,'pluck',.130,.35*sin(j+i))
        if m%8 in (3,7) and segment!=3:
            put(k,base+2,1.8,lead,.20,.16)
            if m%8==7:put(k+3.5,motif[0],.78,'bell',.11,-.4)
            continue
        if segment==2 and m%2==0:continue
        rhythm=[[0,.5,1.5,2.5],[0,1,1.5,3],[.5,1,2,2.5],[0,1,2.5,3.5]][(m+i)%4]
        for j,off in enumerate(rhythm):
            idx=(m*4+j+segment*4)%16
            degree=motif[idx]
            if segment==1:degree=motif[(idx+9)%16]
            if j==0:degree=min([base+x for x in [-3,0,2,4,7,9]],key=lambda q:abs(q-degree))
            if m==31:degree=[4,2,0,0][j]
            if (m==31 and j==3) or (segment==1 and j==1 and m%3==2):continue
            voice=lead if segment in (0,3) else ('whistle' if i in (1,3,5) else 'bell')
            put(k+off,degree,1.18 if voice!='whistle' else .76,voice,.246 if j==0 else .203,.09)
            if segment==3 and j%2==0:put(k+off+.024,degree-2,1.14,'pluck',.077,-.38)
    # Convolution-like soft early reflections wrap at the loop boundary.
    master=track.copy()
    for delay,gain in [(.061,.12),(.119,.086),(.191,.062),(.263,.041),(beat*.75,.056)]:
        master+=np.roll(track[:,::-1],round(SR*delay),axis=0)*gain
    master=np.tanh(master*1.46)
    export("room"+str(i),master,.52,True)
    print('Scored room',i,round(len(track)/SR,1),'seconds')

if __name__=='__main__':
    effects()
    for i in range(6):score(i)
