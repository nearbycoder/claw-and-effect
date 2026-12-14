# Tide Pool • sandy shallows, reef and deep ocean
def tailfins(c,x=.377,y=0,z=.028,s=1,mask=2):
    for j in SIDES:
        trim((x,y+.089*j*s,z),(.098*s,.172*s,.079*s),c,(0,0,-j*32),mask,n=16,taper=j*.253)
def swimmer(c,belly=MILK,fin=None,mood='happy',size=(.438,.311,.404)):
    puff((0,.011,0),size,c,1,n=26)
    puff((0,-.105,-.061),(size[0]*.88,size[1]*.732,size[2]*.868),belly,0,n=20)
    face((0,.025,-size[2]-.014),.158,.893,mood,offset=.022)
    for j in SIDES:trim((j*.383,-.092,0),(.156,.065,.134),fin or c,(0,0,-j*26),2,n=16)
def blowhole(h=.313):
    for j in SIDES:
        curve((0,h-.032,0),(j*.052,h+.273,.017),(j*.16,h+.117,0),.024,SKY)
        trim((j*.161,h+.11,0),(.045,.069,.046),AZURE,(0,0,j*16))
def goggles(y,z,r=.134,c=CORN):
    for i in SIDES:
        x=i*r*1.121
        trim((x,y,z),(.93*r,r,.039),DARK)
        hoop((x,y,z-.031),r,.022,c,SHELL,2,n=18)
        trim((x-.031,y+.033,z-.041),(.043,.021,.01),WHT,(0,0,34))
    tube([(-.029,y,z-.03),(.029,y,z-.03)],.019,c,SHELL)
def tentacles(y,z,r,count,c,mask=1):
    for i in range(count):
        a=i*TAU/count
        pts=[(sin(a+.13*sin(j))*(r+.053*j),y-.119*sin(j*.76),z+cos(a+.13*sin(j))*(r+.053*j)) for j in range(5)]
        tube(pts,[.084,.082,.063,.05,.038],c,FELT,mask)
def spots(r,y,z,c=CREAM):
    for i in range(7):
        a=TAU*i/7
        trim((sin(a)*r,y+.012*(i%2),z+cos(a)*r),(.034,.024,.035),c,n=10)

toy("starfish","Five High",0,"Always ready for a high five. Sometimes five of them.")
star((0,0,0),.531,'ff8553',FELT,1,5,.539,.087,.463)
for j in range(5):
    a=TAU*j/5+.087
    for k in range(2):trim(((.259+.088*k)*sin(a),(.259+.088*k)*cos(a),-.196+.048*k),.029-.007*k,CORN,n=10)
face((0,.031,-.25),.119,.758,'joy',offset=.009)

toy("clownfish","Orange Peel",1,"Booked the wrong anemone for tonight.")
puff((-.059,0,0),(.399,.289,.318),PEACH)
tailfins(PEACH,.367,0,0,.92)
for x,r in ((-.304,.219),(.18,.233)):
    hoop((x,0,0),(r*1.118,r),.051,COAL,FELT,plane='yz',n=22)
    hoop((x,0,0),(r*1.147,r*1.039),.039,WHT,FELT,plane='yz',n=22)
trim((-.068,.277,.017),(.17,.083,.08),GOLD,mask=2)
face((-.063,.04,-.329),.123,.83,'happy',offset=.021)

toy("seahorse","Carousel",2,"Asked for a pole and got a lollipop.")
puff((0,-.045,0),(.208,.27,.187),GOLD)
puff((-.04,.222,-.029),(.278,.223,.241),CORN)
ringtail((.081,-.288,.03),.143,.071,GOLD)
tube([(-.139,.183,-.137),(-.34,.112,-.264)],[.089,.06],CORN,FELT,1)
pupils(.238,-.243,.102,.791)
for j in range(5):trim((.219,.305-j*.095,.046),(.094,.069,.089),PEACH,mask=2)
for j in range(3):trim((0,.012-j*.079,-.182+.016*j),(.132,.026,.027),CREAM)
tuft((-.046,.432,-.026),.846,PEACH)

