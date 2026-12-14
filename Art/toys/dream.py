# Dream Parade • bandstand, midway and storybook finale
def partyhat(p=(0,.157,0),s=1,c=PERI,turn=0):
    x,y,z=p
    point(p,.381*s,.181*s,c,1,turn)
    for j in range(3):
        dx=-sin(radians(turn))*(.062+j*.075)*s
        hoop((x+dx,y+(.061+j*.075)*s,z),(.169-.033*j)*s,.017*s,[CORN,MILK,PINK][j],FELT,2,plane='xz',n=16)
    trim((x-sin(radians(turn))*.378*s,y+cos(radians(turn))*.378*s,z),.058*s,CORN)
def piano(x,y,z,count=8,width=.073,h=.23):
    for j in range(count):
        dx=x+(j+.5-count*.5)*width
        boxy((dx,y,z),(width*.951,h,.065),MILK,0,.012)
        if j%7 not in (2,6) and j<count-1:boxy((dx+width*.48,y+h*.211,z-.036),(width*.56,h*.534,.035),NIGHT,0,.007)
def bellskirt(p,r,c,mask=1):
    x,y,z=p
    lathe((x,y,z),[(-.713*r,1.03*r),(-.63*r,1.06*r),(-.54*r,r),(-.246*r,.782*r),(.426*r,.681*r),(.731*r,.471*r),(.833*r,.14*r)],c,FELT,mask,n=24)
def confetti(y,r):
    for j in range(12):
        a=TAU*j/12
        trim((sin(a)*r,y,cos(a)*r),(.026,.031,.026),[RED,CORN,MINT,LAV][j%4],n=10)

toy("drum","Rim Shot",1,"Waits patiently at the end of every joke.")
puff((0,-.067,0),(.387,.292,.391),BERRY,1,e=.531)
for i in SIDES:
    bread(-.061+i*.266,CREAM,.399,.054,0)
    hairband(-.064+i*.219,.387,CORN)
    tube([(i*.326,.409,.072),(-i*.187,.233,.122)],.019,CARAMEL,FELT)
    trim((i*.326,.409,.072),.053,CORN)
    for j in range(3):trim((i*.314,-.196+j*.133,-.207),(.052,.064,.037),CORN,n=12)
face((0,-.027,-.398),.151,.885,'happy',offset=.023)

toy("trumpet","Toot Sweet",1,"Practices indoors to share the music with everyone.")
hoop((-.076,-.067,0),(.283,.141),.052,GOLD,FELT,1,n=22)
lathe((.259,.086,0),[(-.518,.043),(-.178,.054),(.031,.116),(.143,.253)],CORN,FELT,1,n=24,rot=(0,0,-90))
trim((.411,.086,0),(.033,.236,.228),CARAMEL)
for j in range(3):
    x=-.188+j*.124
    boxy((x,.081,-.071),(.072,.351,.096),CORN,1,.032)
    trim((x,.256,-.071),(.067,.031,.048),BERRY,mask=2)
face((-.076,.089,-.129),.114,.646,'joy',offset=0)

toy("cymbal","Crash Course",0,"No indoor voice. No outdoor voice either.")
for i in SIDES:
    puff((i*.183,0,0),(.257,.331,.107),GOLD,1,(0,0,-i*13),n=24)
    trim((i*.183,.037,-.069),(.116,.128,.092),CORN,mask=2)
    hoop((i*.183,.037,-.111),.106,.025,PEACH,n=16)
    trim((i*.177,.061,-.154),(.032,.047,.024),INK)
bow((0,-.139,-.114),.727,MINT)
smile((0,-.014,-.097),.741)

toy("tambourine","Jingle Jane",0,"Has a little dance for every occasion.")
puff((0,0,0),(.374,.371,.114),CREAM,0,e=.75)
hoop((0,0,0),.357,.053,TEAL,FELT,1,n=30)
for j in range(9):
    a=TAU*j/9
    ball((.391*sin(a),.391*cos(a),-.036),(.083,.063,.054),GOLD,CHROME,2,rot=(0,0,-j*40),n=12)
