# Enamel appliqués attached to the backboard of each cabinet.
start('candywheel')
ball((0,0,0),(.483,.483,.086),MILK,SHELL,n=24)
for i in range(6):
    path=[]
    for j in range(8):
        u=j/7
        a=i*TAU/6+u*1.18
        path.append((.409*u*sin(a),.409*u*cos(a),-.085+.021*u))
    tube(path,[.012+.055*(j/7) for j in range(8)],BERRY,SHELL,n=7)
hoop((0,0,0),.462,.029,RED,SHELL,n=25)
start('pennant')
ball((0,0,0),(.302,.45,.049),WHT,SHELL,n=12,e=.43,taper=.76)
start('reef')
ball((0,0,0),(.383,.214,.08),WHT,SHELL)
for i in SIDES:ball((-.356,.074*i,.0),(.077,.157,.056),WHT,SHELL,rot=(0,0,i*36),n=12)
ball((.213,.043,-.081),.031,DARK,SHELL,n=10)
start('bubble')
hoop((0,0,0),.394,.031,'c2fbf3',SHELL,n=20)
ball((-.156,.161,-.018),(.084,.047,.028),WHT,BULB,rot=(0,0,42),n=12)
ball((-.23,.034,-.019),.032,WHT,BULB,n=8)
start('spruce')
cube((0,-.341,0),(.104,.28,.058),.019,'83573f',segments=2)
for i,c in enumerate(('0f7875','3d9b6d','82bd65')):
    ball((0,-.122+.187*i,-.015*i),(.251-.046*i,.214-.014*i,.059),c,SHELL,n=16,taper=-.691,e=.49)
start('blossom')
for j in range(6):
    a=j*TAU/6
    ball((.239*sin(a),.239*cos(a),0),(.139,.226,.074),WHT,SHELL,rot=(0,0,-j*60),n=12)
ball((0,0,-.061),(.148,.148,.068),GOLD,SHELL)
start('ringplanet')
ball((0,0,0),(.311,.317,.179),LAV,SHELL,n=21)
hoop((0,0,0),(.478,.239),.041,CORN,SHELL,plane='xz',n=23)
start('music')
ball((-.092,-.206,0),(.179,.131,.061),WHT,SHELL,rot=(0,0,27))
tube([(.061,-.173,0),(.061,.267,0),(.239,.134,0),(.221,.051,0)],.049,WHT,SHELL,n=8)
