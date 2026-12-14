# Vocabulary for soft toys. Local +Y points up, -Z faces the player.
CARAMEL='d98b45'; BISCUIT='e7af69'; COCOA='744036'; NIGHT='393049'
COAL='363346'; PERI='7285da'; BLUSH='ffbaba'; STEEL='7796a7'
LIME='a5d553'; BLUE='4684cc'; GRAPE='985dbf'; PISTACHIO='98d88c'
AZURE='65dadd'; CORN='ffdc56'; CREAM='ffe0ad'; OAT='f3c697'
SIDES=(-1,1)

def puff(p,size,c,mask=1,rot=(0,0,0),e=1,taper=0,n=22):
    return ball(p,size,c,FELT,mask,rot,n,e,taper)
def trim(p,size,c,rot=(0,0,0),mask=0,n=14,taper=0,e=1):
    return ball(p,size,c,FELT,mask,rot,n,e,taper)
def boxy(p,size,c,m=1,r=.078,turn=0):
    return cube(p,size,r,c,FELT,m,(0,0,turn),segments=3)
def tuft(p,r,c,rot=0,mask=2):
    x,y,z=p
    for t in (-1,0,1):
        trim((x+t*.047*r,y-abs(t)*.018*r,z),(.048*r,(.114-.023*abs(t))*r,.051*r),c,(5,0,rot-t*30),mask)
def bloom(p,r,c=PINK,middle=GOLD,petals=6,mask=2):
    x,y,z=p
    for j in range(petals):
        u=j*TAU/petals
        trim((x+r*.59*sin(u),y+r*.59*cos(u),z),(.291*r,.493*r,.27*r),c,(0,0,-360*j/petals),mask,12)
    trim((x,y,z-.19*r),(.427*r,.426*r,.284*r),middle)
def bow(p,s,c=BERRY):
    x,y,z=p
    for i in SIDES:
        trim((x+.079*i*s,y,z),(.085*s,.074*s,.049*s),c,(0,0,i*12),2,e=.79)
    trim((x,y,z-.03*s),.046*s,GOLD)
def snout(p,s,c=MILK,nose=CHOC):
    x,y,z=p
    trim(p,(.137*s,.101*s,.067*s),c,n=18)
    trim((x,y+.035*s,z-.066*s),(.046*s,.028*s,.018*s),nose,taper=.3)
    tube([(x,y+.027*s,z-.081*s),(x,y-.012*s,z-.078*s)],.008*s,INK)
    smile((x,y-.008*s,z-.072*s),.59*s,True)
def point(p,h,r,c,mask=2,turn=0):
    return lathe(p,[(0,r*.82),(.075*h,r),(.29*h,r*.88),(.91*h,r*.24),(h,.052*r)],c,FELT,mask,n=14,rot=(0,0,turn))
def buttons(x,y,z,c,r=.033,steps=3):
    for j in range(steps):
        trim((x,y-j*r*2.49,z),(r,r,r*.58),c,n=10)
def bands(y,r,colors,s=.032,step=.075):
    for j,c in enumerate(colors):
        hoop((0,y-j*step,0),r,s,c,FELT,2 if j==0 else 0,plane='xz',n=24)
def scallops(y,r,sz,c,m=0,count=10,z=1):
    for j in range(count):
        a=TAU*j/count
        trim((r*sin(a),y,r*cos(a)*z),sz,c,(0,j*360/count,0),m,12)
def hairband(y,r,c,m=2):
    hoop((0,y,0),r,.031,c,FELT,m,plane='xz',n=22)
def cap(p,s,c=RED,top=MILK):
    x,y,z=p
    puff((x,y+.032*s,z),(.202*s,.152*s,.18*s),c,2,n=18)
    trim((x,y+.18*s,z),.04*s,top)
    trim((x,y-.008*s,z-.133*s),(.211*s,.039*s,.156*s),c,mask=2)
def stem(p,s=1,angle=0):
    x,y,z=p
    curve(p,(x-.02*s,y+.094*s,z),(x+.059*s,y+.154*s,z),.021*s,CHOC)
    leaf((x+.084*s,y+.103*s,z-.005),s*.75,-54+angle)
def pupils(y,z,x=.163,s=1,c=INK):
    for i in SIDES:
        ball((i*x,y,z),(.037*s,.049*s,.023*s),c,SHELL,n=12)
        ball((i*x-.009*s,y+.018*s,z-.023*s),.01*s,WHT,BULB,n=8)
def flippers(x,y,z,c,mask=1,s=1,angle=31):
    for i in SIDES:
        puff((i*x,y,z),(.099*s,.186*s,.122*s),c,mask,(0,0,i*angle),n=14)
def eggplant(c,mood='happy',r=(.407,.421,.376),y=0,taper=0,e=1):
    puff((0,y,0),r,c,1,e=e,taper=taper,n=28)
    face((0,y+.031,-r[2]),.149,.9,mood,offset=.02 if e<.9 else .026)
def bib(c,mood='happy',belly=MILK,feetcolor=None,z=-.287):
    puff((0,-.119,.044),(.362,.325,.319),c,1,taper=-.08)
    puff((0,-.176,-.20),(.24,.213,.096),belly,0)
    puff((0,.099,-.029),(.409,.305,.343),c,1,e=.89,n=26)
    face((0,.131,-.372),.164,.91,mood,offset=.025)
    feet(feetcolor or c,-.337,.203,-.165,.109,1 if feetcolor is None else 0)
def bird(c,mouth=PEACH,mood='none',belly=MILK,wings=None):
    bib(c,mood,belly,mouth)
    flippers(.346,-.092,-.047,wings or c,2 if wings else 1,.93)
    trim((0,.085,-.372),(.105,.041,.075),mouth)
    trim((0,.052,-.369),(.086,.035,.062),mouth)
def eye_patch(color,sep=.164,y=.135,z=-.341,turn=-20):
    for i in SIDES:
        trim((i*sep,y,z),(.111,.085,.022),color,(0,-i*18,i*turn),n=16)
def stripes(c,x=.187,y=.328,z=-.235):
    for i in (-1,0,1):
        trim((i*x,y-.016*abs(i),z+.036*abs(i)),(.04,.092,.02),c,(-49,-i*17,i*11))
def sock(x,y,z,s,c=PEACH,toe=MILK):
    puff((x,y,z),(.103*s,.141*s,.098*s),c,1,e=.78,n=16)
    trim((x,y-.094*s,z-.051*s),(.117*s,.081*s,.152*s),toe)
def label(y,z,size=(.46,.255),color=MILK):
    boxy((0,y,z),(size[0],size[1],.044),color,0,.018)
def ringtail(p,rad,s,c,m=1):
    x,y,z=p
    pts=[(x+rad*sin(i*.246),y-rad*cos(i*.246),z) for i in range(18)]
    tube(pts,s,c,FELT,m,n=10)
