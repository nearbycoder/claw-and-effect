# Cotton Cove • farmyard, fruit stand and a very small weather forecast
toy("honeybee","Humbug",0,"Sings the same six notes all summer. Very loudly.")
puff((0,-.044,.035),(.351,.327,.438),CORN)
for z,r in ((.138,.318),(.274,.249)):
    hoop((0,-.038,z),r,.046,COCOA,FELT,plane='xy',n=20)
face((0,.016,-.403),.142,.89,'joy',offset=.034)
for i in SIDES:
    puff((i*.24,.219,.142),(.15,.238,.075),WHT,0,(28,0,-i*33),n=16)
    curve((i*.109,.218,-.15),(i*.129,.371,-.15),(i*.212,.388,-.15),.015,CHOC)
    trim((i*.213,.388,-.15),.048,COCOA)
point((0,-.039,.391),.133,.066,CHOC).rotation_euler[0]=pi/2

toy("tabby","Marmalade",1,"Purrs whenever the coin counter rolls over.")
bib('ee9955','cat');kitty(.35,.238,-.055,.171,'ee9955')
whiskers(0,.094,-.361,.91);stripes('ba5532',.135)
ringtail((.272,.015,.17),.162,.059,'ef9341')
bow((0,-.097,-.292),.89,TEAL)

toy("sheepdog","Duffle",3,"Rounds up stray socks and the occasional sheep.")
bib('e6c6a1','none');snout((0,.058,-.353),1.09)
for i in SIDES:
    puff((i*.347,.095,-.095),(.149,.242,.173),COCOA,2,(12,0,-i*26),n=18)
for j in range(-2,3):trim((j*.089,.315-.012*j*j,-.191),(.096,.112,.105),OAT)
eye_patch('ad724d',.164,.136,-.33)
bow((0,-.116,-.29),1,RED)

toy("panda","Bao Wow",4,"Refuses to be photographed without a snack.")
bib(WHT,'none',WHT,NIGHT);roundears(.348,.271,-.03,.134,NIGHT,COCOA,0)
eye_patch('534459',.163,.131,-.341,32);pupils(.136,-.368,.163,1.08)
snout((0,.056,-.358),.89,WHT,INK)
flippers(.303,-.136,-.211,NIGHT,0,.89,-41)
tube([(-.304,-.278,-.307),(.394,-.042,-.343)],.032,LEAF,FELT,2)
leaf((.334,.021,-.336),.67,28)
leaf((.412,-.088,-.338),.55,-59)

toy("lamb","Woolly June",2,"Practices counting people before bed.")
puff((0,0,.037),(.386,.381,.353),WHT)
for j in range(12):
    a=j*TAU/12
    trim((sin(a)*.32,cos(a)*.311,-.063),(.124,.135,.178),WHT,mask=1)
puff((0,.018,-.20),(.29,.257,.191),OAT,0)
face((0,.064,-.392),.124,.81,'sleep')
flippers(.388,.123,-.054,OAT,0,.75,69)
feet(COCOA,-.361,.185,-.16,.082,0)
bloom((-.2,.302,-.238),.116,PINK)

toy("shiba","Loaf Guard",5,"Guards the bakery. Suspiciously smells like bread.")
puff((0,-.048,0),(.491,.39,.405),CARAMEL,1,e=.76,n=28)
kitty(.29,.29,-.031,.188,CARAMEL)
for i in SIDES:
    trim((i*.2,-.118,-.325),(.244,.174,.104),MILK,n=20)
    trim((i*.204,.174,-.369),(.071,.028,.025),MILK)
pupils(.079,-.399,.207)
snout((0,-.06,-.413),1.27,MILK,INK)
feet(MILK,-.34,.24,-.221,.111,0)
ringtail((.313,.204,.293),.128,.067,OAT)
trim((.02,-.138,-.482),(.038,.062,.016),BERRY)

toy("hamster","Cheeks",0,"Stored enough sunflower seeds for three winters.")
bib(BISCUIT,'cat');roundears(.34,.226,-.05,.101,BISCUIT,ROSE)
for i in SIDES:trim((i*.226,.019,-.281),(.146,.107,.098),MILK)
flippers(.122,-.155,-.281,OAT,0,.6,-46)
puff((0,-.144,-.338),(.078,.141,.044),COCOA,2,taper=-.29,n=14)
trim((0,-.14,-.374),(.014,.11,.01),OAT)