toy("turtle","Reef Taxi",3,"Stops for every shrimp. Still runs on time.")
puff((0,.017,.062),(.408,.304,.407),TEAL,2)
puff((0,-.134,.04),(.392,.136,.377),MILK,0)
for i in SIDES:
    for j in SIDES:trim((i*.339,-.128,j*.202),(.194,.064,.11),PISTACHIO,(0,-i*j*36,0),1,n=16)
for j in range(7):
    a=j*TAU/7
    trim((.234*sin(a),.237,.059+.234*cos(a)),(.114,.053,.112),LIME,(31,j*360/7,0),1)
puff((0,-.011,-.314),(.26,.199,.205),PISTACHIO)
face((0,.029,-.523),.121,.726,'joy',offset=.024)

toy("walrus","Tusk Tuck",4,"Once opened a tin of sardines with an eyebrow.")
bib('b37c5f','sleep','ddb894',COCOA)
flippers(.353,-.116,-.063,'98594a',2,.977,39)
for i in SIDES:
    point((.118*i,.046,-.403),.252,.052,MILK,0,180-i*7)
    trim((.085*i,.056,-.351),(.109,.102,.071),OAT,n=18)
    for j in range(3):trim((i*(.074+.032*j),.075-(j%2)*.027,-.423+.009*j),.009,COCOA,n=8)
trim((0,.123,-.401),(.082,.044,.041),COAL)
cap((-.071,.355,0),.941,BLUE)

toy("greatwhite","Chum Bucket",5,"Has a fear of bath plugs.")
swimmer('6f9bbf',MILK,BLUE,'none',(.419,.352,.419))
point((0,.252,.053),.286,.147,BLUE,2,-17)
trim((0,-.081,-.41),(.184,.093,.032),NIGHT)
for j in range(-2,3):
    point((.058*j,-.019-.008*abs(j),-.441),.065,.035,MILK,0,180)
for i in SIDES:
    for j in range(3):trim((i*(.292+j*.032),.037,-.302+j*.046),(.015,.068,.018),DARK,(0,0,-12))

toy("squid","Inky",1,"Writes letters in cursive with all ten arms.")
puff((0,.086,0),(.282,.36,.266),PINK,1,taper=-.116)
for i in SIDES:trim((i*.219,.259,.033),(.095,.191,.076),BERRY,(0,0,i*26),2)
face((0,.015,-.273),.13,.812,'open',offset=.022)
tentacles(-.211,.0,.074,8,PINK)
for i in SIDES:curve((i*.054,-.19,-.121),(i*.113,-.493,-.209),(i*.254,-.386,-.14),.043,ROSE,FELT,2)

toy("manta","Ray of Hope",3,"Spends the night as a very small weighted blanket.")
puff((0,0,0),(.367,.176,.411),PERI,1)
puff((0,-.064,.012),(.333,.131,.41),WHT,0)
for i in SIDES:
    puff((i*.35,.031,0),(.237,.079,.304),PERI,1,(0,0,i*18),taper=-.21,n=18)
    trim((i*.113,-.033,-.382),(.064,.049,.129),MILK)
    for j in range(3):trim((i*(.193+j*.047),.156-.009*j,.058+.07*j),.027,SKY)
curve((0,0,.326),(.132,.174,.541),(-.026,.354,.455),.025,INDIGO)
pupils(.096,-.295,.178,.811)
smile((0,.014,-.434),.663)

toy("tang","Blue Note",0,"Can whistle a duet without a partner.")
puff((-.043,.013,0),(.342,.391,.204),BLUE)
tailfins(CORN,.335,0,0,.848)
trim((-.019,.284,0),(.261,.142,.136),INDIGO,mask=2)
curve((-.269,.126,-.108),(-.094,.34,-.229),(.228,.109,-.145),.04,INDIGO,FELT)
trim((.094,-.172,-.151),(.156,.063,.046),CORN,(0,0,-18))
face((-.086,.041,-.212),.122,.742,'wink',offset=.011)

toy("orca","Checkers",4,"Wears a tuxedo in case the dolphins invite her out.")
swimmer('373446',MILK,COAL,'happy')
point((0,.254,.028),.341,.096,COAL,1,-8)
for i in SIDES:
    trim((i*.257,.137,-.272),(.121,.048,.029),WHT,(0,-i*40,i*22))
    trim((i*.163,.029,-.393),(.053,.054,.019),WHT)
