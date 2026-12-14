# Sugar Street • pastry case, breakfast counter and the late-night snack bar
def drink(radius,base,top,c,m=1):
    lathe((0,0,0),[(base,radius*.69),(base+.035,radius*.79),(top-.046,radius),(top,radius*.96)],c,FELT,m,n=26)
def straw(p,c=RED):
    x,y,z=p
    tube([p,(x+.061,y+.29,z),(x+.168,y+.366,z)],.034,c,SHELL,2)
    for j in range(4):trim((x+.013*j,y+j*.058+.082,z),(.037,.015,.036),WHT,(0,0,-13))
def swirl(p,r,c,m=0):
    x,y,z=p
    pts=[];radii=[]
    for j in range(46):
        u=j/45;a=u*TAU*2.7
        pts.append((x+sin(a)*r*(1-u),y+r*(u+u**6*.33),z+cos(a)*r*(1-u)))
        radii.append(r*(.51-.48*u**3))
    tube(pts,radii,c,FELT,m,n=10)
def chips(z=.0,c=COCOA):
    for i in range(10):
        a=TAU*i/10+.12;r=.326+.022*cos(7*a)
        trim((r*sin(a),r*cos(a),z),(.047,.052,.028),c,(0,0,43*i),n=10,e=.68)
def bread(y,c=BISCUIT,s=.42,h=.108,mask=1):
    puff((0,y,0),(s,h,s*.96),c,mask,e=.65,n=24)
def bowl(y,c=SKY,r=.438):
    lathe((0,y,0),[(-.372,r*.467),(-.341,r*.547),(-.211,r*.827),(-.058,r),(.012,r),(.024,r*.924)],c,FELT,1,n=28)
    hoop((0,y,0),r,.032,MILK,FELT,plane='xz',n=26)

toy("candy","Twist Ending",0,"Gets unwrapped at the very end of the story.")
puff((0,0,0),(.339,.307,.302),PINK,1,e=.82)
for i in SIDES:
    puff((i*.411,0,0),(.213,.142,.136),BERRY,2,(0,0,-i*90),taper=.54,n=16)
    hoop((i*.317,0,0),.097,.026,CORN,FELT,plane='yz',n=14)
face((0,.04,-.299),.131,.87,'wink',offset=.014)
for j in (-1,1):trim((0,j*.238,-.205),(.176,.026,.021),MILK)

toy("chocolate","Block Party",2,"Breaks into smaller parties on request.")
boxy((0,0,0),(.583,.843,.286),COCOA,0,.056)
for j in range(2):
    for i in SIDES:boxy((.137*i,.306-j*.167,-.158),(.248,.174,.081),CHOC,0,.031)
boxy((0,-.162,-.042),(.609,.54,.343),BERRY,1,.048)
boxy((0,.092,-.042),(.623,.075,.36),CORN,2,.028,3)
face((0,-.079,-.226),.149,.87,'joy',offset=0)
bow((0,-.297,-.225),.689,SKY)

toy("cookie","Chip Chip",0,"Leaves a trail of crumbs leading back to the shop.")
puff((0,0,0),(.424,.426,.171),BISCUIT,1,e=.81,n=32)
chips(-.124)
face((0,.042,-.171),.146,.898,'cat',offset=0)
for x in (-.23,.066,.21):trim((x,.176,-.148),(.031,.032,.025),COCOA,n=10)

toy("sandwichbiscuit","Midnight Dunk",1,"Wears a cream scarf so you can spot it in the dark.")
for i in SIDES:
    puff((0,0,.115*i),(.405,.406,.091),CHOC,1,e=.72,n=26)
    hoop((0,0,.18*i),.316,.021,COCOA,FELT,2,n=24)
puff((0,0,0),(.379,.379,.109),WHT,0,e=.78)
for j in range(10):trim((.286*sin(j*TAU/10),.286*cos(j*TAU/10),-.196),.023,CREAM,n=8)
face((0,.048,-.211),.141,.85,'joy',offset=-.001)
bloom((-.257,.267,-.15),.093,WHT)

