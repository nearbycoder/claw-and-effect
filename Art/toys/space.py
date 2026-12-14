# Starlight Station • astronomy, little explorers and the retro electronics bay
def port(p,r,c=MILK):
    x,y,z=p
    ball(p,(r,r,.041),DARK,SHELL,n=20)
    hoop((x,y,z-.022),r,.021,c,SHELL,2,n=20)
    trim((x-r*.314,y+r*.347,z-.043),(.279*r,.129*r,.01),WHT,(0,0,-31))
def display(p,w,h,c=AZURE):
    x,y,z=p
    boxy(p,(w,h,.091),NIGHT,0,.045)
    for j in SIDES:ball((x+j*w*.214,y,z-.052),(.027,h*.166,.014),c,BULB,n=12)
    smile((x,y-.007,z-.057),.581,c=c)
def button(p,r,c=BERRY):
    ball(p,(r,r,r*.458),c,SHELL,n=12)
def radio_mast(x,y,z,length=.218,dx=0,c=RED):
    end=(x+dx,y+length,z)
    tube([(x,y,z),end],.018,STEEL,CHROME)
    ball(end,.044,c,BULB,n=12)
def craters(radius,spots,c=STEEL,edge=MILK):
    for x,y,r in spots:
        z=-sqrt(max(.011,radius*radius-x*x-y*y))
        trim((x,y,z),(r,r,.024),c,(y*123,-x*123,0))
        hoop((x,y,z-.003),r,.013,edge,FELT,2,n=14)
def rayburst(r,length,c,points=12):
    for i in range(points):
        a=i*TAU/points
        puff((r*sin(a),r*cos(a),0),(.078,length-.019*(i%2),.079),c,2,(0,0,-i*360/points),taper=-.341,n=14)
def jets(x,y,z,c=GOLD):
    for i in SIDES:
        trim((i*x,y,z),(.08,.089,.081),STEEL,e=.595)
        trim((i*x,y-.103,z),(.056,.117,.051),c,taper=.491)
def wheel(x,y,z,r=.097):
    for i in SIDES:
        ball((x*i,y,z),(r*.751,r,r),COAL,FELT,n=14,e=.694)
        trim((x*i,y,z-r*.929),r*.381,STEEL)

toy("asteroid","Rocky Road",0,"Made it through the atmosphere with a minor scuff.")
puff((0,0,0),(.398,.366,.385),STEEL,1,e=.827)
for j in range(8):
    a=j*TAU/8
    trim((.284*sin(a),.286*cos(a),.036),(.135,.127,.152),'8999aa',(0,0,j*49),1,e=.747)
craters(.394,[(-.156,.234,.061),(.127,.242,.076),(-.224,-.173,.042),(.184,-.195,.061)],INDIGO,'99b5c0')
face((0,.034,-.399),.148,.912,'open',offset=.018)

toy("sun","Day Shift",2,"So bright that even the sunglasses need sunglasses.")
rayburst(.387,.131,PEACH,13)
puff((0,0,0),.349,CORN)
for i in SIDES:
    boxy((i*.141,.063,-.301),(.221,.121,.109),NIGHT,0,.052,-i*8)
    trim((i*.141-.031,.083,-.357),(.041,.011,.009),SKY,(0,0,37))
tube([(-.061,.061,-.357),(.061,.061,-.357)],.022,NIGHT)
smile((0,-.04,-.36),1.123)

toy("crescent","Moonbeam",1,"A night-light with an excellent sense of timing.")
path=[];widths=[]
for i in range(25):
    a=i*4.17/24-2.085
    path.append((.189-.419*cos(a),.387*sin(a),0))
    widths.append(.024+.158*(1-abs(i/12-1)**2))
tube(path,widths,CORN,FELT,1,n=14)
face((-.218,.021,-.184),.073,.534,'sleep',offset=.008)
star((.172,.047,.005),.169,PINK,FELT,2,depth=.461)
trim((.321,.231,0),.049,MILK)

toy("earth","Home Planet",4,"All eight billion roommates wanted a window seat.")
puff((0,0,0),.411,BLUE,1,n=32)
for x,y,rx,ry in ((-.163,.22,.142,.091),(-.229,.131,.088,.133),(.204,.219,.114,.067),(.307,.115,.072,.134),(.16,-.191,.179,.095),(-.187,-.227,.057,.106)):
    z=-sqrt(max(.05,.404**2-x*x-y*y))
    trim((x,y,z),(rx,ry,.044),PISTACHIO,(y*127,-x*131,0),2,n=17)
