# Mossy Hollow • woodland floor, canopy and garden
def feelers(y=.246,x=.11,s=1,c=COCOA,z=0):
    for i in SIDES:
        tip=(i*(x+.117*s),y+.167*s,z-.01)
        curve((i*x,y,z),(i*x,y+.209*s,z),tip,.015*s,c)
        trim(tip,s*.041,c,n=10)
def butterfly(c,d,tip=MILK,head=MILK,night=False):
    for i in SIDES:
        for j in SIDES:
            x=i*(.297 if j==1 else .235)
            y=.144*j
            rz=-i*j*(38 if night else 29)
            puff((x,y,.048),(.156,.301 if j==1 else .204,.092),c if j>0 else d,1 if j>0 else 2,(0,0,rz),taper=j*.15,n=18)
            trim((x+.032*i,y+.053*j,-.027),(.086,.123,.033),d if j>0 else c,(0,0,rz))
            trim((x+.061*i,y+.079*j,-.061),(.043,.059,.022),tip,(0,0,rz))
    puff((0,-.081,0),(.126,.253,.158),head,0)
    puff((0,.13,-.081),.184,head,0,n=18)
    feelers(.24,.066,.89,z=-.06)
    face((0,.146,-.266),.072,.551,'sleep' if night else 'joy',offset=.014)
def bushytail(c,tip,x=.223):
    path=[(x*.71,-.271,.261),(x+.12,-.127,.267),(x+.19,.061,.257),(x+.156,.221,.241),(x+.041,.287,.235)]
    tube(path,[.069,.132,.161,.143,.099],c,FELT,2,n=12)
    trim(path[-1],(.162,.132,.121),tip,(0,0,-34))
def incisors(x,y,z,s=1):
    for i in SIDES:boxy((x+i*.029*s,y,z),(.054*s,.079*s,.029*s),WHT,0,.009)
def pot(c):
    drink(.32,-.409,-.002,c)
    bands(-.031,.319,[CREAM,BISCUIT],.033,.061)
    bread(.006,COCOA,.301,.035,0)
    face((0,-.186,-.303),.121,.773,'happy',offset=.018)

toy("ladybug","Dotty",0,"Polishes each spot before the lights come on.")
puff((0,.039,.058),(.414,.317,.397),RED)
for x in SIDES:
    for j in range(3):trim((x*(.234+.048*(j%2)),.298-.036*abs(j-1),-.104+.168*j),(.062,.033,.056),COAL,(0,0,-x*28))
    for j in range(3):trim((x*.326,-.142,j*.163-.151),(.131,.054,.053),NIGHT)
puff((0,-.065,-.219),(.263,.236,.248),COAL,0)
face((0,-.02,-.476),.104,.733,'none',offset=.019)
pupils(-.009,-.461,.107,.741,MILK)
smile((0,-.076,-.476),.72,c=MILK);feelers(.104,.086,.96,z=-.254)

toy("butterfly","Paintbox",1,"Does the same painting twice to keep things even.")
butterfly('f89339',BERRY,CORN)

toy("grub","Bookworm",1,"Ate the chapter about becoming a butterfly.")
for j in range(5):
    puff((.154*j-.326,.066*sin(j*1.326)-.082,.043*j),.201-.013*j,PISTACHIO if j%2 else LIME,1 if j%2 else 2,n=16)
    trim((.163*j-.319,.06*sin(j*1.326)-.211,.041*j-.073),.054,GOLD)
puff((.283,.132,-.081),.241,LIME)
face((.283,.15,-.326),.104,.718,'joy',offset=.018)
for i in SIDES:curve((.29+.093*i,.278,-.09),(.29+.117*i,.473,-.09),(.29+.164*i,.392,-.09),.016,TEAL)

toy("rhino","Little Lifter",0,"Bench-presses one very small twig every morning.")
puff((0,-.114,.036),(.352,.32,.308),'426988',1)
puff((0,.123,-.068),(.299,.212,.251),INDIGO,2)
tube([(0,.24,-.11),(0,.387,-.107),(0,.493,-.19)],[.073,.046,.021],DARK,FELT)
for i in SIDES:
    tube([(0,.392,-.11),(.083*i,.487,-.156)],.024,DARK,FELT)
    for j in range(3):curve((i*.227,-.127*j,0),(i*.462,.138-.174*j,0),(i*.42,.049-.158*j,-.04),.026,COAL)