toy("cone","Cone Ranger",2,"Took the scenic route home and lost one scoop.")
point((0,.053,0),.531,.298,BISCUIT,0,180)
for j in range(4):hoop((0,-.021-j*.088,0),.287-.047*j,.024,CARAMEL,FELT,plane='xz',n=19)
puff((0,.189,0),(.367,.294,.354),PINK,1)
scallops(.083,.324,.083,PINK,1,9)
face((0,.20,-.357),.146,.85,'happy')
sprinkles(.387,.231,11);cherry((.043,.463,0),.73)

toy("boba","Pearl Diver",3,"Finds one more pearl every time you look.")
drink(.357,-.439,.268,'cea17a')
bands(.267,.366,[MILK,BERRY],.028,.043)
puff((0,.26,0),(.364,.089,.365),MILK,0,e=.76)
straw((.07,.23,0),TEAL)
for j in range(9):
    a=(j-4)*.33
    trim((.294*sin(a),-.285+.052*(j%2),-.292*cos(a)),.056,COAL,n=12)
face((0,.018,-.334),.133,.81,'open',offset=.022)

toy("pop","Polar Pop",1,"Keeps the other prizes cool on crowded days.")
boxy((0,.094,0),(.609,.736,.356),MINT,1,.164)
boxy((0,-.34,0),(.121,.391,.092),OAT,0,.046)
for i in SIDES:boxy((i*.137,.254,-.168),(.071,.243,.042),TEAL,2,.02)
face((0,.018,-.179),.142,.87,'sleep',offset=0)
bloom((-.213,.353,-.14),.079,MILK)

toy("gumballs","Bubble Bank",5,"A vending machine inside a vending machine.")
lathe((0,0,0),[(-.461,.34),(-.421,.382),(-.36,.35),(-.136,.274),(-.085,.327)],RED,FELT,1,n=24)
boxy((0,-.267,-.302),(.215,.207,.073),SKY,0,.031)
boxy((0,-.25,-.355),(.136,.057,.055),CORN,2,.021,14)
puff((0,.122,0),(.384,.343,.378),'b5e9ea',0)
for j in range(13):
    a=j*TAU/13
    trim((.303*sin(a),.127+.245*cos(a),-.186),.083,[BERRY,GOLD,PERI,MINT,LIME][j%5],n=12)
face((0,.178,-.386),.129,.83,'wink',offset=.019)
bread(.407,RED,.234,.069)
trim((0,.489,0),.061,GOLD)

toy("jellymold","Jiggle Bell",1,"Continues dancing long after the music stops.")
puff((0,-.047,0),(.379,.298,.364),'f46f98',1,e=.72,taper=-.136)
for j in range(10):
    a=TAU*j/10
    if j not in (4,5,6):trim((.34*sin(a),-.09,.338*cos(a)),(.099,.254,.103),BERRY,(0,j*36,0),2)
swirl((0,.247,0),.169,MILK)
face((0,-.023,-.396),.128,.849,'joy',offset=.01)
bread(-.357,WHT,.439,.057,0)

toy("pretzel","Twisty",1,"Still trying to work out which end is which.")
pts=[(.417*sin(j*TAU/42),.235*sin(j*TAU*2/42),.045*cos(j*TAU/42)) for j in range(42)]
tube(pts,.086,CARAMEL,FELT,1,n=12,closed=True)
curve((-.327,-.178,-.062),(0,-.344,-.103),(.327,-.178,-.062),.096,BISCUIT,FELT,2)
pupils(-.217,-.175,.125,.799)
smile((0,-.256,-.193),.711)
for j in range(9):
    i=j*4+2;x,y,z=pts[i]
    boxy((x,y,z-.085),(.035,.034,.023),WHT,0,.006,j*20)