for i in SIDES:trim((0,.38*i,0),(.204,.059,.206),WHT)
face((0,.033,-.424),.158,.921,'happy',offset=.033)
for j in range(3):trim((.287+j*.057,.286+.033*(j%2),-.176),(.083,.069,.059),WHT)

toy("comet","Flash Forward",1,"Sent a postcard in advance. Arrived first.")
for j in (-1,0,1):
    tail=(.409-.028*abs(j),.31+j*.101,0)
    tube([(-.06,-.043,.056),(.161,.143+j*.065,.041),tail],[.104,.097,.016],[MINT,CORN,ROSE][j+1],FELT,2,n=12)
puff((-.137,-.093,-.031),.318,AZURE)
face((-.137,-.069,-.35),.121,.807,'joy',offset=.021)
star((-.284,.128,-.246),.083,MILK)

toy("void","Black Hole",5,"Nobody knows where the missing socks go. He does.")
puff((0,0,0),.358,NIGHT,1)
for j in range(3):hoop((0,0,0),.379+.061*j,.041-j*.007,[CORN,PEACH,BERRY][j],FELT,2 if j==1 else 0,plane='xz',n=32)
for i in SIDES:ball((.129*i,.066,-.326),(.031,.056,.025),CORN,BULB,n=12)
smile((0,.032,-.362),.943,c=PINK)
star((.338,.25,.037),.103,CORN)
ball((-.376,.111,-.079),.046,WHT,BULB,n=10)

toy("nebula","Cosmic Floss",3,"An entire star nursery and no sleeping babies.")
for j in range(9):
    a=TAU*j/9
    puff((.307*sin(a),.239*cos(a),.037),(.189,.167,.174),[PERI,LAV,PINK][j%3],1 if j%2==0 else 2,n=16)
puff((0,0,-.086),(.337,.258,.244),LAV)
face((0,.032,-.334),.126,.891,'sleep',offset=.023)
for x,y,r in ((-.266,.201,.115),(.279,-.226,.075),(.354,.13,.067)):
    star((x,y,-.156),r,CORN,BULB,points=4)

toy("dipper","Star Map",0,"Draws a picture between every pair of freckles.")
boxy((0,0,0),(.666,.634,.339),INDIGO,1,.131)
pts=[(-.251,.164,-.174),(-.111,.245,-.174),(.031,.177,-.174),(.186,.206,-.174),(.231,.113,-.174),(.114,.073,-.174),(.031,.177,-.174)]
tube(pts,.009,MILK,THREAD,n=6)
for p in pts[:-1]:ball(p,.029,CORN,BULB,n=9)
face((0,-.041,-.174),.134,.788,'wink',offset=.001)
star((-.221,-.216,-.143),.079,SKY,FELT,2,points=4)

toy("spiral","Galaxy Roll",2,"A billion stars all going in circles.")
for j in range(3):
    pts=[];radii=[]
    for k in range(20):
        a=.183*k+j*TAU/3;r=.127+.017*k
        pts.append((sin(a)*r,cos(a)*r,.04));radii.append(.111-.0046*k)
    tube(pts,radii,[PERI,GRAPE,PINK][j],FELT,1 if j<2 else 2,n=10)
    ball(pts[-1],.047,WHT,BULB,n=10)
puff((0,0,-.042),.228,LAV)
face((0,.024,-.272),.093,.634,'joy',offset=.019)
star((.213,-.223,-.038),.088,CORN,points=4)

toy("rocket","Countdown",2,"Has been on nine for an awfully long time.")
puff((0,.032,0),(.244,.422,.254),WHT,1,taper=-.082,e=.87)
point((0,.272,0),.239,.206,RED,2)
for i in SIDES:puff((.196*i,-.167,0),(.097,.202,.134),RED,2,(0,0,i*24),taper=-.32,n=16)
port((0,.099,-.251),.129,SKY)
pupils(.094,-.301,.054,.555,WHT)
trim((0,-.38,0),(.124,.174,.109),GOLD,taper=.45)
hairband(-.184,.227,SKY)