face((0,.036,-.121),.137,.917,'joy',offset=.009)
star((0,-.181,-.117),.083,PINK)

toy("harmonica","Pocket Band",0,"Gets carried away during every solo.")
boxy((0,0,0),(.84,.29,.241),PERI,1,.06)
for j in range(9):
    boxy((.083*j-.33,-.042,-.129),(.052,.072,.027),INDIGO,0,.009)
for i in SIDES:
    boxy((0,.117*i,0),(.886,.079,.257),MINT,2,.036)
    trim((i*.327,.12,-.124),.021,CORN)
pupils(.061,-.152,.172,.711)
smile((0,.056,-.164),.81,c=MILK)

toy("sax","Smooth Jazz",2,"Calls every wrong note a new chord.")
tube([(-.261,.338,0),(-.094,.358,0),(-.051,.211,0),(-.187,-.226,0),(-.121,-.331,0),(.106,-.33,0),(.192,-.144,0)],[.043,.043,.059,.099,.113,.115,.1],GOLD,FELT,1,n=14)
lathe((.193,-.046,0),[(-.196,.092),(-.031,.107),(.121,.212)],CORN,FELT,1,n=18)
trim((.193,.071,0),(.192,.038,.187),CARAMEL)
for j in range(4):trim((-.056-.027*j,.16-j*.092,-.083),.039,MILK,mask=2)
face((.194,.031,-.175),.073,.518,'wink',offset=.011)

toy("grandpiano","Tinkle Toes",4,"Wears socks on all three legs.")
boxy((0,-.023,0),(.814,.414,.587),INDIGO,1,.082)
piano(0,-.119,-.314,10,.072,.165)
boxy((0,.237,.017),(.827,.097,.566),GRAPE,2,.037,-9)
for i in SIDES:
    tube([(i*.278,-.14,-.106),(i*.278,-.357,-.106)],.036,COAL,FELT)
    trim((i*.28,-.352,-.137),(.074,.063,.112),PINK)
tube([(0,-.121,.182),(0,-.354,.182)],.041,COAL,FELT)
trim((0,-.35,.187),(.073,.066,.108),PINK)
face((0,.093,-.311),.137,.79,'joy',offset=.003)
star((.304,.067,-.304),.057,CORN)

toy("harp","Hush Harp",1,"Can play a lullaby with a single loose thread.")
tube([(-.284,.281,0),(-.183,.378,0),(.29,.201,0),(-.136,-.319,0),(-.284,.281,0)],.062,CORN,FELT,1,n=12)
for j in range(5):
    x=.071*j-.17
    tube([(x,.346-j*.027,.016),(x,-.27+.067*j,.016)],.009,CREAM,n=6)
puff((0,-.263,-.037),(.291,.144,.151),MINT,2,e=.738)
face((0,-.238,-.193),.094,.633,'sleep',offset=.007)
wing(.307,.129,.046,.51)

toy("accordion","In and Out",3,"Plays a different note every time the claw squeezes.")
for j in range(-3,4):boxy((.063*j,0,0),(.056,.42-.034*(j%2),.35-.058*(j%2)),PERI if j%2 else INDIGO,1,.024)
for i in SIDES:boxy((.321*i,0,0),(.179,.479,.393),BERRY,2,.063)
for i in range(6):boxy((.324,-.146+.059*i,-.211),(.143,.049,.041),MILK,0,.011)
buttons(-.324,.142,-.211,MILK,.029,5)
face((0,.033,-.192),.101,.758,'cat',offset=.002)
feet(NIGHT,-.239,.218,-.082,.083,0)

toy("note","Treble Maker",0,"Sounds exactly like the first note of your favorite song.")
puff((-.119,-.212,0),(.235,.176,.183),GRAPE,1,(0,0,23))
tube([(.089,-.198,0),(.089,.379,0)],.051,GRAPE,FELT,1)
curve((.098,.363,0),(.388,.277,0),(.268,.067,0),.072,LAV,FELT,2)
face((-.118,-.181,-.189),.089,.627,'joy',offset=.012)
star((-.138,.129,0),.096,CORN)