toy("cinnamon","Cinna Swirl",2,"Has a map of the bakery hidden in the icing.")
puff((0,0,0),(.421,.425,.253),BISCUIT,1,e=.72,n=28)
pts=[]
for j in range(64):
    a=j*.236;r=.019+j*.00569
    pts.append((sin(a)*r,cos(a)*r,-.263+.106*(j/64)**5))
tube(pts,.023,COCOA,FELT,2)
for j in range(3):curve((-.255,.249-.061*j,-.222),(0,.326-.066*j,-.281),(.243,.205-.049*j,-.228),.025,WHT,FELT)
face((0,-.034,-.286),.143,.897,'happy',offset=.001)
toy("waffle","Waffle Iron",3,"Keeps an emergency pool of syrup in every square.")
boxy((0,0,0),(.729,.73,.261),BISCUIT,1,.11)
for i in range(-2,3):
    boxy((i*.145,0,-.131),(.041,.601,.042),OAT,2,.014)
    boxy((0,i*.145,-.131),(.603,.041,.042),OAT,2,.014)
boxy((-.138,.187,-.163),(.211,.173,.052),CORN,0,.024,14)
face((0,-.02,-.166),.167,1,'open',offset=.0)

toy("toast","Pop Up",0,"Just popped in to see how you were doing.")
for i,c in enumerate((CARAMEL,CREAM)):
    boxy((0,-.037,-.062*i),(.652-.098*i,.629-.076*i,.293),c,1-i,.116)
    puff((0,.201,-.062*i),(.406-.045*i,.209-.033*i,.16),c,1-i,e=.73)
face((0,.008,-.224),.143,.886,'joy',offset=.005)
trim((.131,.231,-.213),(.109,.066,.024),BERRY,mask=2)

toy("sunnyegg","Sunny Side",0,"Believes the world is its frying pan.")
for j in range(7):
    a=j*TAU/7
    puff((.257*sin(a),.247*cos(a),0),(.203,.194,.115),WHT,0,n=16)
puff((0,0,-.06),(.268,.266,.199),GOLD)
face((0,.021,-.259),.111,.717,'sleep',offset=.019)
trim((.099,.166,-.192),(.047,.025,.024),CORN,(0,-12,-37))

toy("bacon","Sizzle",0,"Gives a standing ovation every time a pan heats up.")
for j in range(5):
    path=[((j-2)*.096+.036*cos(i*.71),i*.064-.417,.097*sin(i*.625)) for i in range(14)]
    tube(path,.066,BERRY if j%2==0 else CREAM,FELT,1 if j%2==0 else 0)
face((0,.097,-.193),.116,.747,'wink',offset=.022)

toy("milk","Carton Carl",2,"Thinks every expiration date is a birthday.")
boxy((0,-.087,0),(.548,.623,.482),WHT,0,.054)
for i in SIDES:boxy((i*.121,.302,0),(.331,.089,.47),SKY,1,.038,-i*39)
boxy((0,.416,0),(.091,.13,.432),SKY,1,.033)
boxy((0,-.31,0),(.551,.184,.486),BLUE,2,.029)
face((0,.039,-.247),.136,.822,'cat',offset=.001)
star((0,-.299,-.255),.087,MILK,depth=.23)

toy("coffee","Decaf Dave",1,"Has never slept better in his life.")
puff((-.043,-.03,0),(.336,.323,.342),MINT,1,e=.51,n=24)
hoop((-.043,.257,0),.312,.039,MILK,FELT,plane='xz')
trim((-.043,.263,0),(.295,.037,.293),COCOA,n=20)
hoop((.308,-.018,0),(.143,.176),.051,TEAL,FELT,2,n=18)
for x in (-.134,.05):curve((x,.292,0),(x-.123,.357,0),(x,.496,0),.024,MILK,FELT)
face((-.043,.028,-.348),.145,.929,'sleep',offset=.012)