pupils(.116,-.309,.132,.928,MILK);smile((0,.062,-.317),.683,c=WHT)

toy("dragonfly","Skimmer",0,"Landed on a lily pad and forgot where she parked.")
puff((0,-.134,0),(.103,.329,.113),TEAL)
for i in SIDES:
    for j in SIDES:
        trim((i*.274,.092+j*.089,.019),(.267,.064,.081),SKY if j>0 else AZURE,(0,0,i*j*19),2)
    trim((i*.108,.197,-.044),.136,PISTACHIO,mask=1)
puff((0,.134,-.015),.158,MINT)
pupils(.229,-.163,.119,.779);smile((0,.126,-.174),.731)
for j in range(3):trim((0,-.126-j*.094,-.098),(.064,.024,.021),CORN,n=12)

toy("moonmoth","Luna Dust",2,"Has strong feelings about the lamp in the corner.")
butterfly(MINT,PERI,CORN,CREAM,True)
for i in SIDES:curve((.231*i,-.19,.06),(.197*i,-.355,.07),(.287*i,-.49,.106),.042,MINT,FELT,1)
star((0,.252,-.214),.068,CORN,depth=.28)

toy("hopper","Long Jump",1,"Went for a stroll and landed two gardens away.")
puff((-.02,-.11,.073),(.234,.185,.419),LEAF,1)
puff((0,.119,-.121),(.293,.226,.252),LIME,1)
for i in SIDES:
    tube([(.183*i,-.16,0),(.334*i,.123,.177),(.379*i,-.289,.241)],[.081,.063,.031],TEAL,FELT,2)
    trim((i*.24,-.254,-.117),(.062,.054,.205),LEAF)
feelers(.267,.124,1.166,TEAL,-.147)
face((0,.157,-.374),.129,.814,'wink',offset=.022)

toy("snugbug","Glow Worm",0,"The night shift's favorite reading light.")
for j in range(4):
    puff((.038*sin(j*1.67),-.284+.142*j,0),(.219,.153,.199),MINT if j%2 else TEAL,1 if j%2 else 2,n=16)
puff((0,.19,-.061),(.269,.227,.234),PINK)
face((0,.214,-.303),.117,.747,'sleep')
cap((0,.352,.0),1.04,INDIGO)
ball((.179,.443,0),.081,CORN,BULB,n=14)

toy("firefly","Porch Light",0,"Knows the secret code for a free refill.")
ball((0,-.219,.014),(.226,.224,.205),'fff186',BULB,n=20)
puff((0,.013,.03),(.201,.241,.211),INDIGO)
for i in SIDES:trim((i*.249,.013,.126),(.113,.267,.081),AZURE,(0,0,-i*36),2)
puff((0,.147,-.062),(.257,.212,.226),GRAPE)
feelers(.289,.088,.842,z=-.092)
face((0,.169,-.293),.105,.764,'joy',offset=.016)
bow((0,-.013,-.21),.67,CORN)

toy("spider","Eight Socks",1,"Laundry day is a logistical challenge.")
puff((0,.011,0),(.287,.278,.309),GRAPE,1)
for j in range(4):
    for i in SIDES:
        x=.365+.071*sin(j*1.047)
        z=-.229+j*.153
        tube([(i*.163,0,z*.6),(i*x,.099,z),(i*(x+.067),-.184,z)],.036,INDIGO,FELT,2)
        trim((i*(x+.071),-.189,z),.06,[CORN,BERRY,MILK,MINT][j])
face((0,.05,-.315),.105,.811,'cat',offset=.013)
for i in SIDES:trim((.161*i,.131,-.224),.03,MILK)

toy("mantis","Praying Pat",2,"Wishes for a fly to land on the prize button.")
puff((0,-.147,.036),(.133,.268,.192),LEAF)
puff((0,.177,0),(.284,.203,.246),LIME,1,taper=.246)
for i in SIDES:
    trim((i*.251,.207,-.074),.109,PISTACHIO)
    tube([(.096*i,-.177,0),(.31*i,-.091,-.092),(.317*i,.131,-.211),(.213*i,-.072,-.243)],[.029,.061,.053,.019],LEAF,FELT,2)
    trim((i*.136,-.354,.07),(.159,.061,.078),TEAL)