toy("bell","Ding Dong",0,"Cannot keep a surprise party quiet.")
bellskirt((0,0,0),.364,CORN)
hoop((0,.329,0),.087,.031,PEACH,FELT,2,n=16)
trim((0,-.254,0),.094,COCOA)
bow((0,.26,-.181),1.01,BERRY)
face((0,.034,-.279),.112,.742,'happy',offset=.017)
hairband(-.197,.359,GOLD)
toy("maracas","Shake Pair",1,"Flatly deny any involvement in the mysterious rattling.")
for i in SIDES:
    tube([(-.091*i,-.371,0),(.167*i,.146,0)],.051,BISCUIT,FELT)
    puff((i*.186,.17,0),(.19,.261,.191),BERRY if i<0 else MINT,1 if i<0 else 2,(0,0,-i*26),taper=.111)
    face((i*.184,.194,-.194),.076,.483,'joy' if i<0 else 'wink',offset=.015)
    trim((.184*i,.307,-.139),(.119,.021,.021),CORN,(0,0,-i*23))
bow((0,-.176,-.057),.8,CORN)

toy("disco","Mirror Ball",3,"Reflects well on everyone in the room.")
puff((0,0,0),.378,PERI,1,n=24)
for j in range(-3,4):
    r=.388*cos(j*.356);y=.388*sin(j*.356)
    for i in range(13):
        if abs(j)<=1 and i in (5,6,7,8):continue
        a=i*TAU/13
        ball((r*sin(a),y,r*cos(a)),(.082*cos(j*.291),.063,.022),[AZURE,PINK,SKY,LAV,PERI][(i+j)%5],SHELL,2 if j==0 else 0,(0,i*360/13,0),n=8,e=.51)
hoop((0,.393,0),.071,.018,STEEL,CHROME,n=14)
face((0,.02,-.388),.127,.876,'cat',offset=.018)

toy("microphone","Mic Check",0,"Testing. One, two, three hundred.")
puff((0,-.177,0),(.109,.293,.101),BERRY,1,e=.723,taper=.211)
puff((0,.178,0),(.237,.236,.231),STEEL,2)
hairband(.156,.228,MILK)
face((0,.231,-.239),.103,.658,'joy',offset=.019)
button((0,-.204,-.111),.044,CORN)

toy("partycap","RSVP",0,"Arrives early and stays for the cleanup.")
partyhat((0,-.343,0),2.067,PERI)
scallops(-.342,.322,.071,CREAM,0,14)
face((0,-.124,-.328),.129,.872,'open',offset=.027)

toy("clown","Giggle Box",2,"The nose squeaks in three different languages.")
puff((0,0,0),(.351,.339,.317),MILK,0)
for i in SIDES:
    for j in range(4):trim((i*(.307+.047*sin(j*1.04)),.216-.093*j,.067),.117,[BERRY,PEACH,PINK,ROSE][j],mask=1)
    star((i*.168,.096,-.26),.105,SKY,FELT,2,turn=i*.137)
pupils(.081,-.303,.164,.889)
trim((0,.008,-.31),.083,RED)
curve((-.111,-.086,-.297),(0,-.211,-.301),(.111,-.086,-.297),.023,BERRY)
bow((0,-.312,-.108),1.362,MINT)
partyhat((.115,.282,0),.611,CORN,-18)
toy("elephant","Peanut",5,"Remembers every toy you have ever sold.")
bib('9eb5cb','none',MILK,STEEL)
for i in SIDES:
    puff((i*.371,.121,.006),(.196,.222,.104),'9eb5cb',1,n=18)
    trim((i*.408,.127,-.062),(.14,.161,.061),BLUSH)