toy("cow","Milkshake",3,"The bell is set to silent during naps.")
bib(MILK,'none',MILK,NIGHT)
for i in SIDES:
    point((i*.212,.287,.01),.182,.079,CORN,2,-12*i)
    trim((i*.369,.256,0),(.151,.074,.093),NIGHT,(0,0,i*21))
    trim((.065*i,.024,-.443),(.02,.031,.01),'b66268')
puff((0,.025,-.35),(.187,.106,.1),BLUSH,0,n=18)
trim((-.207,.235,-.279),(.113,.106,.061),COAL,(0,13,15))
pupils(.13,-.357)
hoop((0,-.091,0),(.316,.282),.026,RED,FELT,plane='xz')
trim((0,-.155,-.302),.067,GOLD)

toy("goat","Receipt Eater",2,"A great way to get out of doing your taxes.")
bib('e8d0ad','none',CREAM,COCOA)
for i in SIDES:
    tube([(i*.18,.272,0),(i*.212,.471,.048),(i*.17,.533,.126)],[.094,.056,.011],COCOA,FELT)
    trim((i*.37,.183,-.074),(.144,.074,.082),OAT,(0,0,-i*14))
trim((0,-.067,-.324),(.103,.131,.062),MILK,taper=.32)
snout((0,.063,-.362),.99,OAT,CHOC)
tuft((0,.361,-.155),.78,WHT)

toy("hen","Hen Solo",3,"Insists the egg came first. Has the photos to prove it.")
bird(WHT,'ed872d',wings=CREAM)
for j in (-1,0,1):
    trim((j*.083,.413-.027*abs(j),0),(.071,.115,.071),RED,(0,0,-j*19))
trim((0,-.023,-.355),(.052,.078,.023),RED)
for j in range(3):trim((0,.024+j*.076,.322),(.119,.062,.177),[BISCUIT,CREAM,WHT][j],(-22,0,0))

toy("nest","Egg Council",1,"Three votes for breakfast. One vote to adjourn.")
puff((0,-.125,0),(.45,.227,.405),BISCUIT,1,e=.8)
for i in range(4):
    hoop((0,.015-i*.068,0),(.421-i*.009,.371-i*.01),.032,[HONEY,CARAMEL][i%2],FELT,plane='xz',n=18)
for x,y,z,col,m in ((-.207,.137,-.081,MILK,'wink'),(.18,.125,-.078,'cce8d4','joy'),(0,.198,.135,BLUSH,'sleep')):
    puff((x,y,z),(.176,.229,.162),col,0,taper=-.18,n=16)
    face((x,y+.017,z-.163),.067,.45,m,offset=.012)

toy("chick","Peep Show",0,"Hatched halfway through the opening credits.")
bird(CORN,GOLD,belly='fff0ad',wings='ffb83e')
tuft((0,.407,0),.66,GOLD)
lathe((0,0,0),[(-.423,.156),(-.36,.301),(-.209,.385),(-.166,.393)],WHT,FELT,0,n=22)
scallops(-.161,.349,(.124,.082,.053),WHT,count=10)

toy("corgi","Shortcake",2,"Climbed an entire stair this morning.")
bib(CARAMEL,'none',MILK,MILK)
kitty(.344,.274,-.049,.209,CARAMEL)
trim((0,.187,-.306),(.078,.18,.07),MILK,taper=-.34)
snout((0,.057,-.36),1.08)
flippers(.305,-.173,-.123,CARAMEL,s=.78)
trim((0,-.009,-.43),(.035,.053,.02),PINK)
bow((-.257,.305,-.205),.69,SKY)

toy("pony","Pony Express",4,"Delivers postcards that still smell of hay.")
bib('c77b50','none',OAT,COCOA)
kitty(.363,.206,-.004,.129,'c77b50')
for j in range(5):
    trim((-.11+j*.064,.373-abs(j-2)*.025,-.199),(.072,.141,.076),COCOA,(0,0,35),2)