toy("cereal","Loop Lagoon",3,"All swimmers must wear a fruit-flavored life ring.")
bowl(.052,PERI)
bread(.048,MILK,.413,.073,0)
for j in range(11):
    a=TAU*j/11;r=.312 if j%2 else .169
    hoop((sin(a)*r,.113+.019*(j%3),cos(a)*r),.068,.031,[RED,MINT,CORN,LIME][j%4],FELT,2 if j%2 else 0,plane='xz',n=12)
tube([(.183,.063,.052),(.418,.433,.152)],.035,STEEL,SHELL)
trim((.418,.394,.144),(.064,.111,.05),SKY,(0,0,-34))
face((0,-.081,-.421),.132,.826,'open',offset=.017)

toy("salmon","Rice Rider",0,"Caught the last rice ball out of town.")
puff((0,-.105,.003),(.414,.236,.279),WHT,0,e=.623)
puff((0,.113,0),(.472,.127,.333),'fe8559',1,e=.655)
for j in range(-3,4):
    tube([(j*.11-.033,.175,-.287),(j*.11,.229,-.146),(j*.11+.063,.227,.136)],.015,CREAM,FELT)
face((0,-.077,-.285),.155,.824,'cat',offset=.009)

toy("onigiri","Lil Triangle",0,"Secretly filled with a handwritten thank-you note.")
puff((0,0,0),(.369,.376,.294),WHT,1,e=.639,taper=-.443,n=30)
boxy((0,-.253,0),(.249,.253,.611),DARK,0,.049)
face((0,.057,-.302),.148,.807,'joy',offset=.014)
for i in range(5):trim((i*.049-.116,.257+sin(i*4)*.026,-.238),(.015,.028,.013),CHOC,(0,0,i*67),n=8)

toy("ramen","Noodle Pool",4,"There are two perfectly good ladders at the deep end.")
bowl(.091,BERRY,.457)
bread(.079,GOLD,.427,.061,0)
for i in range(6):
    tube([(.302*sin(.64*j+i*.127),.151+i*.006,(i-2.5)*.064+j*.002) for j in range(12)],.021,CORN,FELT)
for i in SIDES:tube([(.153+.05*i,.076,.132),(.271+.106*i,.554,.21)],.021,CHOC)
for r,c in ((.129,MILK),(.078,GOLD)):trim((-.21,.181,-.136),(r,.047,r),c,(34,0,0))
trim((-.222,.208,-.169),(.066,.044,.059),GOLD)
face((0,-.056,-.428),.139,.881,'happy')

toy("hotdog","Frank Furter",1,"Never leaves home without a spare bun.")
for i in SIDES:puff((0,-.033,.167*i),(.447,.19,.127),BISCUIT,1,e=.797)
puff((0,.088,0),(.522,.143,.133),'dc5346',0,e=.78)
tube([(.041*i-.361,.217,sin(i*1.38)*.068) for i in range(19)],.021,CORN,FELT,2)
face((0,-.006,-.292),.146,.828,'wink',offset=.005)

toy("burger","Stack Attack",5,"Asks for extra pickles and a structural engineer.")
bread(-.288,BISCUIT,.415,.103)
bread(-.167,COCOA,.439,.086,0)
boxy((0,-.102,0),(.705,.071,.702),CORN,0,.027)
bread(-.026,RED,.403,.069,0)
scallops(.037,.334,(.173,.066,.143),LEAF,count=10)
puff((0,.176,0),(.439,.216,.434),BISCUIT,1,taper=-.154,n=26)
for j in range(13):
    u=TAU*j/13;r=.276-.096*(j%2)
    trim((sin(u)*r,.326+.041*(j%2),cos(u)*r),(.017,.013,.035),WHT,(0,j*43,0),n=9)
face((0,.164,-.449),.143,.814,'cat',offset=.018)

toy("fries","Spud Choir",2,"One fry is always a little out of tune.")
for j in range(11):
    x=(j%6-2.5)*.107
    boxy((x,.207,.058 if j<6 else -.082),(.105,.49+.108*cos(j*4),.115),CORN if j%2 else GOLD,0,.028,-x*51)