toy("shuttle","Lunch Launch",3,"Delayed by a sandwich in the cargo bay.")
puff((0,.013,-.059),(.181,.465,.164),WHT,1,e=.739,taper=-.122)
for i in SIDES:
    puff((i*.197,-.099,.046),(.128,.267,.117),SKY,1,(0,0,i*27),e=.578,taper=-.47,n=18)
    boxy((i*.341,-.148,.054),(.097,.386,.139),PEACH,2,.042)
jets(.144,-.303,.031)
display((0,.178,-.194),.29,.163)
star((0,-.103,-.229),.094,BERRY,FELT,2,depth=.213)
toy("lander","Soft Landing",3,"The first machine to set foot on a marshmallow.")
puff((0,.061,0),(.289,.264,.273),GOLD,1,e=.543)
boxy((0,-.133,0),(.608,.144,.529),WHT,0,.06)
display((0,.113,-.268),.376,.178)
for i in SIDES:
    for j in SIDES:
        tube([(i*.209,-.131,.143*j),(i*.349,-.351,.237*j)],.031,STEEL,CHROME)
        trim((i*.349,-.361,.237*j),(.103,.033,.092),BLUE,mask=2)
radio_mast(.073,.261,0,.219,.117)

toy("satellite","Dish Wish",0,"Intercepts birthday wishes just before midnight.")
boxy((0,-.043,0),(.357,.371,.354),MILK,1,.061)
for i in SIDES:
    boxy((i*.341,-.062,.016),(.333,.238,.062),BLUE,2,.019)
    for j in range(3):boxy((i*(.237+.106*j),-.063,-.021),(.012,.224,.014),SKY,0,.004)
    boxy((i*.346,-.058,-.023),(.281,.016,.016),SKY,0,.004)
display((0,-.022,-.169),.292,.153)
lathe((0,.197,0),[(-.113,.041),(-.036,.129),(.014,.227)],GOLD,FELT,0,n=20,rot=(-18,0,-14))
radio_mast(0,.156,0,.171,.051,CORN)

toy("rover","Dusty Tracks",2,"Has driven fourteen inches. The mission is a success.")
boxy((0,-.074,0),(.612,.23,.658),PEACH,1,.071)
for j in range(3):wheel(.321,-.186,.211*j-.209,.112)
tube([(0,0,0),(0,.249,0)],.047,STEEL,CHROME)
boxy((0,.236,-.074),(.446,.201,.211),MILK,0,.059)
goggles(.245,-.167,.089,STEEL)
radio_mast(.177,.017,.152,.282,.136)
star((0,-.059,-.343),.094,CORN,SHELL,2,depth=.271)

toy("station","Sky Hotel",5,"Breakfast buffet opens at every sunrise. All sixteen of them.")
puff((0,0,0),(.247,.377,.247),MILK,1,e=.714)
hoop((0,0,0),.415,.089,PERI,FELT,2,plane='xz',n=24)
for j in range(6):
    a=TAU*j/6
    tube([(0,0,0),(.411*sin(a),0,.411*cos(a))],.042,STEEL,CHROME)
    trim((.408*sin(a),0,.408*cos(a)),(.116,.104,.105),SKY,mask=1,e=.649)
display((0,.192,-.206),.286,.141)
radio_mast(0,.313,0,.172,0,CORN)
bands(-.166,.224,[GOLD,SKY],.029,.074)

toy("telescope","Star Spotter",1,"Discovered the small print on the moon.")
for i in SIDES:tube([(0,.037,.039),(i*.21,-.348,.096)],.036,STEEL,FELT)
tube([(0,.047,0),(0,-.347,-.238)],.04,COCOA,FELT)
tube([(-.334,.054,.012),(.241,.286,0)],[.11,.176],PERI,FELT,1,n=18,caps=False)
tube([(.204,.271,0),(.297,.307,0)],.186,SKY,FELT,2,n=16,caps=False)
trim((.311,.319,0),(.031,.148,.143),DARK,(0,0,18))
face((-.057,.188,-.151),.083,.577,'wink',offset=.008)

toy("observatory","Star Dome",4,"The roof opens only when someone says wow.")
puff((0,-.127,0),(.387,.262,.364),CREAM,1,e=.526)
puff((0,.083,0),(.392,.304,.376),PERI,2,n=26)
bread(.046,BLUE,.427,.049,0)
tube([(.028,.237,-.139),(.221,.352,-.301)],.098,INDIGO,FELT,2,n=14)
port((.214,.361,-.339),.09,CORN)
face((0,-.11,-.371),.137,.908,'sleep',offset=.018)
for i in SIDES:star((i*.254,-.246,-.303),.069,GOLD,depth=.251)