puff((0,.005,-.347),(.226,.133,.118),OAT,0,e=.88,n=18)
for i in SIDES:trim((.094*i,.039,-.456),(.028,.019,.013),COCOA)
smile((0,-.012,-.467),.8)
tube([(.27,-.028,.196),(.41,.024,.334),(.486,-.202,.267)],[.068,.108,.062],COCOA,FELT,2)

toy("donkey","Hee Haw",3,"Can hear the change machine from two towns over.")
bib('9c9eaa','none',MILK,NIGHT)
for i in SIDES:
    puff((i*.206,.385,.005),(.104,.236,.075),'9c9eaa',1,(6,0,-i*21),n=16)
    trim((i*.231,.434,-.047),(.066,.139,.034),PINK,(6,0,-i*21))
tuft((0,.369,-.109),.96,NIGHT)
snout((0,.016,-.355),1.38,CREAM)
for i in SIDES:boxy((i*.029,-.085,-.416),(.051,.064,.035),WHT,0,.012)

toy("koala","Gumdrop",2,"Has a full-time job as a bookmark.")
bib('a4b2bd','none')
roundears(.267,.34,.017,.179,'a4b2bd',MILK)
trim((0,.098,-.376),(.092,.113,.048),COAL,e=.78)
smile((0,.007,-.36),.65,True)
flippers(.278,-.122,-.195,'a4b2bd',1,.84,-29)
tube([(-.092,-.318,-.308),(.321,-.004,-.287)],.016,HONEY)
for i in range(4):leaf((i*.085,-.231+i*.061,-.316),.56,-52 if i%2 else 20,TEAL)

toy("alpaca","Fluff Tax",5,"Charges one hug to cross the bridge.")
puff((0,-.194,.046),(.417,.238,.368),MILK)
puff((0,.118,-.086),(.248,.304,.262),MILK)
puff((0,.248,-.128),(.312,.231,.281),OAT,0)
kitty(.444,.166,-.099,.13,MILK)
for j in range(-2,3):trim((j*.084,.437-.018*j*j,-.217),.089,WHT,mask=1)
face((0,.255,-.405),.134,.79,'cat')
feet(OAT,-.376,.215,-.141,.083,0)
hoop((0,.029,-.082),.252,.059,MINT,FELT,2,plane='xz')
trim((.173,-.09,-.277),(.076,.153,.064),MINT,(0,0,31),2)
bloom((-.18,.419,-.294),.087,BERRY)

toy("mouse","Crumb",0,"Rents a shoebox just behind the token slot.")
bib('adb0bf','cat',MILK,BLUSH);roundears(.327,.284,-.047,.166,'adb0bf',BLUSH)
whiskers(0,.102,-.377,.98)
trim((0,.112,-.392),(.031,.024,.021),ROSE)
ringtail((.316,-.018,.236),.17,.022,ROSE,0)
boxy((0,-.171,-.28),(.263,.174,.159),CORN,2,.034,18)
for x,y in ((-.066,-.19),(.008,-.147),(.078,-.18)):trim((x,y,-.36),(.022,.022,.009),CARAMEL)

toy("piggybank","Penny Pincher",1,"A little rattly since the last upgrade.")
puff((0,-.025,0),(.421,.35,.461),PINK,1,e=.93)
kitty(.259,.23,-.08,.122,PINK)
feet(BERRY,-.32,.218,-.17,.082,2);feet(BERRY,-.32,.218,.206,.082,2)
pupils(.047,-.416,.166)
trim((0,-.043,-.434),(.135,.094,.053),ROSE,e=.78)
for t in SIDES:trim((t*.05,-.041,-.486),(.018,.029,.01),COCOA)
boxy((0,.315,.048),(.261,.018,.041),COCOA,0,.008)
ball((0,.36,.048),(.099,.096,.018),GOLD,CHROME)
ringtail((.342,.031,.31),.082,.018,ROSE,2)