tube([(0,.094,-.353),(0,-.084,-.432),(.099,-.159,-.443),(.196,-.111,-.453)],[.087,.067,.058,.053],STEEL,FELT,1,n=12)
for i in SIDES:point((i*.116,.018,-.332),.107,.032,MILK,0,180)
partyhat((-.083,.354,-.04),.611,RED,13)
star((-.104,.271,-.317),.074,CORN)

toy("lion","Mane Event",4,"Tries to roar. A tiny squeak comes out.")
for j in range(13):
    a=TAU*j/13
    trim((.359*sin(a),.326*cos(a),.038),(.148,.16,.187),CARAMEL,(0,0,-j*360/13),2)
puff((0,.011,-.083),(.352,.308,.274),CORN)
roundears(.283,.237,-.08,.096,GOLD,BISCUIT)
pupils(.082,-.331,.148,.943)
snout((0,.002,-.342),1.124,MILK,COCOA)
whiskers(0,.008,-.353,.84)
bow((0,-.29,-.251),1.038,BERRY)
crown(0,.382,-.071,.643)

toy("tiger","Stripe Show",3,"Has a second set of stripes for special occasions.")
bib('fe9e35','none',MILK)
roundears(.319,.266,-.052,.123,'fe9e35',MILK)
stripes(COAL,.132)
snout((0,.052,-.376),1.069,MILK)
whiskers(0,.021,-.35,.907)
for i in SIDES:
    trim((i*.352,-.114,-.148),(.114,.141,.116),GOLD,mask=1)
    for j in range(2):trim((i*.309,.05+.078*j,-.247),(.078,.022,.027),COAL,(0,-i*26,-i*15))
ringtail((.284,.114,.219),.157,.043,CARAMEL,2)

toy("monkey","Encore",2,"Claps with all four hands and a tail.")
bib(CARAMEL,'none',CREAM)
roundears(.159,.363,-.008,.146,HONEY,OAT)
for i in SIDES:trim((i*.112,.131,-.28),(.161,.162,.086),OAT)
pupils(.144,-.367,.132,.857)
trim((0,.038,-.326),(.196,.117,.081),OAT)
smile((0,.035,-.411),1.059)
ringtail((.278,-.112,.066),.184,.036,COCOA,2)
cap((0,.36,0),.836,RED);bow((0,-.127,-.316),.849,RED)

toy("giraffe","Top Shelf",4,"The only one who knows what is above the feed hatch.")
puff((0,-.219,.046),(.302,.218,.284),CORN)
puff((0,.03,0),(.133,.279,.164),CORN)
puff((0,.229,-.077),(.289,.216,.271),CORN)
trim((0,.146,-.31),(.192,.096,.071),OAT)
pupils(.28,-.326,.125,.943)
for i in SIDES:
    trim((i*.077,.169,-.38),(.014,.021,.011),COCOA)
    trim((.273*i,.334,-.009),(.1,.049,.067),GOLD,(0,0,24*i),1)
    tube([(.119*i,.369,0),(.139*i,.512,0)],.025,BISCUIT,FELT)
    trim((.139*i,.513,0),.048,COCOA)
    for j in range(3):trim((i*(.142+.05*j),-.236+.031*j,-.206+.035*j),.044,HONEY,mask=2)
feet(CARAMEL,-.354,.144,-.147,.072,2)

toy("roo","Carry On",3,"The passenger insisted on a window seat.")
bib('d79751','none',CREAM)
for i in SIDES:
    trim((i*.193,.389,0),(.076,.197,.061),CARAMEL,(0,0,-i*21),1)
    trim((i*.209,.432,-.041),(.043,.124,.036),BLUSH,(0,0,-i*21))
snout((0,.064,-.354),.98,CREAM,COCOA)
puff((0,-.169,-.26),(.143,.126,.116),BISCUIT,2,n=16)
roundears(-.073,.108,-.269,.044,BISCUIT,PINK)
pupils(-.162,-.367,.049,.405)
trim((0,-.274,-.251),(.183,.106,.11),OAT)