toy("reentry","Bean Pod",0,"Returns to Earth every evening for dinner.")
puff((0,.025,0),(.321,.387,.304),MINT,1,e=.718,taper=-.231)
bread(-.296,TEAL,.374,.094,2)
hairband(-.197,.349,CREAM)
port((0,.062,-.297),.177,MILK)
pupils(.076,-.352,.071,.701,CORN)
smile((0,.037,-.346),.537,c=MILK)
trim((0,.378,0),(.116,.074,.127),PEACH)

toy("solarsail","Light Sail",1,"Sailed to Saturn using last week's sunshine.")
for i in SIDES:
    for j in SIDES:
        boxy((.204*i,.174*j,.026),(.318,.316,.067),GOLD if i==j else SKY,1 if i==j else 2,.032,45)
        tube([(0,0,0),(.378*i,.334*j,0)],.016,MILK,FELT)
puff((0,0,-.061),.203,PERI,0)
face((0,.033,-.268),.087,.573,'joy',offset=.014)

toy("walker","Moon Boots",3,"Walks backward into every important meeting.")
bib(WHT,'none',CREAM,STEEL);flippers(.342,-.11,-.138,MILK,0,.971,42)
puff((0,.144,-.099),(.367,.313,.322),SKY,1)
trim((0,.164,-.361),(.263,.218,.106),INDIGO,n=22)
hoop((0,.163,-.398),(.267,.213),.029,GOLD,SHELL,2,n=24)
pupils(.179,-.46,.095,.868,WHT);smile((0,.129,-.471),.646,c=AZURE)
label(-.189,-.303,(.237,.12),BLUE)
for j in range(3):button((j*.066-.066,-.19,-.335),.024,[RED,CORN,MINT][j])

toy("robot","Tin Friend",2,"Updated the firmware and forgot how to frown.")
boxy((0,.144,0),(.642,.467,.421),AZURE,1,.113)
boxy((0,-.221,0),(.411,.284,.319),TEAL,2,.071)
radio_mast(0,.334,0,.197,0,CORN)
display((0,.143,-.199),.53,.279)
for i in SIDES:
    boxy((i*.353,.133,0),(.092,.183,.216),PEACH,0,.036)
    tube([(i*.171,-.17,0),(i*.351,-.286,-.047)],.044,STEEL,FELT)
    trim((i*.348,-.267,-.06),.084,PEACH)
    boxy((i*.114,-.378,-.044),(.154,.119,.203),SKY,1,.045)
button((0,-.193,-.164),.069,BERRY)

toy("droid","Wheelie",0,"Did a thousand laps in the time it took to read this.")
hoop((0,-.173,0),.158,.086,NIGHT,FELT,n=22)
puff((0,.101,0),(.357,.253,.291),OAT,1,e=.73)
display((0,.114,-.277),.421,.164,CORN)
for i in SIDES:trim((i*.337,.064,0),(.072,.128,.099),BERRY,mask=2)
radio_mast(.073,.312,.017,.133,.183,LIME)
button((0,-.18,0),.093,STEEL)

toy("alien","First Contact",1,"Traveled five light-years for a souvenir keychain.")
puff((0,.109,0),(.377,.304,.282),PISTACHIO,1,taper=.213)
puff((0,-.221,0),(.206,.19,.15),TEAL,2)
for i in SIDES:
    trim((i*.159,.139,-.242),(.061,.134,.041),COAL,(0,-i*21,-i*32),n=16)
    trim((i*.163,.182,-.283),(.019,.032,.011),WHT)
    tube([(i*.131,-.186,0),(i*.29,-.114,-.057)],.041,LIME,FELT,1)
    for j in (-1,0,1):trim((i*.291+j*.035,-.092+.016*abs(j),-.064),.028,LEAF,mask=1)
smile((0,.031,-.289),.778)
feelers(.369,.114,.811,LEAF)
feet(LEAF,-.344,.104,-.043,.071)

toy("slugonaut","Star Slug",0,"Left a glitter trail from here to Neptune.")
puff((0,-.161,.024),(.433,.177,.319),LAV,1,e=.743)
for i in SIDES:
    tube([(.101*i,-.094,0),(.229*i,.23,0)],[.087,.053],LAV,FELT,1)
    trim((.226*i,.224,0),.126,WHT)
    trim((.221*i,.216,-.113),(.054,.071,.019),INDIGO)
    trim((.202*i,.242,-.13),.018,CORN)
    star((i*.267,-.148,-.245),.084,CORN,FELT,2,points=4)