toy("goose","Loose Goose",4,"Honked once and every bulb in the cabinet lit up.")
puff((0,-.171,.026),(.392,.267,.424),WHT)
tube([(-.078,-.109,-.058),(-.158,.127,0),(-.018,.321,-.03)],[.168,.133,.128],WHT,FELT,1,n=16)
puff((0,.268,-.122),(.259,.23,.257),WHT)
pupils(.302,-.351,.119,.84)
trim((0,.228,-.391),(.153,.058,.132),GOLD)
flippers(.314,-.12,.068,CREAM,2,.96,43)
feet(GOLD,-.37,.183,-.141,.076,0)
bow((-.09,.042,-.118),1,BERRY)
toy("melon","Water Wedge",3,"Wears a striped life jacket to every picnic.")
for i,col in enumerate((TEAL,LIME,MILK,BERRY)):
    r=.484-.026*i
    ball((0,-.01,-.02*i),(r,.334-.014*i,.308),col,FELT,1 if i==3 else 0,n=24,taper=.72)
for x in range(-2,3):trim((x*.119,.161-.016*abs(x),-.378+.018*x*x),(.017,.038,.017),INK,(0,0,-x*16))
face((0,.046,-.386),.141,.9,'happy',offset=.02)

toy("orange","Clementiny",0,"Only rolls downhill when somebody is watching.")
eggplant('ff9036','joy',(.409,.376,.399))
stem((0,.342,0))
for j in range(6):trim((.184*sin(TAU*j/6),.33,.187*cos(TAU*j/6)),.016,GOLD)

toy("lemon","Sour Note",1,"Makes eye contact while you eat a lemon drop.")
eggplant('ffde3f','wink',(.452,.323,.339))
for i in SIDES:trim((i*.416,0,0),(.107,.088,.091),CORN,mask=1)
leaf((-.293,.262,.025),1.2,52)

toy("peach","Peach Fuzz",1,"Carries a tiny comb for emergencies.")
for i in SIDES:puff((i*.136,.004,0),(.306,.384,.366),'ff9b87',1,taper=.137)
face((0,.018,-.358),.166,.89,'cat',offset=-.009)
for i in SIDES:leaf((i*.146,.357,.026),1.17,-i*58)

toy("tomato","Toma Toes",0,"Botanically a fruit. Emotionally a soup.")
eggplant(RED,'open',(.431,.342,.397))
for j in range(5):
    a=TAU*j/5
    trim((.129*sin(a),.32,.12*cos(a)),(.068,.035,.163),LEAF,(11,j*72,0),2)
trim((0,.368,0),(.043,.098,.041),LEAF,(0,0,-16),2)
feet('de3f39',-.298,.181,-.12,.074,1)

toy("corn","Kernel Pop",2,"Stops telling jokes when the pan gets hot.")
puff((0,.001,0),(.266,.449,.261),GOLD,1,taper=-.17)
for j in range(7):
    a=(j-3)*.699;r=.244-.009*j
    for i in range(10):
        if 2<=j<=4 and 4<=i<=6:continue
        u=TAU*i/10
        trim((sin(u)*r*cos(a*.51),(j-3)*.104,cos(u)*r*cos(a*.51)),(.073,.067,.05),CORN,(0,i*36,0),1,10,e=.74)
for i in SIDES:puff((i*.207,-.196,.034),(.114,.329,.185),LEAF,2,(0,0,-i*29),taper=-.31,n=18)
face((0,.05,-.266),.124,.84,'joy',offset=.025)

toy("turnip","Turnip Tim",1,"Thinks every claw is a garden fork.")
puff((0,-.062,0),(.341,.343,.326),MILK,1,taper=.31)
puff((0,.116,0),(.36,.173,.344),GRAPE,2)
for i in (-1,0,1):leaf((i*.104,.337,0),1.24,-i*37)
face((0,-.022,-.327),.132,.83,'happy')
curve((0,-.351,0),(-.086,-.428,0),(.054,-.511,0),.032,MILK)

toy("grapes","Bunch Club",3,"Always asks for a group discount.")
for j in range(3):
    for k in range(3-j):
        x=(k-1+j*.5)*.253
        puff((x,.161-j*.217,-.081),.186,'9f76db',1,n=18)
        trim((x,.19-j*.217,.141),.167,'795db5',mask=2)
stem((0,.304,.027),1.23)
face((0,.189,-.279),.23,.91,'joy',offset=-.008)
pupils(.195,-.282,.23,.849,MILK)

