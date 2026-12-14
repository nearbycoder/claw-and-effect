using UnityEngine;
using System;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
        const float SheetWidth=1048,SheetHeight=794;
        RectTransform sheet;
        const string Quiet="c7d6c4", Light="fffaec", Pad="f5e6c6", Jade="197b70", Terra="a44d38";
        static readonly string[] MaxLabel={"Easier holds","Faster cycles","More rare toys"};
        static readonly string[] Descriptions={"Keep off-center grabs steady","Wind the cable back faster","Find more rare colors"};
        static readonly string[] PowerIcons={"magnet","clasp","badge"};
        static readonly string[] PowerNames={"Buddy magnet","Sticky pads","Prize shower"};
        static readonly string[] PowerText={"Grab two, four times. Get one free after 3 off-beat drops.","Stop prizes from slipping for 6 grabs.","Restock the whole cabinet right now."};
        public void Back()
        {
            if(active==Panel.Inspect)ToPanel(Panel.Album);
            else if(active==Panel.Confirm)ToPanel(Panel.Settings);
            else ToPanel(Panel.None);
        }
        public void Show(Panel next)
        {
            Panel before=active;
            ClearPaper();active=next;building=true;
            board.gameObject.SetActive(next==Panel.None);
            if(next==Panel.None){building=false;return;}
            paper=Box(root,"Pause glass",0,0,W,H);
            var scrim=ShapeAt(paper,0,0,W,H,"122732",0,0,.67f).rectTransform;
            Tap(scrim,Back);
            sheet=ShapeAt(paper,C-SheetWidth*.5f,Y-SheetHeight*.5f,SheetWidth,SheetHeight,"fff0cc",51,1).rectTransform;
            sheet.localScale=Vector3.one*Mathf.Min(1,(R-L-44)/SheetWidth,(B-T-59)/SheetHeight);
            Tap(sheet,()=>{});
            switch(next){
                case Panel.Counter:case Panel.Powers:Shop(next==Panel.Powers);break;
                case Panel.Album:
                    if(before!=Panel.Album&&before!=Panel.Inspect){albumRoom=state.room;page=0;gaps=false;}
                    Album();break;
                case Panel.Map:Map();break;
                case Panel.Tokens:TokenTray();break;
                case Panel.Inspect:Inspect();break;
                case Panel.Settings:Settings();break;
                case Panel.Confirm:Confirm();break;
                case Panel.Help:Help();break;
                case Panel.Finale:Finale();break;
            }
            building=false;
        }
        void Heading(string icon,string title,string subtitle,bool cash=false)
        {
            Icon(sheet,icon,37,28,91);
            Type(sheet,title,145,23,cash?486:768,58,44,Ink,Left);
            Type(sheet,subtitle,147,80,cash?495:747,39,24,Sub,Left,false);
            if(cash){
                var wallet=ShapeAt(sheet,660,38,235,68,Pine,36,2).rectTransform;
                Icon(wallet,"coin",8,2,64);
                Type(wallet,Money(state.coins),73,0,144,68,34,Milk,Right);
            }
            Button(sheet,"×",929,35,75,75,Coral,Back,49);
        }
        RectTransform Tile(float x,float y,float w,float h,string color=Light)
            =>ShapeAt(sheet,x,y,w,h,color,27,0).rectTransform;
        void Caption(RectTransform r,string header,string body,float x,float y,float w,int size=29)
        {
            Type(r,header,x,y,w,39,size,Ink,Left);
            Type(r,body,x,y+40,w,34,22,Sub,Left,false);
        }
        void Shop(bool powers)
        {
            Heading("bag","Prize shop","Trades never remove album stamps.",true);
            Button(sheet,"Upgrades",43,135,468,62,!powers?Jade:"ebd7b1",()=>ToPanel(Panel.Counter),28,false,!powers?Snow:Ink);
            Button(sheet,"Trade for powers",530,135,475,62,powers?Jade:"ebd7b1",()=>ToPanel(Panel.Powers),28,false,powers?Snow:Ink);
            int bag=state.BagCount,worth=state.BagPrice;
            var bagPanel=Tile(43,215,962,105,"ffe2a1");
            Icon(bagPanel,"coin",15,13,78);
            Caption(bagPanel,bag==1?"1 prize in your bag":bag+" prizes in your bag",
                bag==0?"Catch more plushies to trade here.":"Worth "+worth.ToString("N0")+" coins in total",107,16,495);
            Button(bagPanel,"Sell all   +"+Money(worth),630,19,305,66,bag>0?Terra:"bdab90",
                bag>0?(Action)game.Sell:null,28);
            if(powers){Powers(bag);return;}
            var panel=Tile(43,337,962,111,"c9eed8");
            Icon(panel,"clasp",15,14,83);
            bool max=state.grade==Run.Grades-1;
            int g=state.grade,price=state.UpgradeCost;
            string headline="Wider claw   •   LV "+state.Level;
            string text=Run.Reach(state.furthest,g);
            string action;
            Action trigger=null;
            if(max){
                headline=state.won?"Champion claw":state.NextReady?"Next cabinet ready":"Cabinet checklist";
                text=state.won?"Parade complete! Keep filling your album.":state.NextReady?
                    Catalog.RoomsList[state.furthest+1]+"  •  8 bonus tokens":
                    ProgressGoal();
                action=state.won?"Trophy":state.NextReady?"Move on":"Show album";
                trigger=()=>{if(state.won)ToPanel(Panel.Finale);else if(state.NextReady)game.Upgrade(0);else ToPanel(Panel.Album);};
            }else{
                int next=Run.HighestFor(g+1);
                text+="  to  "+Run.Reach(state.furthest,g+1);
                text+=next!=Run.HighestFor(g)?"   •   Unlock "+Catalog.Names[state.furthest*Catalog.Slots+next]:"   •   Wider reach";
                action="Grow    "+Money(price);
                if(state.coins>=price)trigger=()=>game.Upgrade(0);
                else if(state.CanGrow){action="Sell & grow   "+Money(price);trigger=()=>{state.SellBag();game.Upgrade(0);};}
            }
            Caption(panel,headline,text,107,17,506);
            var btn=Button(panel,action,630,20,305,70,trigger!=null?Coral:"a6bba7",trigger,27);
            if(!max&&state.coins<price&&!state.CanGrow)
                Type(panel,Money(price-state.coins-worth)+" more",634,85,290,22,17,Ink);
            for(int i=0;i<3;i++)
            {
                int index=i;int rank=state.mods[i],cost=state.ModPrice(i);
                var row=Tile(43,462+i*96,962,86);
                Icon(row,i==0?"clasp":i==1?"timer":"badge",23,9,69);
                Caption(row,Run.ModNames[i]+"   "+rank+"/6",rank==6?MaxLabel[i]:Descriptions[i],108,6,486,27);
                string buy=rank==6?"Maxed":!state.ModAccess(i)?"Cabinet "+(rank+1):"Upgrade   "+Money(cost);
                bool ok=state.ModAccess(i)&&state.coins>=cost;
                Button(row,buy,630,13,305,57,ok?Jade:"a1b8aa",ok?()=>game.Upgrade(index):(Action)null,24);
            }
        }

        void Powers(int bag)
        {
            for(int i=0;i<3;i++){
                int index=i,cost=state.PowerCost(i),total=state.CostOf(cost);
                bool ok=bag>=cost;
                var row=Tile(43,337+i*140,962,127);
                Icon(row,PowerIcons[i],13,17,95);
                int available=i==0?state.magnet:i==1?state.sticky:0;
                string qty=available>0?"   •   "+available+" left":"";
                Caption(row,PowerNames[i]+qty,PowerText[i],126,14,500);
                Type(row,ok?"Trades your cheapest prizes worth "+Money(total)+" coins":"Collect "+(cost-bag)+" more to trade",
                     126,85,487,28,19,Sub,Left,false);
                Button(row,"Trade "+cost+(cost==1?" prize":" prizes"),630,28,305,67,ok?Mint:"a1b8aa",ok?()=>game.Exchange(index):(Action)null,27);
            }
        }

        void TokenTray()
        {
            Heading("ticket","Lucky bell",state.tickets+" / "+Run.TicketsMax+" tokens   •   One free token every 9 seconds of play.");
            var tile=Tile(43,150,962,449,"ffe4a5");
            Icon(tile,"coin",107,93,169);
            Icon(tile,"badge",689,86,163);
            Icon(tile,"royalduck",323,19,312);
            Type(tile,"Turn up to three prizes into rare colors",28,316,906,61,36,Ink);
            Type(tile,"One turns gold for 4× value. The others turn sorbet for 2×.",28,382,906,41,25,Sub);
            Button(sheet,game.BellReady?"Ring for 7 tokens":state.tickets<8?"Save 8 tokens to ring":"No plain prizes in reach",
                121,625,806,79,game.BellReady?Coral:"9eac94",game.BellReady?(Action)game.RingBell:null,32,true);
            Type(sheet,"Keep one token to play. If you run out, tap REFILL for 4 free drops.",54,712,940,44,22,Ink);
        }
        static readonly string[] ShortRoom={"Cove","Sugar","Tide","Hollow","Stars","Parade"};
        int albumRoom;
        bool gaps;
        RectTransform modelArea;
        public bool ModelHit(Vector2 screen)=>active==Panel.Inspect&&modelArea&&
            RectTransformUtility.RectangleContainsScreenPoint(modelArea,screen,game.Lens);
        void Model(RectTransform parent,int id,int variant,float x,float y,float width)
        {
            var item=Box(parent,"Turntable",x,y,width,width).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            item.raycastTarget=false;item.texture=game.Preview(id,variant);
        }
        void Album()
        {
            Heading("book","Plush album",state.AlbumCount+" / "+Catalog.Count+" toys    •    "+state.Variants+" / "+(Catalog.Count*3)+" color stamps");
            for(int i=0;i<Catalog.Rooms;i++){
                int zone=i;
                bool here=albumRoom==zone;
                var tab=Button(sheet,"",43+i*162,133,152,61,here?Jade:"ead8b2",
                    ()=>{albumRoom=zone;page=0;ToPanel(Panel.Album);},23);
                Icon(tab,Catalog.Star(zone),5,4,54);
                Type(tab,ShortRoom[i],57,1,88,57,22,here?Snow:Ink);
            }
            var ids=new System.Collections.Generic.List<int>();
            for(int j=0;j<Catalog.Slots;j++){
                int id=albumRoom*Catalog.Slots+j;
                if(!gaps||state.counts[id]==0)ids.Add(id);
            }
            int pages=Math.Max(1,(ids.Count+9)/10);
            page=Mathf.Clamp(page,0,pages-1);
            Type(sheet,Catalog.RoomsList[albumRoom]+"   •   "+state.RoomCount(albumRoom)+" / "+Catalog.Slots,
                44,201,535,45,24,Ink,Left);
            Type(sheet,albumRoom>state.furthest?"Unlock this cabinet to play":"Tap a toy to turn it around",572,201,428,45,22,Sub,Right,false);
            for(int j=0;j<10&&page*10+j<ids.Count;j++){
                int id=ids[page*10+j];
                bool found=state.counts[id]>0;
                bool star=Catalog.Star(albumRoom)==id;
                var row=Tile(43+(j%5)*194,253+(j/5)*209,184,199,star?"ffe2a1":found?Light:"ecdfbd");
                int edition=(state.discoveries[id]&1)!=0?0:(state.discoveries[id]&2)!=0?1:found?2:0;
                var image=Icon(row,Catalog.Portrait(id,edition),35,5,114);
                if(!found)image.color=Hex("94a5a2",.78f);
                if(star)Icon(row,"badge",5,4,43);
                Type(row,Catalog.Names[id],5,117,174,39,21,Ink);
                if(found){
                    Type(row,"×"+state.counts[id],13,156,67,32,20,Sub,Left);
                    for(int n=0;n<3;n++){
                        int mask=state.discoveries[id]&(1<<n);
                        var stamp=ShapeAt(row,84+n*30,161,23,23,mask==0?"d6d4ba":n==0?Mint:n==1?"bd7ad5":Lemon,12,2);
                        if(mask!=0)Type(stamp.rectTransform,"•",0,-3,23,25,20,Snow);
                    }
                }else{
                    Type(row,state.CanFit(id)?"Ready to catch":"Claw LV "+Run.Required(id),4,157,176,31,18,Sub);
                }
                Tap(row,()=>{inspected=id;dye=edition;ToPanel(Panel.Inspect);});
            }
            if(ids.Count==0){
                Icon(sheet,"trophy",434,293,184);
                Type(sheet,"All 50 found!",42,501,964,70,39,Ink);
            }
            Button(sheet,gaps?"Show all":"Missing only",43,686,244,68,gaps?Terra:Jade,()=>{gaps=!gaps;page=0;ToPanel(Panel.Album);},25);
            Button(sheet,"‹",329,685,78,69,Jade,()=>{page=(page+pages-1)%pages;ToPanel(Panel.Album);},41);
            for(int n=0;n<pages;n++){
                int index=n;
                Button(sheet,(n+1).ToString(),425+99*n,686,81,68,page==n?Coral:"e6d6b6",
                    ()=>{page=index;ToPanel(Panel.Album);},26,false,page==n?Snow:Ink);
            }
            Button(sheet,"›",925,685,78,69,Jade,()=>{page=(page+1)%pages;ToPanel(Panel.Album);},41);
        }
        void Inspect()
        {
            int id=inspected;
            Heading("book",Catalog.Names[id],Catalog.RoomsList[Catalog.Zone(id)]+"   •   Claw level "+Run.Required(id)+"   •   No. "+(id+1).ToString("000"));
            modelArea=Tile(43,148,447,505,"d9eee1");
            Model(modelArea,id,dye,17,5,413);
            Type(modelArea,state.counts[id]>0?"Caught "+state.counts[id]+(state.counts[id]==1?" time":" times"):"Still to find",10,405,427,51,29,Teal);
            Type(modelArea,"Drag to rotate",15,452,417,41,21,Sub);
            Type(sheet,Catalog.Notes[id],524,132,465,157,30,Ink,Left);
            for(int i=0;i<3;i++){
                bool seen=(state.discoveries[id]&(1<<i))!=0;
                var tile=Tile(517,295+114*i,487,100,seen?(dye==i?"bfebd7":Light):"ede3c9");
                int swatch=i;
                if(seen)Tap(tile,()=>{dye=swatch;ToPanel(Panel.Inspect);});
                var dot=ShapeAt(tile,18,20,60,60,seen?(i==0?Mint:i==1?"ba80e3":"ffc434"):"c7bea2",30,2).rectTransform;
                if(seen)Icon(dot,Catalog.Portrait(id,i),-6,-6,72);else Type(dot,"?",0,0,60,60,31,Snow);
                Caption(tile,Catalog.ColorNames[i],seen?state.held[id*3+i]+" in bag":"Not found yet",99,11,216);
                Icon(tile,"coin",309,29,46);
                Type(tile,Money(Run.Value(id,i)),356,17,109,66,26,Ink);
            }
            Button(sheet,"Back to album",44,680,446,73,Jade,Back,28);
            bool here=Catalog.Zone(id)==state.room;
            bool ready=state.CanFit(id);
            string button=!ready?"Needs claw LV "+Run.Required(id):!here?"Visit cabinet":
                game.IsExposed(id)?"Aim at this toy":"Request next refill";
            Action act=ready?(Action)(()=>{if(!here)game.VisitRoom(Catalog.Zone(id));else game.Request(id);}):null;
            Button(sheet,button,518,680,486,73,ready?Coral:"a0ab91",act,28);
        }
        string ProgressGoal()
        {
            int zone=state.furthest;
            int remaining=Math.Max(0,Run.Milestone-state.RoomCount(zone));
            string star=Catalog.Names[Catalog.Star(zone)];
            if(!state.HasStar(zone))return remaining<=1?"Catch "+star+" to finish.":"Find "+remaining+" more, including "+star+".";
            return "Find "+remaining+(remaining==1?" more toy":" more toys")+" in "+Catalog.RoomsList[zone]+".";
        }
        void Map()
        {
            Heading("trophy","Cabinets",state.AlbumCount+" / "+Catalog.Count+" toys   •   Find 18 here, including the giant.");
            for(int i=0;i<6;i++){
                int zone=i;
                bool open=i<=state.furthest;
                bool next=state.NextReady&&i==state.furthest+1;
                string col=open||next?Cabinet.Themes[i][6]:"737f75";
                var tile=Tile(42+i%3*326,148+i/3*271,312,254,col);
                var boss=Icon(tile,Catalog.Star(i),87,8,135);
                if(!open&&!next)boss.color=Hex("dedbbc",.66f);
                Type(tile,Catalog.RoomsList[i],6,141,300,44,27,Milk);
                if(state.RoomCount(i)==Catalog.Slots)Icon(tile,"trophy",230,13,72);
                Type(tile,next?"Open now":!open?"Locked":state.RoomCount(i)+"/50  •  "+(i==state.room?"Playing":"Visit"),
                    6,188,300,44,24,open||next?Sunny:Snow);
                if(next)Tap(tile,()=>game.Upgrade(0));
                else if(open)Tap(tile,()=>game.VisitRoom(zone));
            }
            if(state.won)Button(sheet,"See your trophy",187,697,674,61,Terra,()=>ToPanel(Panel.Finale));
            else if(state.NextReady)Button(sheet,"Open "+Catalog.RoomsList[state.furthest+1],137,697,774,61,Coral,()=>game.Upgrade(0));
            else Type(sheet,ProgressGoal(),
                     40,695,968,57,24,Ink);
        }
        void Option(float y,string title,string note,bool enabled,Action change)
        {
            var tile=Tile(43,y,962,91);
            Caption(tile,title,note,24,8,642,26);
            Button(tile,enabled?"On":"Off",743,15,191,61,enabled?Jade:"88998d",
                ()=>{change();game.OptionsChanged();ToPanel(Panel.Settings);},27);
        }
        void Settings()
        {
            Heading("settings","Take a break","Claw & Effect   •   Nearby Coder   •   "+state.Duration+" played");
            Option(142,"Sound effects","Claw, coins and squeaky toys",!state.muted,()=>state.muted=!state.muted);
            Option(245,"Music","A different music box tune for each cabinet",!state.musicOff,()=>state.musicOff=!state.musicOff);
            Option(348,"Reduced motion","Hold the camera steady and limit bounce",state.steady,()=>state.steady=!state.steady);
            Option(451,"Grip assist","Longer timing window and automatic squeeze",state.assist,()=>state.assist=!state.assist);
            Button(sheet,"How to play",43,566,460,70,Jade,()=>ToPanel(Panel.Help),27);
            Button(sheet,"Start over",524,566,480,70,"b06049",()=>ToPanel(Panel.Confirm),27);
            Button(sheet,"Resume",43,659,961,87,Coral,Back,37,true);
            Type(sheet,"Progress saves automatically on this device.",55,748,938,29,19,Sub);
        }
        void Confirm()
        {
            Heading("book","Start a new collection?","You can keep playing after you finish the parade.");
            Model(sheet,Catalog.Star(0),0,355,134,339);
            Type(sheet,"This erases your coins, upgrades, and all "+state.AlbumCount+" stamps on this device.",
                120,478,808,108,30,Ink);
            Button(sheet,"Keep playing",44,638,461,89,Jade,()=>ToPanel(Panel.None),31);
            Button(sheet,"Erase and restart",526,638,478,89,Berry,game.NewGame,30);
        }
        void Help()
        {
            Heading("clasp","How to play","This order pays "+Money(state.OrderReward)+" coins and 2 tokens.");
            string[] icons={"duck","clasp","ticket","bag","book"};
            string[] titles={"Aim for the middle","Squeeze on gold","Each drop costs one token","Sell or trade your haul","Complete the parade"};
            string[] notes={
                "Tap a prize or use WASD. Press DROP or Space. NUDGE big toys for free.",
                "Tap again on gold for 45% extra. Three off-beat drops earn a free buddy magnet.",
                "Get a free token every 9 seconds. At zero, tap REFILL for 4 more. No waiting.",
                "Open the bag to upgrade or buy powers. Finish orders and enjoy a 3-grab rush every 18 drops.",
                "Catch 18 different toys per cabinet, including its giant. Request missing toys in the album."
            };
            for(int i=0;i<5;i++){
                var tile=Tile(43,134+108*i,962,98);
                Icon(tile,icons[i],12,10,80);
                Type(tile,titles[i],111,7,821,35,26,Ink,Left);
                Type(tile,notes[i],111,41,820,52,22,Sub,Left,false);
            }
            Type(sheet,"B  shop     Tab  album     M  map     C  view     Q / E  rotate     Esc  pause",46,673,952,38,21,Ink);
            Button(sheet,"Back to the claw",156,714,736,58,Jade,Back,26);
        }
        void Finale()
        {
            bool complete=state.FullAlbum;
            Heading("trophy",complete?"Golden claw unlocked!":"King of the claw!",complete?
                "You caught every toy in all six cabinets.":"You finished all six cabinets. The parade is yours!");
            var r=Tile(43,156,961,466,"ffdf9e");
            Model(r,Catalog.Star(Run.LastRoom),complete?2:0,0,4,454);
            Icon(r,"badge",49,71,76);
            Icon(r,"badge",346,266,62);
            Type(r,state.AlbumCount+" / "+Catalog.Count,454,31,471,88,67,Terra);
            Type(r,state.AlbumCount==Catalog.Count?"Plush collection complete":"Toys in your collection",430,119,516,51,27,Ink);
            string numbers=state.Duration+" played  •  "+state.drops+" drops\n"+
                state.perfects+(state.perfects==1?" perfect squeeze":" perfect squeezes")+"\nBest streak of "+state.bestChain+"\n"+state.Variants+" of "+(3*Catalog.Count)+" color stamps";
            Type(r,numbers,428,180,514,228,29,Ink,TextAnchor.MiddleCenter,false);
            Type(sheet,!complete?"Collect all 300 toys to turn your claw gold.":state.Variants==3*Catalog.Count?
                "Every toy. Every color. Even the tiny duck.":"Your claw shines in every cabinet. Try the rare colors!",44,633,960,48,24,Ink);
            Button(sheet,"Open album",44,693,455,65,Jade,()=>ToPanel(Panel.Album));
            Button(sheet,"Keep playing",518,693,486,65,Coral,()=>ToPanel(Panel.None));
        }
    }
}