smile((0,-.129,-.306),.977)

toy("cyclops","Wink Drive",2,"Every blink is technically a wink.")
puff((0,0,0),.318,GRAPE)
wing(.337,.063,.006,.916,MILK)
trim((0,.058,-.252),(.201,.197,.091),WHT,n=22)
trim((0,.057,-.336),(.117,.118,.036),TEAL,mask=2)
trim((0,.068,-.368),(.061,.071,.019),NIGHT)
trim((-.029,.099,-.384),.023,MILK)
smile((0,-.123,-.301),.762);feet(PINK,-.25,.131,-.161,.09,2)
radio_mast(0,.241,.011,.201,0,CORN)

toy("robopup","Fetch Unit",3,"Will fetch the same ball from any orbit.")
boxy((0,-.11,.087),(.48,.343,.533),WHT,1,.12)
boxy((0,.09,-.071),(.578,.412,.431),MILK,1,.116)
display((0,.111,-.278),.476,.189)
for i in SIDES:
    boxy((i*.32,.072,-.064),(.118,.306,.142),BLUE,2,.053,i*28)
    for j in SIDES:boxy((i*.154,-.299,.147*j+.033),(.152,.211,.146),SKY,2,.061)
trim((0,-.031,-.31),(.072,.043,.039),COAL)
trim((0,-.082,-.309),(.04,.058,.019),ROSE)
radio_mast(.191,.01,.269,.241,.195,MINT)

toy("moonbun","Lunar Loaf",4,"Leaves tiny paw prints on the bottom of the moon.")
puff((0,-.107,.026),(.419,.308,.376),WHT,1)
for i in SIDES:
    puff((i*.139,.251,.016),(.091,.277,.113),WHT,1,(11,0,-i*12),n=18)
    trim((i*.143,.266,-.071),(.053,.173,.041),LAV,(11,0,-i*12),2)
    trim((i*.207,-.327,-.151),(.117,.1,.126),WHT,mask=1)
face((0,-.036,-.354),.157,.904,'cat')
hoop((0,-.187,.016),(.437,.367),.041,CORN,FELT,2,plane='xz')
star((-.198,.153,-.212),.128,CORN,depth=.311)

toy("tripod","Triple Take",1,"One eye watches the claw. The other two are on break.")
puff((0,0,0),(.366,.289,.306),LIME)
for j in (-1,0,1):
    x=.184*j;y=.211-.034*abs(j)
    trim((x,y,-.101),.124,MILK)
    trim((x,y,-.214),(.061,.063,.022),NIGHT)
    trim((x-.01,y+.022,-.237),.014,MILK)
    trim((x,-.254,-.08),(.079,.121,.117),TEAL,(0,0,j*-27),2)
smile((0,-.033,-.312),1.011)
for i in SIDES:point((i*.298,.009,0),.164,.073,LIME,1,-i*77)

toy("geode","Crystal Cluster",4,"Plays a chord whenever the cabinet gets shaken.")
puff((0,-.18,0),(.392,.2,.303),INDIGO,1,e=.67)
for j in range(-2,3):
    h=.397-.083*abs(j)
    lathe((.109*j,-.058,.023*abs(j)),[(0,.113),(h,.107),(h+.123,.006)],[LAV,AZURE,PERI,PINK,MINT][j+2],SHELL,2 if j==0 else 0,n=6,rot=(0,j*20,-j*16))
face((0,-.158,-.316),.134,.89,'happy',offset=.006)
star((.201,.213,-.159),.077,MILK,BULB,points=4)
def dpad(x,y,z,r=.08):
    for w,h in ((1,3),(3,1)):boxy((x,y,z),(w*r,h*r,.043),COAL,0,.018)
def keys(x,y,z,count=5):
    for j in range(count):boxy((x+j*.072,y,z),(.054,.051,.034),MILK if j%2 else SKY,0,.009)
def screenknobs(y,z,r=.04):
    for j in SIDES:button((.131*j,y,z),r,RED if j>0 else GOLD)