pupils(.024,-.409,.161,.89)
tailfins(COAL,.216,.182,.33,.714)

toy("angler","Night Light",2,"Afraid of the dark. Came prepared.")
puff((0,-.066,0),(.412,.343,.36),INDIGO)
flippers(.377,-.148,.044,GRAPE,2,.718,54)
curve((0,.242,.058),(0,.638,-.151),(.032,.327,-.351),.033,PERI,FELT,1)
ball((.033,.332,-.354),.094,'fff49d',BULB,n=18)
goggles(-.025,-.321,.109,LIME)
smile((0,-.158,-.36),1,c=WHT)
for j in range(4):trim((.346,.043-j*.072,-.161),.021,AZURE,n=10)
toy("lobster","Clawdette",3,"Gives the claw a taste of its own medicine.")
for j in range(4):puff((0,.073-j*.129,.025*j),(.245-.022*j,.159,.191-.013*j),RED,1,n=18)
puff((0,.174,-.021),(.298,.239,.219),PEACH,1)
for i in SIDES:
    curve((i*.189,-.099,0),(i*.399,-.266,-.06),(i*.418,.095,-.079),.06,RED,FELT,1)
    for j in SIDES:trim((i*.404+j*.047,.153,-.091),(.081,.143,.068),RED,(0,0,-j*18),1)
    trim((i*.089,-.392,.062),(.109,.089,.062),PEACH,(0,0,i*19),2)
    curve((i*.113,.348,.029),(i*.177,.489,.03),(i*.324,.44,.01),.015,BERRY)
face((0,.191,-.249),.127,.801,'happy',offset=.021)

toy("shrimp","Prawn Song",0,"Insists that every song needs a little more bass.")
for j in range(6):
    a=j*.532
    puff((.046+.269*cos(a),-.249*sin(a),0),(.136+j*.017,.114+.014*j,.146+j*.016),PEACH if j%2 else CREAM,j%2,n=16)
puff((-.196,.137,-.016),(.248,.236,.226),'ffa278')
face((-.197,.169,-.253),.099,.648,'joy',offset=.015)
tailfins(RED,.347,.159,0,.699)
for i in SIDES:curve((-.245,.28,0),(-.393,.446,0),(-.252+i*.12,.481,0),.012,RED)

toy("clam","Pearl Jam",1,"Keeps a spare moon inside her shell.")
puff((0,-.154,0),(.429,.171,.388),LAV,1)
for j in range(-3,4):
    trim((j*.091,.077-.012*j*j,.215),(.135,.316,.093),BLUSH,(13,0,-j*16),2)
hoop((0,-.104,0),(.398,.373),.037,PINK,FELT,2,plane='xz')
ball((0,.026,-.106),.231,MILK,SHELL,n=24)
face((0,.057,-.338),.093,.667,'wink',offset=.02)

toy("hermit","Homebody",2,"Brought a change of house for the weekend.")
puff((.029,.086,.075),(.373,.33,.32),CARAMEL,2)
tube([(.045+.021*i*cos(i*.54),.137+.021*i*sin(i*.54),-.227+.0032*i) for i in range(14)],.034,OAT,FELT)
puff((-.042,-.159,-.086),(.329,.203,.301),PEACH)
for i in SIDES:
    for j in range(3):trim((.307*i,-.252,j*.143-.179),(.142,.046,.065),RED,(0,0,-i*21),1)
    trim((i*.126,-.053,-.326),.087,PEACH,mask=1)
pupils(-.043,-.401,.126,.828);smile((0,-.148,-.391),.731)

toy("sanddollar","Loose Change",0,"Accepted at exactly one shop on the ocean floor.")
puff((0,0,0),(.428,.43,.143),OAT,1,e=.844,n=30)
for i in range(5):
    a=TAU*i/5
    trim((.233*sin(a),.233*cos(a),-.121),(.044,.123,.021),MILK,(0,0,-i*72),2)
    trim((.364*sin(a+.62),.364*cos(a+.62),-.094),(.019,.032,.017),COCOA,(0,0,-i*72-36))
face((0,.038,-.147),.095,.717,'sleep',offset=.001)