toy("zebra","Crosswalk",2,"Stops traffic whenever the parade comes through.")
bib(WHT,'none',WHT,COAL)
kitty(.333,.202,-.043,.129,WHT)
tuft((0,.377,-.085),1.312,COAL)
stripes(NIGHT,.144)
trim((0,.021,-.353),(.191,.114,.098),STEEL)
for i in SIDES:
    trim((i*.076,.038,-.453),(.023,.014,.009),DARK)
    for j in range(3):trim((i*.276,.151-.074*j,-.263),(.093,.027,.024),COAL,(0,-i*26,i*25))
bow((0,-.148,-.283),.884,BERRY)

toy("hippo","Tutu Tons",4,"The stage crew asked for one less grand jeté.")
bib('9c96cd','none',LAV)
pupils(.188,-.363,.171,1.116)
roundears(.332,.234,-.039,.089,LAV,PINK)
puff((0,.029,-.291),(.303,.168,.172),'beafe5',1,e=.823)
for i in SIDES:
    trim((i*.119,.081,-.454),(.029,.021,.012),INDIGO)
    boxy((i*.099,-.114,-.41),(.064,.066,.041),MILK,0,.015)
scallops(-.217,.314,(.146,.062,.127),PINK,2,14)
bow((.204,.321,-.229),.88,BERRY)

toy("peacock","Fan Favorite",3,"Unfolds the tail every time a camera comes out.")
for j in range(-3,4):
    a=j*.523
    x,y=.31*sin(a),.316*cos(a)
    trim((x,y,.136),(.136,.25,.098),TEAL,(0,0,-30*j),2)
    trim((1.364*x,1.36*y,.063),(.081,.096,.034),CORN)
    trim((1.37*x,1.36*y,.034),(.056,.068,.021),BLUE)
puff((0,-.15,0),(.249,.26,.234),AZURE)
puff((0,.076,-.147),.196,BLUE)
pupils(.121,-.326,.073,.595)
trim((0,.057,-.346),(.063,.036,.04),GOLD)
tuft((0,.249,-.162),.72,MINT)
feet(GOLD,-.347,.111,-.103,.064,0)

toy("carousel","Roundabout",5,"Took a whole lap to catch up with itself.")
puff((0,-.056,.01),(.408,.196,.208),WHT)
puff((-.217,.134,0),(.129,.203,.158),WHT,1,(0,0,18))
puff((-.277,.25,-.051),(.193,.136,.149),WHT)
trim((-.394,.21,-.097),(.124,.088,.103),BLUSH)
trim((-.23,.277,-.206),(.024,.031,.018),INK)
trim((-.328,.391,.017),(.044,.103,.048),WHT,mask=1)
for j in range(4):trim((-.082-j*.032,.068+j*.083,.047),(.071,.084,.106),PINK,mask=2)
for i in SIDES:
    for j in SIDES:boxy((i*.233,-.26,.114*j),(.083,.236,.086),MILK,1,.032,-i*11)
tube([(0,-.474,.079),(0,.49,.079)],.031,GOLD,CHROME)
trim((0,.041,-.014),(.123,.104,.221),RED)
star((.013,.479,.079),.076,CORN)
tube([(.311,.032,0),(.444,-.061,.041),(.482,-.214,0)],[.047,.076,.052],PINK,FELT,2)

toy("buggy","Tiny Car",2,"Seats twelve clowns if everyone breathes in.")
boxy((0,-.097,0),(.749,.281,.469),BERRY,1,.109)
puff((0,.081,0),(.261,.233,.204),SKY,2,e=.697)
for j in SIDES:wheel(.223,-.196,.202*j,.123)
for i in SIDES:
    trim((i*.282,-.048,-.221),.066,CORN)
    trim((i*.241,-.186,-.312),.042,STEEL)
face((0,.116,-.203),.094,.692,'joy',offset=.013)
radio_mast(.286,.019,0,.209,.074,GOLD)
bloom((.362,.231,-.016),.086,MILK)