feelers(.287,.101,.861,LEAF);pupils(.219,-.173,.239,.842)
smile((0,.163,-.255),.739)
toy("squirrel","Stash",2,"Cannot remember where the other 299 nuts are.")
bib(CARAMEL,'cat',CREAM)
roundears(.34,.221,-.048,.092,CARAMEL,PINK);bushytail(CARAMEL,CREAM,.198)
incisors(0,.034,-.383,.698)
trim((0,-.181,-.311),(.116,.146,.096),HONEY,taper=.232)
trim((0,-.108,-.315),(.127,.068,.099),COCOA)
for i in SIDES:trim((i*.158,-.164,-.25),(.086,.072,.094),CARAMEL,mask=1)

toy("raccoon","Rinse Cycle",3,"Washes every snack. Learned a hard lesson about sugar.")
bib('9da7b3','none',MILK,COAL);kitty(.321,.249,-.033,.138,STEEL)
eye_patch('42364a',.159,.139,-.345,28)
pupils(.14,-.379,.164,.967,MILK);snout((0,.047,-.359),.93,MILK,COAL)
bushytail(STEEL,NIGHT,.141)
for j in range(3):trim((.336,.034+.09*j,.22),(.112,.037,.143),COAL,(0,0,-j*9))
flippers(.239,-.123,-.269,NIGHT,0,.682,-35)

toy("owl","Professor Hoot",3,"Gives a very short lecture at midnight.")
puff((0,-.036,0),(.383,.401,.325),HONEY,1,e=.789)
flippers(.349,-.121,-.038,COCOA,2,.937,16)
kitty(.281,.251,-.017,.14,HONEY)
for i in SIDES:
    trim((i*.146,.093,-.284),(.175,.183,.079),MILK,n=20)
    hoop((i*.148,.096,-.357),.122,.015,COCOA,n=21)
    for j in range(3):trim((i*(.063+.074*(j%2)),-.139-.074*j,-.302+.023*j),(.041,.022,.02),OAT)
pupils(.093,-.364,.149,1.446)
trim((0,.016,-.368),(.056,.075,.052),GOLD,taper=.32)
feet(GOLD,-.371,.17,-.133,.061,0)

toy("grizzly","Picnic Thief",5,"Ate two sandwiches and the checkered tablecloth.")
bib('ac6841','none',OAT,COCOA)
roundears(.306,.287,-.046,.128,HONEY,COCOA)
snout((0,.034,-.347),1.37,OAT,COAL)
flippers(.326,-.112,-.183,HONEY,s=.891,angle=-31)
hoop((0,-.121,-.027),(.327,.284),.044,RED,FELT,2,plane='xz')
for i in SIDES:trim((i*.071,-.209,-.301),(.056,.099,.026),BERRY,(0,0,i*24),2)
trim((-.096,.378,0),(.174,.062,.149),BISCUIT)
trim((-.11,.448,.02),(.107,.077,.105),CARAMEL,e=.568)

toy("badger","Bristle",2,"Rakes the leaves into piles and dives in headfirst.")
bib('696574','none',CREAM,COAL)
roundears(.304,.244,-.034,.101,NIGHT,MILK)
for i in SIDES:
    trim((.176*i,.139,-.318),(.089,.203,.036),COAL,(0,-i*18,i*27))
    trim((.211*i,.135,-.277),(.044,.216,.042),MILK,(0,-i*18,i*29))
pupils(.138,-.382,.165,1,MILK)
trim((0,.164,-.311),(.077,.19,.076),WHT)
snout((0,.041,-.355),1.041,MILK,INK)
for i in SIDES:trim((i*.267,-.137,-.229),(.098,.14,.105),COAL,(0,0,-i*23))

toy("skunk","Eau de Pew",2,"Invented a perfume that lasts for weeks.")
bib('41394d','cat',MILK)
roundears(.331,.252,-.019,.114,NIGHT,ROSE)
tuft((0,.367,-.141),1.161,WHT,0)
trim((0,.23,-.332),(.066,.143,.036),WHT,(-23,0,0))
bushytail(NIGHT,MILK,.202)
trim((.427,.09,.189),(.052,.177,.124),WHT)
bloom((-.277,.254,-.244),.114,PEACH)