toy("urchin","Pincushion",0,"All the spikes are soft. Please tell the balloons.")
puff((0,0,0),.329,'7654a7')
for j in range(16):
    a=TAU*j/16
    point((.265*sin(a),.265*cos(a),0),.196,.097,GRAPE if j%2 else PERI,2,-j*22.5)
for j in range(8):
    a=TAU*j/8
    trim((.222*sin(a),.213*cos(a),-.202),.066,LAV,mask=2,n=10)
face((0,.048,-.335),.127,.776,'open',offset=.021)

toy("nudibranch","Sea Bunny",1,"The ears are for smelling. The nose is ornamental.")
puff((0,-.084,.049),(.302,.254,.419),WHT)
puff((0,-.241,.013),(.357,.121,.468),CREAM,0)
for i in SIDES:
    puff((i*.126,.177,-.176),(.071,.183,.068),WHT,1,(6,0,-i*13),n=14)
    trim((i*.154,.311,-.159),(.065,.084,.063),NIGHT,(6,0,-i*13))
    for j in range(4):trim((i*.221,.077-.032*abs(j-2),j*.103-.136),.027,COAL,n=8)
tuft((0,.182,.28),1,PEACH)
face((0,-.064,-.367),.118,.768,'cat')

toy("anemone","Wiggle Room",2,"The clownfish still owes three months of rent.")
puff((0,-.144,0),(.322,.221,.304),ROSE,1,e=.735)
for j in range(13):
    a=TAU*j/13
    top=(.33*sin(a+.18),.267+.079*cos(j*4),.31*cos(a+.18))
    tube([(.218*sin(a),-.028,.211*cos(a)),(.349*sin(a),.13,.35*cos(a)),top],[.077,.064,.046],PINK,FELT,1)
    trim(top,.073,CORN,mask=2,n=10)
face((0,-.121,-.316),.122,.829,'happy',offset=.017)

toy("conch","Shell Phone",0,"Only takes calls from the sea.")
puff((0,-.084,.008),(.426,.248,.27),BLUSH,1,taper=-.116)
for j in range(4):
    r=.309-.061*j
    puff((.043*j,.094+.084*j,0),(r,.153-.019*j,r*.78),CREAM if j%2 else PEACH,2 if j%2 else 1,n=18)
hoop((-.196,-.108,-.231),(.223,.178),.043,MILK,FELT,n=20)
face((-.159,-.077,-.272),.089,.556,'wink',offset=.006)

toy("otter","Pebble",3,"Has held onto this particular rock since Tuesday.")
bib(COCOA,'none',OAT,CARAMEL);roundears(.286,.299,-.03,.081,COCOA,HONEY)
snout((0,.065,-.353),1.12,OAT)
whiskers(0,.047,-.383,.818)
puff((0,-.192,-.311),(.167,.13,.105),STEEL,0,e=.78,n=16)
for i in SIDES:trim((i*.144,-.148,-.27),(.131,.069,.093),HONEY,(0,0,i*18),2)

toy("manatee","Sea Tater",4,"Floats through life one bite of lettuce at a time.")
puff((0,-.047,.05),(.417,.344,.447),'9bafc4',1,taper=-.131)
puff((0,.091,-.082),(.366,.3,.327),'a2b7c7')
pupils(.136,-.351,.194,.92)
flippers(.339,-.141,-.107,STEEL,2,1.037,43)
for i in SIDES:
    trim((i*.09,.028,-.364),(.143,.107,.094),'d8e1dc')
    trim((i*.053,.061,-.454),(.026,.017,.01),DARK)
    for j in range(3):trim((i*(.087+.039*j),.017-.019*(j%2),-.457+.011*j),.009,COCOA,n=8)
leaf((.081,-.054,-.43),.771,-72)

toy("beluga","Melon Head",2,"Has thirty-seven different whistles for hello.")
swimmer(WHT,'d8f1ed','afd7e9','none')
puff((0,.158,-.064),(.33,.249,.299),WHT)
trim((0,-.019,-.346),(.194,.087,.136),MILK)
smile((0,-.03,-.484),.916)
pupils(.021,-.354,.212,.889)
blowhole(.386)

