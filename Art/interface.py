"""Small enamel and felt objects for the front panel and prize counter."""
NAVY='24516a'
BRASS='ee9820'
BUTTER='ffe68a'
BISCUIT='fff1cc'
TURQ='34bfb4'
TOMATO='f45147'
ROSEWOOD='673e37'

def gilt_star(p,r):
    x,y,z=p
    star((x,y-.014,z+.013),r*1.095,BRASS,SHELL,depth=.21)
    star(p,r,'ffdc43',SHELL,depth=.24)

def dotcap(p,r,color=GOLD):
    x,y,z=p
    ball(p,(r,r,r*.41),color,SHELL,n=22)
    ball((x-r*.26,y+r*.3,z-r*.39),(r*.28,r*.161,r*.063),'fff9de',BULB,rot=(0,0,33),n=14)

start('ui_pad')
ball((0,-.081,0),(.385,.325,.171),BISCUIT,FELT,n=26)
for t in (-1,1):
    for wide in range(2):
        x=(.116+.205*wide)*t
        y=.296-.107*wide
        a=-t*(12+22*wide)
        ball((x,y,.025),(.149,.199,.135),WHT,FELT,rot=(0,0,a),n=19)
        ball((x,y,-.082),(.095,.125,.047),'ff8985',SHELL,rot=(0,0,a),n=16)
    ball((t*.121,-.147,-.139),(.137,.106,.058),'fc716f',SHELL,rot=(0,0,-t*13),n=22)
ball((0,-.087,-.154),(.165,.14,.061),'ff8381',SHELL,n=24)
cube((0,-.345,.007),(.506,.18,.218),.061,TURQ)
cube((0,-.36,-.114),(.467,.047,.046),.016,MINT)
gilt_star((0,-.34,-.15),.098)

start('ui_thread')
lathe((0,0,0),[(-.421,.28),(-.41,.348),(-.31,.356),(-.279,.27),(.27,.27),(.294,.343),(.39,.352),(.42,.32)],'ec9a43',n=32)
for t in (-1,1):
    hoop((0,.351*t,0),.346,.041,BUTTER,SHELL,plane='xz',n=31)
    lathe((0,.413*t,0),[(-.019,.114),(.023,.109)],ROSEWOOD,CHROME,n=17)
for i in range(10):
    hoop((0,-.264+i*.058,0),.301,.048,['f27691','ec4976','ff758e'][i%3],FELT,plane='xz',n=30)
for i in range(4):
    path=[]
    for j in range(21):
        a=j*.122-1.2
        path.append((.347*sin(a),-.236+.081*i+.014*j,-.344*cos(a)))
    tube(path,.022,'ffc3b0' if i%2==0 else 'fa789f',THREAD,n=7)
tube([(.24,.205,-.222),(.517,-.393,-.335)],.019,'f3e8dd',CHROME,n=10)
gilt_star((.255,.192,-.283),.194)
curve((-.21,-.18,-.261),(-.56,-.27,-.18),(-.552,-.039,-.15),.026,'ff6680',FELT,n=7)

start('ui_reel')
for i in range(3):
    cube((-.407+i%2*.078,.117-i*.139,.106),(.387,.071,.065),.032,'ffc52d',rot=(0,0,12),segments=3)
ball((.061,-.038,0),(.389,.389,.17),NAVY,SHELL,n=28)
hoop((.061,-.038,-.103),.332,.059,'56d2c6',SHELL,n=33)
ball((.061,-.038,-.126),(.299,.299,.094),MILK,SHELL,n=28)
for i in range(12):
    a=TAU*i/12
    ball((.061+.241*sin(a),-.038+.241*cos(a),-.186),.023,NAVY,SHELL,n=9)
cube((.061,.39,0),(.145,.176,.146),.028,BRASS,CHROME)
cube((.061,.458,0),(.243,.097,.174),.036,TOMATO)
cube((.348,.237,0),(.116,.11,.107),.028,PEACH,rot=(0,0,44))
tube([(.02,-.075,-.238),(.191,.096,-.24)],.037,TOMATO,SHELL,n=11)
dotcap((.06,-.04,-.253),.068,TOMATO)