toy("chipmunk","Zippy",1,"Counts the entire pile before you finish blinking.")
bib(BISCUIT,'cat',WHT)
roundears(.334,.203,-.003,.079,BISCUIT,CARAMEL)
for i in SIDES:
    trim((i*.253,.027,-.265),(.127,.111,.076),CREAM)
    for j in range(2):trim((i*(.104+.057*j),.307,-.237),(.034,.109,.037),[COCOA,CREAM][j],(-38,-i*11,-i*13))
incisors(0,.045,-.392,.774)
bow((0,-.123,-.298),.821,LEAF)

toy("bat","Fang Club",1,"Upside down is the correct way to read the signs.")
puff((0,-.014,0),(.261,.261,.271),INDIGO,1)
kitty(.202,.143,-.012,.161,INDIGO)
for i in SIDES:
    for j in range(3):
        trim((i*(.238+.101*j),.024+.063*j,.061),(.111,.176-.019*j,.079),GRAPE,(0,0,-i*(24+j*10)),2,taper=.33)
    point((i*.058,-.028,-.272),.057,.024,MILK,0,180)
face((0,.064,-.278),.116,.703,'happy',offset=.02)
pupils(.065,-.26,.113,.76,MILK)

toy("beaver","Timber Jim",3,"One more log and the dam will have a breakfast nook.")
bib(HONEY,'none',BISCUIT,COCOA)
roundears(.315,.263,-.034,.083,CARAMEL,COCOA)
snout((0,.047,-.36),1.114,BISCUIT,INK)
incisors(0,-.038,-.431,1.097)
puff((.309,-.064,.259),(.147,.319,.062),COCOA,2,(0,0,-24),e=.799)
tube([(-.302,-.223,-.263),(.297,-.189,-.293)],.082,COCOA,FELT,n=14)
for i in SIDES:trim((i*.219,-.147,-.264),.078,HONEY,mask=1)

toy("moose","Moss Boss",5,"Has a family of birds living upstairs.")
bib('bc7a4b','none',CREAM,CHOC)
for i in SIDES:
    tube([(i*.159,.286,0),(i*.328,.402,.02),(i*.477,.511,.064)],[.074,.062,.044],OAT,FELT,2)
    for j in range(3):
        x=i*(.238+.083*j);y=.336+.047*j
        tube([(x,y,.024),(x-i*.032,y+.129,.081)],.035,OAT,FELT,2)
    trim((.397*i,.211,-.025),(.132,.061,.091),HONEY,(0,0,i*31))
puff((0,.019,-.333),(.249,.146,.133),BISCUIT,0,e=.74)
for i in SIDES:trim((.116*i,.047,-.461),(.034,.029,.015),CHOC)
smile((0,-.012,-.464),.851)

toy("chameleon","Sherbet Scout",2,"Took a nap on a rainbow and woke up like this.")
puff((-.13,-.097,.028),(.286,.229,.31),PISTACHIO,1)
puff((-.096,.119,-.024),(.309,.249,.302),LIME)
ringtail((.283,-.023,0),.184,.062,TEAL,2)
for j in range(4):trim((-.26+j*.087,.309+.037*sin(j),.042),(.059,.109,.064),MINT,mask=2)
for i in SIDES:
    x=-.097+i*.142
    trim((x,.172,-.277),.114,MILK)
    trim((x+i*.026,.183,-.387),.044,INK)
smile((-.09,.061,-.333),.874)
tube([(-.084,.039,-.341),(.115,.027,-.422),(.212,.088,-.412)],.021,ROSE,FELT)
feet(LEAF,-.264,.17,-.094,.079)

toy("wolf","Moon Caller",4,"The moon keeps sending him to voicemail.")
bib('8296ae','open',WHT)
kitty(.336,.248,-.037,.211,STEEL)
for i in SIDES:
    trim((i*.266,.018,-.239),(.174,.077,.112),WHT,(0,0,i*16),taper=.139)
    trim((i*.173,.218,-.314),(.071,.021,.017),DARK,(0,0,21*i))
trim((0,.122,-.387),(.067,.039,.033),COAL)
bushytail(STEEL,MILK,.183)
hoop((0,-.098,0),(.341,.287),.036,PERI,FELT,2,plane='xz')