toy("dolphin","Skipping Stone",3,"Just one more jump before bedtime.")
swimmer(SKY,MILK,BLUE,'none')
puff((0,-.037,-.361),(.167,.088,.226),SKY,1,n=18)
trim((0,-.074,-.374),(.148,.061,.196),MILK)
pupils(.079,-.373,.198,.897)
point((0,.246,.086),.216,.128,BLUE,2,-25)
hoop((0,.031,-.27),(.39,.341),.029,PEACH,FELT,0,n=26)

toy("narwhal","Sprinkle Horn",3,"Uses the pointy end to pick up donuts.")
swimmer('96ccea',MILK,PERI,'joy')
tube([(0,.217,-.172),(0,.587,-.286)],[.097,.008],CORN,FELT,2,n=12)
for j in range(4):hoop((0,.269+.067*j,-.189-j*.019),.081-.014*j,.014,PINK,FELT,plane='xz',n=14)
for i in SIDES:
    for j in range(3):trim((i*(.159+j*.054),.252-.018*j,-.11),.032,WHT,n=10)

toy("hammerhead","Wide Awake",4,"Can watch both sides of the cabinet at once.")
puff((0,-.071,0),(.298,.339,.375),STEEL)
boxy((0,.14,-.12),(.934,.246,.388),SKY,1,.116)
for i in SIDES:
    trim((.402*i,.147,-.261),(.101,.114,.064),MILK)
    trim((.384*i,.107,-.328),(.054,.022,.01),PINK)
pupils(.17,-.324,.402,.856)
flippers(.292,-.121,.053,BLUE,2,.842,66)
point((0,.178,.113),.274,.13,BLUE,2,-17)
smile((0,-.066,-.383),1.032)

toy("puffin","Fish Courier",1,"Charges a small delivery fee payable in fish.")
bird(COAL,PEACH,belly=MILK)
for i in SIDES:trim((i*.151,.113,-.309),(.141,.151,.049),MILK,(0,-i*17,i*26))
pupils(.133,-.362,.156,.927)
trim((0,.078,-.399),(.079,.089,.119),GOLD,mask=2)
trim((0,.057,-.458),(.066,.066,.087),PEACH)
tuft((0,.392,-.034),.615,COAL,1)
toy("pelican","Pouch Potato",2,"Has enough room in that beak for a toothbrush.")
bird(MILK,GOLD,wings=STEEL);tuft((0,.392,.018),.734,WHT)
puff((0,-.013,-.339),(.213,.144,.226),GOLD,2,taper=.127,n=18)
trim((0,.074,-.368),(.229,.049,.243),PEACH)
trim((.129,.121,-.489),(.044,.054,.061),MINT)
trim((.129,.138,-.547),.015,INK)

toy("gull","Chip Thief",0,"Has a sixth sense for unattended fries.")
bird(WHT,GOLD,wings=STEEL)
boxy((.092,.079,-.462),(.331,.046,.066),CORN,0,.018,-11)
cap((-.093,.344,.027),.871,TEAL)
for i in SIDES:trim((i*.161,.232,-.303),(.063,.017,.016),INK,(0,0,19*i))

toy("flamingo","Pink Stand",3,"The other leg is on a very long lunch break.")
puff((0,-.059,.063),(.306,.211,.343),PINK)
tube([(-.197,-.059,-.139),(-.276,.085,-.103),(-.227,.274,0),(-.042,.331,0)],[.091,.076,.082,.106],PINK,FELT,1)
puff((.011,.31,-.013),(.212,.182,.173),PINK)
pupils(.341,-.17,.087,.583)
tube([(.021,.281,-.163),(.116,.217,-.239),(.121,.146,-.269)],[.071,.051,.023],INK,FELT,0)
flippers(.289,-.058,.078,ROSE,2,.768,37)
tube([(0,-.173,0),(0,-.434,.021)],.019,PEACH)
trim((0,-.434,-.026),(.097,.043,.132),PEACH)
bloom((.177,.368,-.084),.072,CORN)

toy("buoy","Bob Along",0,"Has been waving at the same ship for years.")
puff((0,-.084,0),(.339,.272,.338),RED)
bands(-.046,.332,[MILK,MILK],.026,.034)
boxy((0,.233,0),(.084,.308,.093),TEAL,2,.039)
trim((0,.381,0),.11,CORN)
face((0,-.096,-.344),.13,.813,'joy',offset=.021)
hoop((0,-.356,0),.091,.025,COAL,n=14)