toy("ferris","Sky Circle",4,"Everybody gets a turn at the top.")
hoop((0,.051,0),.37,.043,BERRY,FELT,1,n=29)
for j in range(8):
    a=j*TAU/8;p=(.369*sin(a),.051+.369*cos(a),-.039)
    tube([(0,.051,0),p],.014,CORN,FELT)
    boxy(p,(.142,.119,.144),[MINT,GOLD,LAV,PEACH][j%4],2 if j%2 else 0,.031)
    trim((p[0],p[1]+.02,-.102),(.044,.027,.018),MILK)
for i in SIDES:tube([(i*.238,-.401,.071),(0,.063,.071)],.031,TEAL,FELT)
boxy((0,-.409,.048),(.633,.078,.246),TEAL,2,.038)
puff((0,.054,-.051),.153,CORN,0)
face((0,.073,-.209),.066,.477,'joy',offset=.009)
toy("bigtop","Big Top",3,"A three-ring circus with room for one more.")
lathe((0,0,0),[(-.351,.376),(.061,.336)],MILK,FELT,0,n=24)
for j in range(12):
    a=TAU*j/12
    trim((.344*sin(a),-.146,.344*cos(a)),(.056,.224,.028),RED,(0,j*30,0),1,e=.458)
point((0,.021,0),.361,.446,BERRY,1)
scallops(.027,.386,.067,CORN,2,15)
tube([(0,.299,0),(0,.498,0)],.012,COCOA)
boxy((.094,.437,0),(.193,.099,.031),MINT,2,.014)
face((0,-.082,-.383),.132,.824,'joy',offset=.01)

toy("tickets","Roll Call",0,"Ticket number one is still somewhere in the middle.")
puff((-.042,.034,0),(.324,.346,.264),BERRY,1,e=.641)
hoop((-.042,.034,-.249),.24,.022,MILK,FELT,n=22)
for j in range(12):
    a=TAU*j/12
    trim((-.042+.279*sin(a),.034+.302*cos(a),-.219),.013,WHT,n=8)
boxy((.201,-.249,.033),(.473,.137,.425),PINK,2,.031,2)
face((-.042,.062,-.271),.121,.812,'wink',offset=.004)

toy("balloondog","Squeaky",1,"Sits. Stays. Floats away.")
for i in SIDES:
    for j in SIDES:ball((i*.171,-.179,j*.09),(.088,.189,.083),PINK,SHELL,1,(0,0,11*i))
    ball((-.224+.056*i,.304,.003),(.079,.162,.077),ROSE,SHELL,2,(0,0,-i*24))
ball((0,-.019,0),(.272,.102,.108),PINK,SHELL,1)
ball((-.191,.101,0),(.123,.17,.131),BERRY,SHELL,1)
ball((-.306,.163,-.031),(.174,.099,.106),PINK,SHELL,1)
ball((.277,.121,0),(.074,.199,.087),PINK,SHELL,1,(0,0,-39))
trim((-.461,.16,-.033),.044,COAL)
trim((-.233,.178,-.124),.024,INK)
bow((-.16,.026,-.117),.551,MINT)

toy("floss","Cloud Candy",1,"Occasionally mistaken for a very sticky weather system.")
point((0,.146,0),.636,.151,OAT,0,180)
for j in range(9):
    a=TAU*j/9
    puff((.173*sin(a),.132+.229*cos(a),.031),.164,[LAV,PINK,BLUSH][j%3],1 if j%2 else 2,n=16)
puff((0,.137,-.087),.251,PINK)
face((0,.16,-.342),.113,.721,'joy',offset=.026)
star((-.204,.284,-.147),.09,CORN,depth=.311)

toy("pinata","Candy Camper",3,"Spills confetti whenever somebody hugs too hard.")
boxy((0,-.087,0),(.577,.294,.314),MINT,1,.086)
boxy((-.202,.112,0),(.218,.346,.261),PINK,2,.064)
boxy((-.294,.222,0),(.318,.196,.276),CORN,0,.066)
for i in SIDES:
    for t in SIDES:boxy((.183*i,-.262,.084*t),(.112,.249,.118),PERI,1,.029)
    point((-.207+.056*i,.281,0),.166,.056,PERI,1,-i*22)