toy("banana","Slip Hazard",1,"Voted most likely to cause a dramatic entrance.")
pts=[(.483*sin(.2*j-.999),.55-.85*cos(.2*j-.999),0) for j in range(11)]
tube(pts,[.042,.122,.158,.185,.195,.204,.193,.176,.149,.11,.055],CORN,FELT,1,n=16)
for p in (pts[0],pts[-1]):trim(p,(.064,.078,.062),COCOA)
face((0,-.228,-.193),.14,.82,'wink',offset=.012)
leaf((.397,.154,0),.91,-18)

toy("berry","Pipberry",0,"Has exactly one seed for every secret.")
eggplant('f44556','joy',(.354,.387,.327),-.023,.293)
for row in range(4):
    for i in range(11):
        if row in (1,2) and 4<=i<=7:continue
        a=TAU*(i+.5*(row%2))/11
        r=(.196,.303,.35,.344)[row]
        trim((sin(a)*r,-.303+.154*row,r*cos(a)),(.015,.026,.015),MILK,n=8)
for i in (-1,0,1):leaf((i*.121,.336,-.046),.935,-i*61)

toy("twins","Cherry Chat",2,"These two have a shared phone plan.")
for i in SIDES:
    x=.229*i
    puff((x,-.153,0),(.238,.241,.264),BERRY if i>0 else RED,1)
    face((x,-.114,-.263),.092,.58,'sleep' if i<0 else 'joy',offset=.016)
    curve((x,.052,0),(x,.281,0),(0,.407,0),.024,TEAL)
leaf((.106,.396,0),1,-67)

toy("pear","Pear Pressure",2,"Agreed to wear the bow tie on a dare.")
eggplant(LIME,'cat',(.377,.423,.373),-.031,-.354)
stem((0,.353,0),.97,21);bow((0,-.116,-.39),.741,GRAPE)

toy("pineapple","Crown Jewel",4,"Claims to be royalty on the strength of a haircut.")
puff((0,-.088,0),(.371,.386,.356),GOLD,1,e=.84)
for j in range(5):
    h=-.359+j*.128;r=(.304,.357,.37,.353,.318)[j]
    for k in range(11):
        if j in (2,3) and 4<=k<=7:continue
        a=(k+(j%2)*.5)*TAU/11
        trim((sin(a)*r,h,cos(a)*r),(.083,.078,.03),CORN,(0,a*180/pi,43),1,10,e=.68)
for i in range(-2,3):leaf((i*.093,.35-.026*abs(i),.04*abs(i)),1.45,-i*21,[LEAF,TEAL][i%2])
face((0,.018,-.373),.157,.9,'open')

toy("kiwi","Fuzzy Slice",0,"A fruit that remembers being a bird.")
puff((0,0,.027),(.397,.389,.279),HONEY,0)
puff((0,0,-.092),(.353,.348,.217),PISTACHIO,1)
trim((0,.019,-.266),(.126,.134,.06),MILK)
for j in range(17):
    a=TAU*j/17
    trim((sin(a)*.249,cos(a)*.246,-.248),(.011,.026,.011),INK,(0,0,-360*j/17),n=8)
face((0,.038,-.319),.134,.77,'happy',offset=.016)

toy("peas","Pod Squad",1,"Carpools to the freezer.")
puff((0,-.014,.035),(.517,.257,.231),LEAF,1,e=.87)
for j in (-1,0,1):
    x=j*.282
    puff((x,.011,-.133),.154,LIME,2,n=16)
    face((x,.032,-.281),.064,.414,('sleep','wink','open')[j+1],offset=.011)
leaf((.458,.127,.047),.65,-37)

toy("avocado","Pip & Pit",2,"The pit has final say on all matters of ripeness.")
puff((0,0,0),(.371,.461,.294),TEAL,1,taper=-.261)
puff((0,0,-.112),(.338,.425,.229),PISTACHIO,2,taper=-.261)
trim((0,-.145,-.31),(.169,.159,.106),COCOA,n=20)
face((0,.154,-.306),.121,.78,'joy')
face((0,-.13,-.418),.057,.347,'happy',False,offset=.009)
toy("apple","Professor Pip",0,"The teacher's pet has a teacher's pet.")
eggplant('ed4d39','happy',(.409,.371,.384),0,.16,.87);stem((0,.296,0),1.13)
for i in SIDES:hoop((.15*i,.036,-.368),.099,.012,COCOA,n=17)
tube([(-.054,.033,-.379),(.054,.033,-.379)],.012,COCOA)