toy("mole","Digby",0,"Took a wrong turn and surfaced in the machine.")
puff((0,-.066,0),(.35,.379,.329),COAL)
goggles(.084,-.303,.109,CORN)
trim((0,.004,-.323),(.072,.062,.067),PINK)
whiskers(0,-.013,-.321,.841)
for i in SIDES:
    trim((i*.279,-.178,-.189),(.123,.103,.126),BLUSH)
    for j in (-1,0,1):trim((i*.268+j*.052,-.181,-.291),(.023,.043,.041),MILK)
cap((0,.271,0),.969,GOLD)
ball((0,.35,-.176),.058,WHT,BULB,n=12)

toy("ferret","Noodle Sock",2,"Will fit through any gap larger than a coin.")
tube([(-.314,-.172,.212),(-.122,-.306,.112),(.173,-.224,.013),(.117,.009,-.03)],[.079,.174,.194,.156],BISCUIT,FELT,1,n=16)
puff((.089,.182,-.093),(.307,.219,.221),MILK,0)
for i in SIDES:
    trim((.092+i*.136,.211,-.272),(.119,.066,.036),COCOA,(0,-i*14,i*27),2)
    trim((.092+i*.132,.203,-.307),.027,INK)
    trim((.093+i*.214,.346,-.061),.077,HONEY,mask=1)
snout((.091,.159,-.309),.711,CREAM)
for j in range(3):trim((-.231+j*.104,-.194-.071*sin(j),.153),(.041,.151,.134),HONEY,(0,0,-j*19),2)

toy("lynx","Tufty",3,"Has excellent reception in the deepest forest.")
bib('dba057','cat',CREAM)
kitty(.345,.237,-.028,.16,BISCUIT)
for i in SIDES:
    point((i*.286,.433,-.012),.143,.041,NIGHT,0,-i*27)
    for j in range(3):
        trim((i*(.281+.026*j),.017+.048*j,-.244),(.116,.042,.044),MILK,(0,-i*15,-i*32))
        trim((i*.208,-.13-.059*j,-.241+.009*j),.019,CHOC,n=9)
whiskers(0,.091,-.368,.927);stripes(COCOA,.103)

toy("robin","Robin Redcoat",1,"Practices the dawn chorus at three in the morning.")
bird('886146',GOLD,belly='f87b44',wings=COCOA)
puff((0,-.083,-.211),(.254,.211,.121),PEACH,2,n=18)
tuft((0,.374,-.093),.628,COCOA)
for j in range(3):trim((.066*(j-1),.013,.337),(.066,.149,.103),COCOA,(37,0,0))

toy("hummingbird","Zip Zap",0,"Takes a break between every thousand wingbeats.")
puff((0,-.074,.022),(.194,.244,.218),MINT)
puff((0,.109,-.07),(.239,.214,.23),TEAL,1)
wing(.226,.087,.044,1.078,SKY)
tube([(0,.111,-.284),(-.042,.012,-.586)],[.045,.007],INK,n=10)
pupils(.166,-.264,.122,.844,MILK)
trim((0,-.026,-.22),(.123,.092,.071),BERRY,mask=2)
for i in SIDES:trim((i*.061,-.288,.124),(.069,.159,.067),BLUE,(13,0,i*26))

toy("woodpecker","Knock Knock",1,"Has a joke to tell you. Wait for the knock.")
bird(NIGHT,GOLD,wings=STEEL)
for i in SIDES:trim((i*.196,.13,-.269),(.127,.142,.081),WHT)
pupils(.14,-.356,.164)
tube([(0,.09,-.342),(0,.076,-.589)],[.073,.007],GOLD,FELT,2,n=12)
for j in range(3):trim((0,.393-.029*j,.016+.083*j),(.102,.163,.079),RED,(42,0,0))
bloom((.197,-.191,-.258),.064,CORN)

toy("quail","Comma",0,"Always pauses for a second before the next sentence.")
puff((0,-.041,0),(.359,.346,.324),BISCUIT)
puff((0,.133,-.069),(.261,.229,.267),COCOA,2)
curve((0,.296,-.031),(.043,.517,-.039),(.179,.434,-.098),.019,COAL)
trim((.186,.416,-.11),(.043,.081,.05),COAL,(0,0,29))
pupils(.17,-.305,.117,.857,MILK)
trim((0,.107,-.341),(.079,.036,.064),CORN)
flippers(.32,-.094,.02,HONEY,2,.772,22)
feet(GOLD,-.327,.158,-.137,.063,0)
for j in range(6):trim((.064*j-.16,-.134-.053*(j%2),-.29),(.016,.031,.016),WHT)
toy("cactus","Soft Spike",2,"Gives surprisingly good hugs.")
pot(PEACH)
puff((0,.206,0),(.154,.258,.155),LEAF,1,e=.809)
for i in SIDES:
    tube([(i*.101,.134,0),(i*.267,.144,0),(i*.266,.266-.061*i,0)],.068,LEAF,FELT,1)
    for j in range(3):trim((i*.061,.121+.103*j,-.14),(.013,.021,.014),MILK,n=8)