for j,c in enumerate((BERRY,CORN,SKY,GRAPE)):
    for k in range(7):
        trim((k*.074-.221,-.181+j*.061,-.154),(.046,.071,.034),c,(0,0,13),n=10)
    trim((.329,.008-j*.068,0),(.093,.053,.064),c,(0,0,-24))
face((-.311,.237,-.153),.062,.457,'happy',offset=.009)

toy("magichat","Hat Trick",2,"The rabbit was in charge of the trick all along.")
puff((0,-.148,0),(.304,.243,.298),INDIGO,1,e=.614)
bread(.037,NIGHT,.451,.052,0)
bands(-.09,.304,[BERRY,RED],.026,.047)
star((0,-.164,-.314),.084,CORN)
puff((0,.149,0),(.227,.159,.203),WHT,0)
for i in SIDES:
    puff((.094*i,.33,.029),(.071,.174,.067),WHT,0,(0,0,-i*13),n=16)
    trim((.103*i,.368,-.017),(.033,.105,.034),PINK,(0,0,-i*13))
face((0,.162,-.209),.089,.628,'cat',offset=.019)

toy("magicstar","Wish Stick",0,"Grants any wish involving a small amount of glitter.")
tube([(-.261,-.448,0),(.102,.139,0)],.044,LAV,FELT,1)
star((.109,.157,0),.323,CORN,FELT,2,depth=.518)
face((.112,.181,-.176),.079,.581,'wink',offset=.009)
bow((-.037,-.097,-.036),.89,BERRY)
star((-.251,.249,0),.061,MILK,BULB,points=4)

toy("wizard","Pocket Merlin",2,"Accidentally turned his laundry into a flock of doves.")
bellskirt((0,-.157,0),.293,INDIGO)
puff((0,.119,-.036),(.271,.22,.235),OAT,0)
puff((0,-.099,-.197),(.23,.224,.108),WHT,0,taper=.319)
pupils(.136,-.257,.117,.816)
trim((0,.066,-.267),.053,BLUSH)
bread(.234,GRAPE,.363,.053,2)
point((0,.211,0),.346,.234,PERI,1,17)
star((-.081,.344,-.161),.076,CORN)
feet(COCOA,-.369,.162,-.121,.071,0)
toy("fairy","Petal Post",2,"Delivers invitations in envelopes made of leaves.")
bellskirt((0,-.131,0),.236,PINK)
puff((0,.129,0),(.254,.239,.227),OAT,0)
puff((0,.246,.043),(.277,.213,.241),CORN,2)
face((0,.117,-.237),.111,.707,'joy',offset=.017)
wing(.296,.071,.044,.972,MINT)
for i in SIDES:
    trim((i*.234,.099,.018),(.087,.181,.109),GOLD)
    leaf((.119*i,-.169,-.138),.87,i*27,LEAF)
feet(PEACH,-.31,.108,-.021,.073,0)
bloom((-.158,.313,-.164),.118,BERRY)

toy("ghost","Boo Hoo",0,"Says excuse me before walking through a wall.")
puff((0,.017,0),(.323,.357,.296),WHT,1,taper=-.199,e=.76)
scallops(-.241,.269,(.104,.137,.081),WHT,1,9)
flippers(.326,-.027,0,WHT,1,.806,58)
face((0,.071,-.309),.149,.984,'open',offset=.021)
bow((.182,.263,-.142),.846,PINK)

toy("gryphon","Goldwing",4,"Eagle in front, lion in back, butter in the middle.")
bib(OAT,'none',MILK,CORN)
puff((0,.145,-.033),(.366,.288,.353),MILK,1)
pupils(.199,-.375,.137,.956)
trim((0,.106,-.367),(.091,.083,.133),GOLD,taper=.307)
for i in SIDES:
    trim((i*.149,.26,-.303),(.082,.018,.019),HONEY,(0,-i*14,18*i))
    for j in range(3):trim((i*(.352+.037*j),.043+.057*j,.025),(.063,.214,.109),[CARAMEL,BISCUIT,CREAM][j],(0,0,-i*29),2)