toy("lighthouse","Beacon",4,"Runs on four batteries and a deep love of boats.")
lathe((0,0,0),[(-.467,.306),(-.427,.31),(.207,.173)],WHT,FELT,0,n=20)
for y,r in ((-.294,.28),(-.054,.233),(.193,.252)):bread(y,RED,r,.075)
boxy((0,.293,0),(.246,.251,.24),CORN,0,.031)
point((0,.396,0),.159,.24,RED,1)
for i in SIDES:tube([(.154*i,.211,0),(.154*i,.402,0)],.018,DARK)
face((0,.068,-.214),.093,.716,'wink',offset=.025)

toy("sailboat","Tack Tick",1,"Has never agreed with a headwind.")
puff((0,-.208,0),(.454,.193,.278),BLUE,1,e=.77,taper=.34)
tube([(0,-.133,0),(0,.496,0)],.022,COCOA)
for i in SIDES:
    puff((i*.142,.164-.057*i,.003),(.126,.244-.041*i,.084),MILK if i<0 else RED,0 if i<0 else 2,(0,0,14*i),e=.48,taper=-.607,n=18)
boxy((.083,.441,0),(.167,.086,.045),CORN,0,.012)
face((0,-.161,-.285),.136,.778,'cat',offset=.005)

toy("message","Bottle Post",0,"Contains a map to the other side of the glass.")
puff((0,-.076,.041),(.276,.361,.29),MINT,1,e=.627)
lathe((0,0,.035),[(.179,.207),(.299,.116),(.431,.118)],TEAL,FELT,2,n=18)
bread(.424,BISCUIT,.106,.089,0)
boxy((0,-.027,-.233),(.379,.236,.069),OAT,0,.033,-14)
face((0,.004,-.277),.093,.629,'happy',offset=.006)
bow((0,.262,-.093),.87,RED)

toy("beachball","Volley",1,"Last seen bouncing into the car park.")
for j in range(8):
    a=j*TAU/8
    puff((sin(a)*.19,0,cos(a)*.19),(.174,.411,.243),[BERRY,MILK,SKY,MILK,CORN,MILK,MINT,MILK][j],1 if j%2==0 else 0,(0,j*45,0),n=18)
trim((0,.374,0),(.133,.064,.135),RED,mask=2)
face((0,.044,-.427),.144,.936,'joy',offset=.037)

toy("sandcastle","Fort Crumble",5,"Built to withstand every tide except the next one.")
boxy((0,-.161,0),(.728,.416,.599),BISCUIT,1,.063)
for x,y in ((-.273,.0),(.273,.0),(0,.171)):
    lathe((x,y,.006),[(-.254,.158),(.178,.124),(.19,.152),(.239,.151)],SAND,FELT,1,n=16)
    for j in range(5):boxy((x+.112*sin(j*TAU/5),y+.249,.112*cos(j*TAU/5)),(.078,.099,.078),OAT,1,.015)
tube([(0,.371,0),(0,.568,0)],.013,CHOC)
boxy((.092,.526,0),(.189,.078,.034),BERRY,2,.013)
face((0,-.111,-.309),.12,.868,'happy',offset=.002)
star((-.281,-.242,-.299),.083,PEACH,depth=.227)

toy("bucket","Sand Scoot",1,"Has a tiny shovel on permanent loan.")
drink(.366,-.399,.219,PEACH)
bands(.204,.368,[CORN,MILK],.028,.059)
bread(.193,OAT,.343,.089,0)
tube([(-.053,.19,0),(.201,.469,0)],.034,TEAL,SHELL)
hoop((.23,.487,0),(.078,.07),.024,TEAL,SHELL,n=15)
tube([(.362*cos(i*pi/16),.173-.369*sin(i*pi/16),-.234*sin(i*pi/16)) for i in range(17)],.022,SKY)
face((0,-.017,-.339),.144,.81,'open',offset=.021)