bloom((.061,.414,-.06),.093,BERRY)

toy("flytrap","Snapdragon",3,"A garden plant with a very strict no-fly policy.")
pot(PERI)
tube([(0,0,0),(0,.253,0)],.047,TEAL,FELT)
for j in SIDES:
    puff((0,.247+j*.091,0),(.316,.109,.225),PISTACHIO,1,(-15*j,0,0))
    leaf((j*.171,.108,0),1.163,-j*59)
    for k in range(-2,3):point((k*.085,.24+j*.039,-.194),.05,.02,MILK,0,90+90*j)
pupils(.365,-.169,.119,.86)

toy("sunflower","Sunny Jim",3,"Turns to face whoever last switched on a light.")
tube([(0,-.42,0),(0,.216,0)],.054,LEAF,FELT)
for i in SIDES:leaf((.104*i,-.276+.046*i,0),1.161,-i*53)
bloom((0,.119,0),.405,CORN,HONEY,13,1)
puff((0,.116,-.071),(.236,.234,.122),CARAMEL,2)
face((0,.144,-.198),.094,.646,'joy',offset=.011)

toy("daisy","Lazy Daisy",0,"Picks her own petals to decide what to have for lunch.")
bloom((0,.017,0),.424,MILK,GOLD,8,1)
face((0,.043,-.211),.071,.51,'sleep',offset=.011)
feet(LEAF,-.319,.131,-.019,.085,2)
for i in SIDES:trim((i*.256,.223,-.083),(.024,.056,.023),PINK,(0,0,-i*37))

toy("pinecone","Little Cone",0,"Saves a seat for the next pine tree.")
puff((0,0,0),(.278,.412,.265),COCOA,1,taper=-.189)
for j in range(4):
    r=.237-.056*max(0,j-1)
    for i in range(8):
        if j in (1,2) and 3<=i<=5:continue
        a=(i+j*.42)*TAU/8
        trim((r*sin(a),-.223+j*.154,r*cos(a)),(.107,.126,.083),HONEY,(31,a*180/pi,0),2,taper=-.237)
face((0,.028,-.289),.112,.727,'happy',offset=.025);stem((0,.337,0),.87)

toy("fern","Fern Friend",1,"Still unfolding the instructions for its new leaves.")
pot(MINT)
for i in (-1,0,1):
    tube([(0,-.014,0),(.257*i,.373-.069*abs(i),0)],.019,TEAL,FELT)
    for j in range(4):
        for k in SIDES:
            leaf((i*.073*j+.044*k,.067+.083*j-.017*j*abs(i),.029*i),.646-.04*j,-k*52-i*24,LEAF if j%2 else LIME)
    leaf((i*.249,.377-.054*abs(i),0),.596,-31*i,TEAL)

toy("bonsai","Tiny Forest",4,"Has a very strong opinion about haircuts.")
boxy((0,-.308,0),(.714,.219,.479),TEAL,1,.081)
tube([(-.074,-.24,0),(.108,-.054,0),(-.107,.101,0),(-.032,.302,.015)],[.076,.078,.059,.037],COCOA,FELT)
for x,y in ((-.278,.141),(.249,.077),(-.024,.32)):
    tube([(0,-.011,0),(x,y,0)],.037,HONEY,FELT)
    puff((x,y,0),(.226,.13,.222),LEAF,2,taper=-.15)
    for j in range(3):trim((x-.114+j*.104,y+.062+.04*(j%2),-.048),.104,PISTACHIO,mask=2)
face((0,-.281,-.249),.117,.693,'sleep',offset=.002)