toy("gherkin","Dill Pickle",1,"Was in a bit of a pickle. Still is.")
puff((0,-.01,0),(.228,.451,.226),'77bc54',1,e=.781)
for j in range(5):
    for i in SIDES:trim((.175*i,-.291+j*.146,-.126),(.033,.049,.035),LIME,mask=2,n=10)
face((0,.079,-.232),.106,.71,'wink')
cap((0,.353,0),.849,RED)

toy("leek","Leek Scout",0,"Leaks the surprise ending at every movie.")
puff((0,-.14,0),(.189,.361,.19),MILK,1,e=.81,taper=-.18)
for j in (-1,0,1):
    puff((j*.104,.242,.019*abs(j)),(.104,.287,.109),[LEAF,TEAL,LIME][j+1],2,(0,0,-j*21),e=.85,n=16)
face((0,-.137,-.198),.089,.651,'open',offset=.024)
bow((0,.083,-.167),.7,BERRY)

toy("pumpkin","Plumpkin",4,"Wants to be a carriage when it grows up.")
for j in range(9):
    a=TAU*j/9
    puff((.286*sin(a),-.042,.255*cos(a)),(.187,.343,.193),'fd8a2f',1,(0,j*40,0),n=18)
tube([(0,.124,0),(0,.303,0),(.074,.404,.024)],[.127,.092,.057],LEAF,FELT,2)
leaf((-.122,.316,-.106),1.35,55)
face((0,.038,-.431),.164,.91,'cat',offset=.019)

toy("boot","Splash Test",1,"Lost the left boot to a daring puddle jump.")
boxy((0,-.309,-.013),(.479,.201,.843),TEAL,2,.092)
puff((0,-.19,-.05),(.249,.208,.423),CORN,1,e=.75)
boxy((0,.093,.127),(.45,.615,.518),CORN,1,.174)
hoop((0,.38,.127),(.219,.239),.052,RED,FELT,2,plane='xz')
face((0,-.146,-.472),.109,.711,'joy')
bloom((0,.139,-.15),.124,WHT)

toy("pinwheel","Whirligig",0,"Starts spinning when you whisper a wish.")
tube([(0,-.481,.051),(0,.143,.051)],.044,OAT,FELT)
for j,c in enumerate((RED,SKY,CORN,MINT)):
    a=j*pi/2
    puff((sin(a)*.238,.101+cos(a)*.238,0),(.143,.243,.069),c,1 if j==0 else 0,(0,0,-j*90-28),taper=.41,n=16)
trim((0,.101,-.069),.146,MILK)
face((0,.124,-.216),.061,.392,'joy',False,.01)

toy("kite","High Flyer",2,"Refuses to come down until the wind says sorry.")
boxy((0,.109,0),(.614,.614,.26),SKY,1,.089,45)
tube([(0,-.192,.018),(.064,-.331,0),(-.077,-.45,0),(-.108,-.549,0)],.017,CHOC)
for x,y,c in ((.057,-.34,BERRY),(-.083,-.461,GOLD)):bow((x,y,-.011),.58,c)
for i in SIDES:trim((.28*i,.114,-.129),(.051,.052,.018),GOLD)
face((0,.144,-.139),.143,.834,'happy',offset=0)

toy("rainbow","Double Take",5,"Appears after the sprinkles stop falling.")
for j,c in enumerate((BERRY,PEACH,CORN,LEAF,SKY,GRAPE)):
    r=.458-j*.052
    tube([(cos(i*pi/20)*r,sin(i*pi/20)*r-.11,i*.001+j*.002) for i in range(21)],.065,c,FELT,1 if j==0 else 0,n=12)
for i in SIDES:
    x=i*.311
    for j in (-1,0,1):puff((x+.132*j,-.135-.061*abs(j),-.024),(.149,.148,.164),WHT,0,n=16)
    face((x,-.11,-.184),.079,.517,'joy',offset=.015)