toy("lifering","SOS Donut",0,"A donut that has taken swimming lessons.")
hoop((0,0,0),.311,.134,RED,FELT,1,n=36)
for j in range(4):
    pts=[(.312*sin(j*pi/2+i*.069),.312*cos(j*pi/2+i*.069),0) for i in range(-3,4)]
    tube(pts,.141,MILK,FELT,0,n=12,caps=False)
hoop((0,0,0),.46,.021,GOLD,FELT,2,n=36)
face((0,.319,-.144),.092,.611,'wink',offset=.001)

toy("anchor","Bottom Bob",0,"Enjoys a quiet afternoon at the bottom of the pile.")
hoop((0,.317,0),.109,.045,PERI,FELT,1,n=19)
tube([(0,.214,0),(0,-.32,0)],.076,BLUE,FELT,1)
boxy((0,.079,0),(.566,.169,.169),PERI,1,.067)
curve((-.392,-.138,0),(0,-.562,0),(.392,-.138,0),.065,BLUE,FELT,1)
for i in SIDES:point((i*.373,-.159,0),.172,.107,SKY,2,i*25)
face((0,.106,-.093),.093,.549,'happy',offset=.002)

toy("submarine","Deep Sleeper",5,"Dives to record depths to avoid the alarm clock.")
puff((0,-.034,0),(.493,.307,.331),CORN,1,e=.807)
boxy((0,.266,0),(.327,.211,.246),GOLD,2,.073)
tube([(-.055,.297,0),(-.055,.467,0),(-.197,.467,0)],.039,TEAL,FELT)
tailfins(RED,.412,-.036,0,.72)
goggles(.023,-.322,.107,TEAL)
smile((0,-.116,-.334),.836)
for i in SIDES:trim((i*.331,-.163,-.199),(.09,.062,.063),RED)

toy("snorkel","Mask Buddy",1,"Googled goggles and got very confused.")
boxy((0,0,0),(.727,.392,.306),TEAL,1,.136)
goggles(.027,-.14,.151,CORN)
tube([(.08,-.208,-.049),(.259,-.253,-.049),(.41,-.1,-.024),(.41,.32,0)],.052,PEACH,FELT,2)
boxy((.409,.368,0),(.128,.144,.133),CORN,0,.051)
smile((0,-.099,-.188),.718,c=WHT)

toy("diver","Bathysphere",2,"Still waiting for clearance to explore the bathtub.")
bib(BLUE,'none',STEEL,COAL)
puff((0,.139,-.058),(.383,.349,.373),GOLD,1)
trim((0,.153,-.379),(.266,.239,.098),DARK,n=24)
hoop((0,.157,-.397),(.263,.244),.035,BISCUIT,FELT,2,n=24)
for i in SIDES:
    ball((i*.11,.167,-.471),(.029,.047,.018),AZURE,BULB,n=12)
    trim((i*.373,.142,-.072),(.074,.121,.114),CARAMEL)
smile((0,.121,-.484),.71,c=MILK)
flippers(.351,-.156,-.081,BLUE,s=.863)

toy("treasure","Loose Doubloons",4,"Buried in the laundry basket for three long years.")
boxy((0,-.139,0),(.781,.411,.541),CARAMEL,1,.063)
puff((0,.173,.083),(.391,.226,.242),COCOA,1,e=.75)
for i in SIDES:boxy((i*.299,-.103,0),(.079,.516,.571),GOLD,2,.032)
for j in range(5):ball((.121*(j-2),.121,-.192),(.079,.089,.033),CORN,CHROME,rot=(j*9,0,2*j),n=14)
face((0,-.098,-.281),.144,.864,'joy',offset=0)
star((0,-.257,-.287),.069,GOLD,SHELL,depth=.227)

toy("coral","Reef Bouquet",2,"A high-rise apartment for very small fish.")
puff((0,-.218,0),(.366,.189,.291),LAV,2,e=.74)
for j in (-1,0,1):
    x=j*.187;y=.403-abs(j)*.124
    tube([(x*.82,-.13,0),(x,.141,.033),(x*1.26,y,0)],[.096,.074,.051],ROSE,FELT,1)
    for i in SIDES:tube([(x,.099,0),(x+.109*i,y-.035,-.017)],.043,PEACH,FELT,1)
face((0,-.197,-.303),.129,.74,'cat',offset=.013)
star((.211,-.112,-.24),.093,CORN,depth=.231)