puff((0,-.166,0),(.349,.257,.243),RED,1,e=.446,taper=.134)
face((0,-.118,-.245),.131,.889,'joy',offset=.006)
star((0,-.318,-.226),.072,GOLD,FELT,2,depth=.3)

toy("pizza","Last Slice",3,"Everyone is too polite to take the last piece.")
for j,c in enumerate((BISCUIT,RED,CORN)):
    puff((0,.018,-j*.046),(.301-.024*j,.409-.021*j,.131),c,1 if j==2 else 0,e=.646,taper=.739)
for x,y in ((-.224,.216),(.137,.251),(.187,.085),(-.041,-.149)):
    trim((x,y,-.196),(.071,.072,.031),RED,n=14)
puff((0,.362,-.021),(.444,.095,.146),BISCUIT,2,e=.74)
face((0,.017,-.232),.107,.72,'happy',offset=.009)

toy("taco","Taco Belle",2,"Gets a standing ovation on Tuesdays.")
for j in range(8):
    a=pi*j/7
    trim((.396*cos(a),.296*sin(a)-.045,0),(.107,.12,.146),LEAF,n=12)
    trim((.338*cos(a),.329*sin(a)-.042,-.106),(.073,.079,.061),RED)
for i in SIDES:puff((0,-.108,i*.124),(.439,.328,.161),CORN,1,e=.78,taper=-.29)
face((0,-.06,-.287),.151,.873,'open',offset=.006)
for j in range(8):trim((.32*cos(j*TAU/8),-.117+.23*sin(j*TAU/8),-.257),.021,CARAMEL,n=8)

toy("soda","Fizz Kid",1,"Shaking may cause a very brief fountain.")
drink(.313,-.421,.248,RED)
bands(.248,.317,[WHT,SKY],.031,.063)
bands(-.251,.271,[MILK,CORN],.022,.061)
bread(.284,WHT,.319,.046,0);straw((-.063,.168,0),SKY)
face((0,.031,-.304),.132,.885,'wink')
toy("pie","Cherry Lattice",3,"Grandma sent a spare slice for the driver.")
bowl(.122,BISCUIT,.45)
bread(.12,BERRY,.416,.063,0)
for j in range(-2,3):
    r=.386-.024*j*j
    boxy((.11*j,.189,0),(.055,.043,2*r),OAT,0,.013)
    boxy((0,.201,.11*j),(2*r,.042,.056),BISCUIT,1,.012)
scallops(.142,.409,.065,CREAM,0,16)
cherry((0,.297,0),.73)
face((0,-.003,-.433),.142,.85,'joy')

toy("cheesecake","Velvet Slice",2,"Carried the whole party on a biscuit base.")
for y,h,c,m in ((-.27,.117,CARAMEL,0),(-.048,.37,MILK,1),(.174,.104,BERRY,2)):
    boxy((0,y,0),(.682,h,.609),c,m,.049)
swirl((.068,.232,0),.166,MILK);cherry((-.103,.276,-.138),.68)
face((0,-.014,-.316),.155,.889,'cat',offset=.001)

toy("croissant","Croissy",1,"Has almost a thousand layers and two very good sides.")
for j in range(-3,4):
    r=.202-.031*abs(j);a=.425*j
    puff((.423*sin(a),.401*cos(a)-.266,0),(.139-.012*abs(j),r,r*1.059),BISCUIT if j%2 else CARAMEL,1 if j%2 else 2,(0,0,-j*25),e=.776,n=18)
face((0,.129,-.219),.153,.88,'sleep',offset=.033)
for i in SIDES:trim((i*.231,.167,-.151),(.036,.024,.013),CREAM)

toy("baguette","Pierre",0,"Too tall for the bread box. Too proud to bend.")
puff((0,0,0),(.217,.516,.203),BISCUIT,1,e=.791)
for j in range(3):
    trim((-.021,.247+j*.088,-.191+j*.021),(.139,.033,.024),MILK,(0,0,25),2)