tuft((0,.383,-.003),1.177,GOLD)
for j in (-1,0,1):trim((j*.101,-.056-.052*(1-abs(j)),-.268),(.051,.104,.046),MILK,(0,0,j*19))

toy("castle","Dream Keep",5,"The drawbridge goes up for naps and down for cake.")
boxy((0,-.166,0),(.741,.399,.531),BLUSH,1,.091)
for i in (-1,0,1):
    x=.278*i;y=.104-.137*abs(i)
    boxy((x,y,0),(.239,.466,.349),CREAM,0,.069)
    point((x,y+.181,0),.241,.17,PERI if i else BERRY,2)
    boxy((x,y+.061,-.173),(.066,.111,.039),GOLD,0,.019)
face((0,-.084,-.272),.148,.886,'happy',offset=.003)
boxy((0,-.265,-.266),(.144,.179,.041),GRAPE,0,.02)
star((0,.55,0),.074,CORN,BULB)

toy("crown","Spare Heir",0,"Handles royal business while the king is asleep.")
puff((0,-.083,0),(.349,.216,.338),GOLD,1,e=.733)
for i in range(7):
    a=TAU*i/7
    x,z=.274*sin(a),.264*cos(a)
    point((x,.026,z),.271,.136,CORN,1)
    trim((x,.298,z),.053,[PINK,SKY,MINT][i%3],mask=2)
bands(-.227,.311,[MILK,BERRY],.039,.052)
face((0,-.054,-.353),.144,.886,'wink',offset=.016)

toy("slipper","Midnight Shoe",1,"Dropped at the ball. Picked up at the arcade.")
puff((.094,-.118,0),(.371,.153,.214),SKY,1,e=.747)
puff((-.21,-.009,0),(.198,.173,.211),SKY)
trim((-.236,-.223,0),(.093,.169,.111),PERI,mask=2)
hoop((-.177,.207,0),(.193,.181),.044,AZURE,FELT,1,plane='xz')
tube([(-.343,.21,0),(-.353,-.03,0)],.043,AZURE,FELT,1)
bow((.207,.037,-.078),.946,LAV)
face((.119,-.098,-.228),.126,.707,'sleep',offset=.017)

toy("swan","Lake Queen",1,"Only swims in circles when the orchestra is playing.")
puff((0,-.19,.014),(.397,.214,.319),WHT)
tube([(0,-.168,-.171),(-.177,-.008,-.086),(-.143,.198,-.059),(.009,.256,-.078)],[.123,.091,.074,.098],WHT,FELT,1,n=16)
puff((.066,.228,-.149),(.178,.161,.168),MILK,1,n=18)
for i in SIDES:
    for j in range(3):trim((i*(.237+.032*j),-.069+.041*j,.079),(.098,.152,.199),[PINK,BLUSH,WHT][j],(14,0,-i*(26+9*j)),2)
    trim((.066+i*.071,.246,-.303),(.019,.026,.017),INK)
trim((.074,.19,-.323),(.082,.032,.104),PEACH)
crown(.037,.391,-.108,.512)

toy("littleclaw","Claw Jr.",2,"Dreams of growing up and winning a claw of its own.")
puff((0,.182,0),(.284,.201,.276),MILK,1,e=.751)
hairband(.079,.261,RED)
hoop((0,.418,0),.096,.032,STEEL,FELT,n=15)
face((0,.209,-.277),.104,.642,'joy',offset=.013)
for j in range(3):
    a=TAU*j/3
    pts=[]
    for k in range(11):
        t=k/10;r=.179+.194*sin(t*pi*.91)
        pts.append((r*sin(a),.054-.401*t,r*cos(a)))
    tube(pts,.046,TEAL,FELT,2,n=10)
    trim(pts[-1],.078,PEACH)
    trim(pts[0],.077,MINT)
star((0,-.191,0),.179,CORN,depth=.601)