start('ui_lock')
hoop((0,.146,.019),(.217,.259),.078,'ffdda2',CHROME,n=27)
cube((0,-.13,0),(.692,.511,.229),.097,'df8a2b')
cube((0,-.103,-.058),(.672,.479,.205),.086,'ffcd4e')
ball((0,-.079,-.16),(.085,.088,.019),ROSEWOOD,SHELL,n=20)
cube((0,-.156,-.166),(.088,.164,.032),.022,ROSEWOOD)

start('ui_bell')
hoop((0,.38,0),(.109,.121),.038,BRASS,CHROME)
ball((0,-.311,0),.115,'e67c25',CHROME,n=23)
lathe((0,0,0),[(-.324,.396),(-.292,.42),(-.233,.398),(-.176,.331),(.097,.279),(.178,.253),(.245,.182),(.277,.111),(.289,.02)],'ffbc21',n=40)
hoop((0,-.274,0),.396,.049,'ffe38a',SHELL,plane='xz',n=32)
hoop((0,-.18,0),.319,.029,'f48f2c',CHROME,plane='xz',n=32)
for t in (-1,1):
    ball((t*.159,.269,-.205),(.162,.115,.063),TOMATO,SHELL,rot=(0,0,t*16),taper=-.15,n=23)
    ball((t*.118,.172,-.183),(.061,.144,.036),TOMATO,SHELL,rot=(0,0,t*43),n=17)
ball((0,.256,-.267),.087,'ff7654',SHELL,n=20)
gilt_star((0,-.025,-.323),.148)

start('ui_sound')
cube((-.199,-.01,0),(.342,.369,.165),.082,TOMATO)
ball((.005,0,-.03),(.197,.382,.136),BUTTER,SHELL,taper=-.32,n=20,e=.56)
for i in range(2):
    tube([(.245+.129*i+.079*cos(a*.104),(.197+.09*i)*sin(a*.104),-.01) for a in range(-10,11)],.042,TURQ,SHELL,n=10)
gilt_star((-.181,-.008,-.098),.128)

start('ui_motion')
for i in range(3):
    cube((-.333+.102*abs(i-1),.123-i*.13,.06),(.342,.065,.056),.027,'ffb338')
for i in range(2):
    star((.104+i*.022,.017,-i*.076),.408-i*.04,TURQ if i==0 else MINT,SHELL,turn=.177,depth=.25)
ball((.083,.098,-.129),(.078,.031,.043),WHT,BULB,rot=(0,0,24))
gilt_star((.216,-.204,-.147),.144)

start('ui_map')
for i in range(3):
    cube(((i-1)*.304,-.059,.013),(.353,.652,.069),.026,BISCUIT,rot=(0,(-1)**i*24,0),segments=3)
    cube(((i-1)*.304,-.064,-.032),(.293,.571,.042),.019,['77dbbf','57c6b6','95dab2'][i],rot=(0,(-1)**i*24,0),segments=3)
for i in range(4):
    x=i*.13-.356
    ball((x,-.136+.06*sin(i*1.51),-.147),.026,BISCUIT,SHELL,n=12)
ball((.146,.183,-.136),(.238,.301,.131),TOMATO,SHELL,n=26,taper=.27)
ball((.146,.236,-.244),(.142,.141,.043),BISCUIT,SHELL,n=23)
gilt_star((.146,.225,-.288),.105)

start('ui_sparkle')
star((0,0,0),.48,'fff2a4',BULB,points=4,deep=.35,turn=0,depth=.11)

start('ui_bolt')
for y in (-.019,.019):
    tube([(-.111,.335+y,0),(-.254,-.039+y,0),(.183,.004+y,0),(.015,-.34+y,0)],.065,'ffd033',SHELL,n=11)