face((0,-.017,-.214),.098,.707,'cat',offset=.019)
boxy((0,-.318,0),(.414,.294,.389),SKY,0,.102)
bow((0,-.224,-.202),.787,RED)

toy("dango","Dango Trio",1,"Takes the definition of a balanced diet very literally.")
tube([(0,-.538,0),(0,.432,0)],.032,BISCUIT,FELT)
for j in (-1,0,1):
    puff((0,j*.294,0),(.231,.171,.221),[LIME,WHT,PINK][j+1],1 if j else 0)
    face((0,j*.294+.019,-.223),.081,.56,['open','sleep','wink'][j+1],offset=.013)

toy("peppermint","Mint Hook",0,"Offers the claw a hand on difficult days.")
path=[(-.17,-.444+j*.056,0) for j in range(13)]
path+=[(-.196*cos(j*pi/12)+.026,.228+.188*sin(j*pi/12),0) for j in range(1,13)]
tube(path,.104,MILK,FELT,1,n=12)
for j in range(1,len(path)-1,3):tube(path[j:j+2],.107,RED,FELT,2,n=12,caps=False)
bow((-.159,.039,-.103),1.07,MINT)
face((-.169,-.172,-.115),.056,.401,'joy',offset=.012)

toy("honeyjar","Honey Pot",2,"Each batch is independently inspected by a bee.")
puff((0,-.064,0),(.361,.362,.362),GOLD,1,e=.719)
bread(.267,COCOA,.308,.053,0);bread(.339,CARAMEL,.329,.061,0)
label(-.061,-.359,(.478,.236))
face((0,-.023,-.391),.134,.811,'joy',offset=0)
for x in (-.201,.081,.164):
    trim((x,.21,-.289+.25*x*x),(.061,.119-abs(x)*.176,.043),CORN,mask=2)
bloom((.231,.309,-.25),.105,WHT)

toy("mallow","Campfire",0,"Tanned on one side after a weekend away.")
puff((0,0,0),(.329,.339,.327),WHT,1,e=.509,taper=-.061)
bread(.316,OAT,.277,.057,2)
face((0,.029,-.332),.142,.922,'open',offset=.005)
feet(BISCUIT,-.287,.182,-.148,.091,0)
tuft((.025,.388,0),.912,PEACH)

toy("gummy","Bearly Chewy",1,"Bounces back from every setback. Twice.")
bib('f15b65','none','ff988c')
roundears(.331,.253,-.067,.121,BERRY,ROSE)
flippers(.303,-.156,-.215,BERRY,1,.937,-37)
snout((0,.048,-.354),.986,ROSE,CHOC)
for i in SIDES:trim((.224*i,-.288,-.273),(.073,.071,.021),PINK)

toy("ginger","Snap Button",3,"Needs help reaching the button on the back.")
puff((0,.207,0),(.307,.294,.177),CARAMEL)
puff((0,-.116,0),(.226,.257,.158),CARAMEL)
for i in SIDES:
    tube([(i*.113,-.158,0),(i*.23,-.394,0)],.123,CARAMEL,FELT,1)
    tube([(i*.121,-.053,0),(i*.397,.039,0)],.107,CARAMEL,FELT,1)
    tube([(i*.284,.07,-.078),(i*.323,-.044,-.077)],.017,WHT)
    tube([(i*.135,-.319,-.104),(i*.274,-.273,-.102)],.017,WHT)
face((0,.246,-.183),.136,.856,'happy',offset=.012)
bow((0,-.015,-.165),.88,RED);buttons(0,-.112,-.162,MINT,.036,2)

toy("mintchip","Choco Cub",4,"The chips in those ears are strictly decorative.")
puff((0,.067,0),(.403,.354,.356),MINT)
roundears(.318,.284,-.048,.133,MINT,CHOC)
puff((0,-.207,.016),(.437,.236,.391),COCOA,2,e=.69)
scallops(-.083,.35,.073,MINT,1,13)
snout((0,.083,-.339),.921,MILK)
pupils(.15,-.316,.16)
for j in range(8):
    a=TAU*j/8
    boxy((.293*sin(a),.059+.27*cos(a),-.238),(.064,.045,.044),CHOC,0,.013,j*27)