toy("controller","Button Mash",1,"Always thinks it is Player One.")
boxy((0,.043,0),(.741,.344,.264),LAV,1,.128)
for i in SIDES:puff((i*.327,-.048,.016),(.159,.261,.147),PERI,2,(0,0,i*21),n=16)
dpad(-.257,.067,-.158,.067)
for i in SIDES:
    button((.257,.061+i*.063,-.161),.046,CORN if i>0 else MINT)
    button((.259+.076*i,.061,-.163),.04,RED if i>0 else MILK)
face((0,.041,-.136),.074,.487,'joy',offset=-.005)

toy("handheld","Pocket Quest",2,"Has one life left and no plans to use it.")
boxy((0,0,0),(.551,.803,.229),PINK,1,.08)
display((0,.133,-.116),.434,.312,LIME)
dpad(-.124,-.171,-.129,.056)
button((.087,-.219,-.14),.048,GRAPE);button((.191,-.163,-.14),.046,BERRY)
for i in SIDES:boxy((i*.046,-.307,-.123),(.068,.023,.026),TEAL,2,.01,19)
feet(PERI,-.385,.151,0,.073,2)

toy("joystick","High Score",0,"Entered AAA by accident and never looked back.")
boxy((0,-.194,0),(.657,.261,.517),INDIGO,1,.081)
tube([(-.093,-.093,0),(-.134,.201,0)],.041,STEEL,CHROME)
ball((-.132,.243,0),.154,RED,SHELL,2,n=18)
trim((.164,-.056,-.051),(.087,.056,.079),CORN,e=.624)
face((0,-.163,-.264),.136,.772,'happy',offset=.001)

toy("cassette","Mixtape",0,"Side B is entirely squeaks.")
boxy((0,0,0),(.784,.496,.171),MINT,1,.057)
label(.027,-.082,(.666,.287),CREAM)
for i in SIDES:
    port((i*.186,.054,-.112),.094,TEAL)
    trim((i*.186,.051,-.158),.04,CORN)
boxy((0,-.169,-.081),(.406,.119,.057),TEAL,2,.016)
smile((0,-.038,-.127),.764)
curve((-.116,-.243,0),(-.267,-.453,0),(.096,-.244,0),.013,COCOA)

toy("boombox","Bass Station",4,"Shakes loose change out of distant pockets.")
boxy((0,-.056,0),(.874,.526,.329),PERI,1,.086)
for i in SIDES:
    port((i*.251,-.081,-.173),.131,MILK)
    button((i*.251,-.078,-.219),.054,PINK)
    boxy((i*.263,.264,0),(.049,.157,.064),NIGHT,0,.018)
boxy((0,.34,0),(.569,.061,.074),NIGHT,0,.016)
display((0,.033,-.169),.173,.102)
keys(-.15,.148,-.169)
radio_mast(-.337,.174,0,.296,-.128,RED)

toy("tv","Static Sam",3,"Can only pick up the shopping channel.")
boxy((0,-.032,0),(.776,.56,.41),PEACH,1,.113)
display((-.059,-.024,-.203),.504,.365,AZURE)
for j in SIDES:
    button((.274,.089*j,-.216),.059,MILK)
    radio_mast(0,.186,0,.243,.189*j,CORN)
feet(NIGHT,-.297,.229,-.029,.079,0)

toy("radio","Frequency",1,"Broadcasts the sound of rain on the prize chute.")
boxy((0,-.019,0),(.702,.502,.342),MINT,1,.113)
port((-.146,-.04,-.177),.139,CREAM)
for j in range(-2,3):boxy((-.146,-.04+j*.049,-.223),(.235-.026*abs(j),.021,.026),SKY,2,.008)
button((.164,.087,-.177),.078,CORN)
face((.139,-.048,-.176),.081,.557,'joy',offset=0)
radio_mast(.213,.199,0,.267,-.348)

toy("terminal","Desktop Pal",5,"Only crashes when asked to count its own pixels.")
boxy((0,.085,.036),(.631,.587,.496),CREAM,1,.092)
display((0,.134,-.208),.517,.289,PISTACHIO)
boxy((.133,-.107,-.211),(.173,.033,.028),COAL,0,.009)
button((-.166,-.112,-.229),.034,BERRY)
boxy((0,-.254,.013),(.704,.117,.532),OAT,2,.042)
boxy((0,-.329,-.27),(.669,.104,.285),MILK,0,.034)
for j in range(3):
    for i in range(8):boxy((i*.072-.246,-.266,-.202-.074*j),(.059,.028,.056),SKY if j==0 else BISCUIT,0,.009)