toy("fir","Spruce Goose",5,"Grows a little taller every time the cabinet closes.")
boxy((0,-.331,0),(.256,.281,.237),COCOA,0,.049)
for j in range(3):point((0,-.273+j*.213,0),.407-.047*j,.453-.081*j,[TEAL,LEAF,PISTACHIO][j],1 if j<2 else 2)
for i in SIDES:
    for j in range(3):trim((i*(.291-.059*j),-.197+.202*j,-.29+.07*j),.044,[BERRY,CORN,PINK][j])
face((0,-.121,-.355),.138,.823,'joy',offset=.019)
star((0,.471,0),.111,CORN)

toy("cabin","Pine Lodge",4,"Bookings include a complimentary bear sighting.")
for j in range(5):boxy((0,-.306+j*.114,0),(.692,.126,.549),HONEY if j%2 else CARAMEL,1,.052)
for i in SIDES:
    boxy((i*.198,.241,0),(.522,.109,.679),TEAL,2,.039,-i*28)
    boxy((i*.206,-.048,-.281),(.131,.139,.064),CORN,0,.016)
    trim((i*.206,-.041,-.314),.029,INK)
boxy((0,-.239,-.281),(.159,.251,.067),COCOA,0,.023)
smile((0,-.141,-.326),.728,c=MILK)
boxy((.207,.312,.158),(.129,.282,.157),BERRY,0,.023)

toy("tent","Base Camp",4,"An excellent place to hide from a rainy forecast.")
puff((0,-.044,0),(.309,.368,.38),MINT,1,e=.349,taper=-.732,n=24)
for i in SIDES:tube([(i*.433,-.368,-.354),(-i*.054,.419,-.354)],.024,CREAM,FELT)
puff((0,-.211,-.367),(.121,.178,.038),TEAL,0,e=.65,taper=-.526)
face((0,.014,-.392),.118,.721,'happy',offset=.003)
boxy((.091,.37,-.276),(.174,.111,.029),RED,2,.014)
star((-.226,-.211,-.381),.067,GOLD)

toy("lantern","Night Watch",1,"Does not believe in ghosts after sunrise.")
hoop((0,.176,0),(.259,.33),.028,COAL,n=22)
puff((0,-.029,0),(.279,.298,.258),CORN,1,e=.683)
for i in SIDES:
    bread(.262*i-.03,RED,.306,.076,2)
    tube([(i*.259,-.242,0),(i*.306,.062,0),(i*.227,.244,0)],.028,COAL)
bread(.307,COAL,.172,.064,0)
face((0,0,-.267),.112,.758,'wink',offset=.01)

toy("maple","Leaf Litter",0,"Part of an extremely slow race to the ground.")
for i in range(-2,3):
    a=i*.683
    puff((sin(a)*.204,.211*cos(a)-.036,0),(.119,.257-.022*abs(i),.124),PEACH if i%2 else RED,1 if i%2 else 2,(0,0,-a*180/pi),taper=-.269,n=16)
tube([(0,-.011,0),(0,-.232,.016),(.081,-.416,0)],.026,HONEY,FELT)
puff((0,.031,-.061),(.224,.181,.096),PEACH)
face((0,.061,-.158),.091,.647,'joy',offset=.012)

toy("watercan","Drip Drop",2,"Only waters plants that say please.")
puff((0,-.102,0),(.329,.26,.281),SKY,1,e=.568)
hoop((.064,.104,0),(.239,.287),.042,BLUE,FELT,2,n=20)
hoop((.32,-.063,0),(.144,.16),.044,BLUE,FELT,2,n=18)
tube([(-.217,-.194,0),(-.441,.206,0)],[.084,.047],SKY,FELT,1)
trim((-.45,.211,0),(.117,.053,.104),CORN,(0,0,33))
face((0,-.061,-.286),.127,.782,'open',offset=.008)
bloom((.213,-.201,-.22),.076,MILK)

toy("gnome","Gnome Alone",3,"Moves exactly one inch whenever nobody is looking.")
puff((0,-.199,0),(.298,.204,.25),TEAL,2)
puff((0,.023,-.052),(.273,.238,.203),OAT,0)
puff((0,-.133,-.166),(.247,.231,.135),WHT,0,taper=.29)
feet(COCOA,-.334,.157,-.133,.084,0)
point((0,.131,0),.414,.341,RED,1,-17)
pupils(.081,-.243,.101,.849)
trim((0,.023,-.273),.078,BLUSH)
flippers(.249,-.173,-.023,TEAL,2,.719,-19)
bloom((.172,.24,-.198),.087,CORN)