toy("eclair","Long John",0,"Says the filling is a family secret. It is custard.")
puff((0,-.071,0),(.493,.193,.235),BISCUIT,1,e=.74)
puff((0,.069,0),(.467,.146,.219),COCOA,2,e=.738)
tube([(.04*j-.354,.212-.067*abs(j/9-1)**2,sin(j*1.23)*.099) for j in range(19)],.019,MILK,FELT)
face((0,-.048,-.247),.157,.826,'wink',offset=.007)

toy("parfait","Tall Order",4,"Built one scoop higher than the planning permit.")
point((0,.116,0),.533,.312,SKY,1,180)
bread(-.424,TEAL,.253,.055,2)
bands(.093,.317,[WHT,PINK],.029,.048)
for j,c in enumerate((BISCUIT,PINK,MINT)):
    puff((j*.169-.172,.165+.139*(j%2),.054-.192*(j%2)),.189,c,0,n=18)
swirl((0,.388,-.033),.137,MILK)
cherry((.083,.506,.001),.594)
face((0,-.033,-.273),.127,.76,'happy',offset=.023)

toy("teapot","Tea Rex",4,"Short arms. Absolutely enormous tea parties.")
puff((0,-.059,0),(.356,.318,.344),'8aded3',1,e=.811)
hoop((.339,-.019,0),(.161,.197),.049,TEAL,FELT,2,n=19)
tube([(-.218,-.103,0),(-.411,.021,0),(-.498,.21,0)],[.148,.091,.064],MINT,FELT,1,n=12)
puff((0,.253,0),(.256,.111,.248),TEAL,2)
bloom((0,.385,-.017),.102,PINK)
face((0,-.006,-.348),.153,.904,'joy')
for i in SIDES:trim((i*.197,-.332,-.026),(.093,.071,.113),LEAF)

toy("club","Club Captain",5,"Needs a flag because the sandwich is three floors tall.")
for j in (-1,0,1):boxy((0,.253*j,0),(.712,.129,.646),OAT,1,.058)
for j in (-1,1):
    boxy((0,.138*j,0),(.741,.062,.671),RED,0,.018)
    scallops(.133*j+.044,.302,(.148,.046,.105),LIME,count=10)
    boxy((0,.133*j-.051,0),(.688,.062,.697),CORN,0,.027)
tube([(.171,.264,0),(.171,.546,0)],.012,HONEY)
boxy((.239,.496,0),(.153,.11,.046),BERRY,2,.018)
face((0,.044,-.373),.142,.879,'cat',offset=.002)

toy("dumpling","Pleat Pete",0,"Folded this outfit by hand.")
puff((0,-.059,0),(.423,.337,.372),MILK,1,taper=-.157)
for j in range(8):
    a=j*TAU/8
    trim((.116*sin(a),.204,.116*cos(a)),(.069,.142,.096),CREAM,(32,j*45,0),2)
trim((0,.318,0),(.1,.053,.086),MILK,mask=1)
face((0,-.017,-.371),.134,.813,'sleep')
feet(OAT,-.3,.181,-.19,.078,0)

toy("tart","Tart Shell",3,"Wears an edible sun hat even indoors.")
puff((0,-.048,0),(.399,.284,.383),BISCUIT,1,taper=.178,e=.678)
scallops(.089,.369,(.084,.126,.062),OAT,1,17)
puff((0,.162,0),(.346,.129,.342),CORN,2,e=.695)
for i in SIDES:trim((.167*i,.261,-.05),(.044,.028,.071),HONEY)
leaf((.149,.292,.078),.731,-49)
face((0,-.074,-.383),.161,.874,'happy',offset=.016)