toy("telephone","Ring Ring",2,"Calls the claw every morning to see how it is hanging.")
puff((0,-.132,0),(.371,.216,.318),RED,1,e=.62,taper=-.214)
tube([(-.296,.099,0),(-.282,.223,0),(.287,.223,0),(.303,.103,0)],.074,BERRY,FELT,2)
for i in SIDES:trim((i*.301,.122,0),(.13,.114,.157),BERRY,mask=2)
hoop((0,-.128,-.312),.151,.029,MILK,FELT,n=22)
for j in range(8):trim((.148*sin(j*TAU/8),-.128+.148*cos(j*TAU/8),-.341),.019,NIGHT,n=8)
face((0,-.109,-.327),.071,.48,'wink',offset=.001)

toy("floppy","Save Point",0,"Holds exactly one very small memory.")
boxy((0,0,0),(.638,.669,.144),INDIGO,1,.051)
boxy((0,.216,-.072),(.382,.238,.053),STEEL,0,.027)
boxy((.094,.216,-.101),(.067,.142,.02),COAL,0,.009)
label(-.109,-.083,(.514,.328))
boxy((0,-.229,-.117),(.491,.033,.014),BERRY,2,.006)
face((0,-.074,-.115),.111,.699,'happy',offset=-.001)

toy("cell","Full Charge",0,"Positively delighted at one end.")
lathe((0,0,0),[(-.43,.203),(-.401,.237),(.314,.238),(.348,.212)],LIME,FELT,1,n=24)
bread(.373,STEEL,.094,.073,0)
bands(.286,.227,[TEAL,MILK],.026,.073)
bands(-.326,.237,[NIGHT],.026)
face((0,.037,-.243),.101,.719,'joy',offset=.017)
for w,h in ((.123,.029),(.03,.116)):boxy((0,-.194,-.24),(w,h,.033),TEAL,2,.012)

toy("bulbpal","Good Idea",0,"Lights up a second after the punchline.")
puff((0,.099,0),.338,CORN,1)
puff((0,-.177,.01),(.199,.163,.183),CORN,1,e=.681)
for i in range(3):bread(-.254-.069*i,STEEL,.174-.014*i,.051,2)
face((0,.114,-.339),.126,.841,'open',offset=.021)
for i in SIDES:star((.372*i,.271,-.062),.073,MILK,BULB,points=4)

toy("headphones","Sound Check",2,"Listens to the same twelve seconds on repeat.")
tube([(.398*cos(j*pi/18),.438*sin(j*pi/18)-.066,0) for j in range(19)],.055,GRAPE,FELT,1,n=12)
for i in SIDES:
    puff((i*.337,-.127,0),(.129,.221,.196),LAV,1,e=.723)
    trim((i*.257,-.123,-.031),(.081,.189,.181),NIGHT,e=.768)
    star((i*.368,-.104,-.192),.074,CORN,FELT,2)
trim((0,.359,-.038),(.211,.078,.091),LAV,mask=1)
face((0,.377,-.13),.083,.503,'sleep',offset=.012)

toy("toaster","Launch Pad",3,"Breakfast is cleared for takeoff.")
boxy((0,-.078,0),(.687,.487,.486),MINT,1,.127)
for i in SIDES:
    boxy((0,.157,.108*i),(.537,.049,.128),DARK,0,.024)
    boxy((0,.221-.076*i,.108*i),(.413,.237,.078),BISCUIT,0,.039,-i*7)
trim((.384,.011,0),(.08,.047,.061),RED,mask=2)
feet(COAL,-.318,.201,-.111,.058,0)
face((0,-.042,-.248),.156,.883,'joy',offset=.003)

toy("alarmclock","Five More",1,"The snooze button has filed for early retirement.")
puff((0,-.044,0),(.358,.354,.177),RED,1,e=.864)
puff((0,-.044,-.078),(.294,.291,.119),MILK,0)
for i in SIDES:
    trim((i*.259,.244,0),(.152,.107,.122),CORN,(0,0,-i*35),2)
    trim((i*.192,-.345,0),(.052,.107,.076),RED,(0,0,i*34),1)
for j in range(12):trim((.241*sin(j*TAU/12),-.044+.241*cos(j*TAU/12),-.156),.019,COCOA,n=8)
face((0,-.035,-.211),.104,.761,'sleep',offset=.001)
tube([(-.119,.094,-.184),(0,.016,-.218),(.091,.171,-.185)],.011,RED)
