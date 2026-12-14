using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {

        static readonly string[] ModCharms={"ui_pad","ui_reel","ui_thread"};
        static readonly string[] ModTips={"Hold off-center grabs","Lift and rewind faster","Find more rare colors"};
        static readonly string[] PowerIcons={"double","cushion","shower"};
        static readonly string[] PowerNames={"Buddy magnet","Sticky pads","Prize shower"};
        static readonly string[] PowerText={"Lift two toys at once on your next 4 grabs.","Keep even wobbly toys safe for 6 grabs.","Send a fresh batch of toys tumbling in."};
        static readonly string[] CandyTint={"ffd6c7","bdeae7","e8d3f4"};
        static readonly string[] CardInk={"a43b47","15685f","674389"};
        static readonly string[] CardFace={"ec6a67","1d998c","9063ac"};

        void Shop(bool powers)
        {
            Frame("c44a3d","ffb299","fff1d5","f6c17f");
            if(tallMenu){TallShop(powers);return;}
            Trim(sheet,Finish.Dots,16,15,1016,167,"a8303d","e75e47",32);
            Trim(sheet,Finish.Awning,-5,-9,1058,61,"f9624c","fff2c0",32);
            ShapeAt(sheet,16,137,1016,48,"fff0d0",0);
            Pin(sheet,"keeper",10,-15,177,true,6);
            Big(sheet,"Prize shop",194,50,460,56,51,Snow,Left,"852133");
            Type(sheet,"Trades never remove album stamps.",196,99,470,32,22,Paper,Left);
            Till(673,51);CloseKey();
            var choice=Trim(sheet,Finish.Inset,32,149,984,75,"e5bc8e","c69861",38);
            ShopTab(choice,0,!powers,"Claw upgrades","grow",Panel.Counter);
            ShopTab(choice,1,powers,"Trade for powers","double",Panel.Powers);

            int bag=state.BagCount,worth=state.BagPrice;
            var tote=Trim(sheet,Finish.Ticket,34,238,powers?980:384,179,"ffeb91","f7b246",24);
            Pin(tote,"snackbag",9,9,105,true,5);
            Big(tote,bag==1?"1 prize":bag+" prizes",117,17,246,50,36,Cocoa,Left);
            Type(tote,"in your bag",119,61,221,33,24,Ochre,Left);
            if(powers){
                int draw=0;
                for(int i=0;i<state.held.Length&&draw<4;i++){
                    if(state.held[i]<1)continue;
                    Tilt(Icon(tote,Catalog.Portrait(i/3,i%3),272+draw*76,6,93).rectTransform,draw%2==0?7:-7);
                    draw++;
                }
                if(draw==0)Big(tote,"Catch a toy to trade",271,15,340,72,25,Ochre);
                Rule(tote,38,107,904,"cf8b46");
                Type(tote,"Power trades use your least valuable prizes first.",28,116,924,47,25,Cocoa);
            }
            Keycap(tote,bag>0?"Sell all   +"+Money(worth):"Bag empty",powers?631:24,powers?22:101,
                powers?322:336,powers?70:62,bag>0?Sea:"eed6ac",bag>0?(Action)game.Sell:null,27,bag>0?"coin":null,false,bag>0?Snow:Cocoa);
            if(!powers)ClawUpgrade(worth);
            for(int i=0;i<3;i++)StockCard(i,powers,bag);
        }
        void TallShop(bool powers)
        {
            Trim(sheet,Finish.Dots,16,15,672,202,"a8303d","e75e47",30);
            Trim(sheet,Finish.Awning,-5,-9,714,61,"f9624c","fff2c0",28);
            Pin(sheet,"keeper",0,-5,157,true,4);
            Big(sheet,"Prize shop",153,50,235,64,44,Snow,Left,"852133");
            var wallet=ShapeAt(sheet,393,54,195,66,Pine,34,4).rectTransform;
            Pin(wallet,"coin",-7,-4,74);
            Big(wallet,Money(state.coins),58,-1,120,66,34,Snow);
            Type(sheet,"Trades never remove album stamps.",96,116,543,49,24,Paper);
            CloseKey();
            var choice=Trim(sheet,Finish.Inset,33,178,638,85,"e5bc8e","c69861",38);
            for(int i=0;i<2;i++){
                Panel target=i==1?Panel.Powers:Panel.Counter;
                bool chosen=(i==1)==powers;
                var tab=Box(choice,"Shop tab",6+i*315,5,312,76);
                if(chosen)Trim(tab,Finish.Plunger,0,0,312,76,Sea,Pine,34);
                Pin(tab,i==0?"grow":"double",9,1,69,true,-4);
                Big(tab,i==0?"Claw upgrades":"Trade for powers",72,0,227,66,28,chosen?Snow:Cocoa);
                Tap(tab,()=>ToPanel(target));
            }
            int bag=state.BagCount,worth=state.BagPrice;
            var tote=Trim(sheet,Finish.Ticket,35,283,634,powers?186:144,"ffeb91","f7b246",24);
            Pin(tote,"snackbag",16,powers?5:12,117,true,5);
            Big(tote,bag==1?"1 prize":bag+" prizes",135,powers?16:25,207,50,37,Cocoa,Left);
            Type(tote,"in your bag",137,powers?66:75,192,32,25,Ochre,Left);
            Keycap(tote,bag>0?"Sell all   +"+Money(worth):"Bag empty",327,powers?27:36,
                282,74,bag>0?Sea:"eed6ac",bag>0?(Action)game.Sell:null,29,bag>0?"coin":null,false,bag>0?Snow:Cocoa);
            if(powers){
                Rule(tote,38,118,567,"cf8b46");
                Type(tote,"Trades use the cheapest prizes first.",22,125,590,49,25,Cocoa);
            }else ClawUpgrade(worth);
            for(int i=0;i<3;i++)TallStock(i,powers,bag);
        }
        void ShopTab(RectTransform p,int i,bool current,string text,string pin,Panel target)
        {
            var tab=Box(p,text,5+i*488,4,486,67);
            if(current)Trim(tab,Finish.Plunger,0,0,486,67,Sea,Pine,34);
            Pin(tab,pin,53,-7,74,true,-4);
            Big(tab,text,127,-2,321,64,32,current?Snow:Cocoa,Left,current?Pine:null);
            Tap(tab,()=>ToPanel(target));
        }
        void ClawUpgrade(int worth)
        {
            var card=Trim(sheet,Finish.Cloth,tallMenu?62:434,tallMenu?457:238,580,179,"95deca",Snow,27);
            if(tallMenu)card.localScale=Vector3.one*1.075f;
            Pin(card,state.grade==Run.Grades-1?"trophy":"grow",13,3,110,true,-3);
            int g=state.grade,price=state.UpgradeCost;
            bool full=g==Run.Grades-1;
            string title,tooltip,action,foot;
            Action trigger=null;
            if(full){
                title=state.won?"Champion claw":state.NextReady?"Cabinet cleared!":"Max size!";
                tooltip=state.won?"Keep filling your album.":state.NextReady?
                    "Next up · "+Catalog.RoomsList[state.furthest+1]:ProgressGoal();
                action=state.won?"Trophy":state.NextReady?"Move on":"View album";
                foot=state.NextReady?"+8 tokens":"LV "+state.Level;
                trigger=()=>{if(state.won)ToPanel(Panel.Finale);else if(state.NextReady)game.Upgrade(0);else ToPanel(Panel.Album);};
            }else{
                int next=Run.HighestFor(g+1);
                title="Wider claw   ·   LV "+state.Level;
                tooltip=Run.Reach(state.furthest,g)+" to "+Run.Reach(state.furthest,g+1);
                foot=next!=Run.HighestFor(g)?"Unlock "+Catalog.Names[state.furthest*Catalog.Slots+next]:"Extra reach";
                action="Grow   "+Money(price);
                if(state.coins>=price)trigger=()=>game.Upgrade(0);
                else if(state.CanGrow){
                    action="Sell & grow   "+Money(price);
                    trigger=()=>{state.SellBag();game.Upgrade(0);};
                }else{
                    tooltip+="    ·    Need "+Money(price-state.coins-worth)+" more";
                }
            }
            Big(card,title,126,14,425,46,34,Pine,Left);
            Type(card,tooltip,127,58,425,39,23,Ink,Left);
            Big(card,foot,24,98,224,62,24,Pine);
            Keycap(card,action,253,98,306,64,trigger!=null?Cherry:"c3d7cc",trigger,27,
                full?null:"coin",false,trigger!=null?Snow:Ink);
        }
        void StockCard(int i,bool powers,int bag)
        {
            var r=Trim(sheet,Finish.Paper,35+i*332,435,314,321,"fffdfa",CandyTint[i],27);
            Trim(r,Finish.Rays,6,6,302,131,CandyTint[i],"ffffff",22);
            Stars(r,41,59,20);Shine(r,245,82,25,Snow,8);
            Pin(r,powers?PowerIcons[i]:ModCharms[i],80,-12,154,true,i==1?-4:5);
            Big(r,powers?PowerNames[i]:Run.ModNames[i],9,132,296,45,33,CardInk[i]);
            if(powers){
                int cost=state.PowerCost(i),remain=i==0?state.magnet:i==1?state.sticky:0;
                bool ok=bag>=cost;
                if(remain>0)CounterPatch(r,219,12,84,39,remain+" left",CardFace[i]);
                Type(r,PowerText[i],12,176,290,57,23,Ink);
                Type(r,ok?"Worth "+Money(state.CostOf(cost))+" coins":"Catch "+(cost-bag)+" more",10,230,294,28,19,Sub);
                Keycap(r,"Trade "+cost+(cost==1?" prize":" prizes"),16,261,282,52,ok?Sea:Oat,ok?()=>game.Exchange(i):(Action)null,24,null,false,ok?Snow:Cocoa);
            }else{
                int rank=state.mods[i],cost=state.ModPrice(i);
                CounterPatch(r,236,12,65,39,rank+"/6",CardFace[i]);
                if(state.ModAccess(i)&&state.coins<cost){
                    var tag=ShapeAt(r,10,12,85,38,Light,19,2).rectTransform;
                    Pin(tag,"coin",-5,-2,43,false);
                    Big(tag,Money(cost),34,0,46,37,21,Cocoa);
                }
                Type(r,ModTips[i],10,175,294,36,22,Ink);
                for(int n=0;n<6;n++)
                    Trim(r,n<rank?Finish.Plunger:Finish.Inset,49+n*37,216,32,17,
                        n<rank?CardFace[i]:"efddbe",n<rank?CardInk[i]:"dab68b",8);
                bool canBuy=state.ModAccess(i),ok=canBuy&&state.coins>=cost;
                string label=rank==6?"Maxed":!canBuy?"Cabinet "+(rank+1):ok?"Upgrade   "+Money(cost):"Need "+Money(cost-state.coins)+" more";
                Keycap(r,label,16,246,282,61,ok?Sea:Oat,ok?()=>game.Upgrade(i+1):(Action)null,25,
                    ok?"coin":rank==6?"badge":!canBuy?"ui_lock":null,false,ok?Snow:Cocoa);
            }
        }
        void TallStock(int i,bool powers,int bag)
        {
            var r=Trim(sheet,Finish.Paper,35,(powers?490:665)+i*(powers?235:180),634,powers?220:165,
                "fffdfa",CandyTint[i],26);
            Trim(r,Finish.Rays,9,9,143,powers?202:147,CandyTint[i],"ffffff",19);
            Pin(r,powers?PowerIcons[i]:ModCharms[i],2,powers?32:7,155,true,i==1?-4:5);
            Big(r,powers?PowerNames[i]:Run.ModNames[i],166,11,powers?347:197,47,powers?35:31,CardInk[i],Left);
            if(powers){
                int cost=state.PowerCost(i),remain=i==0?state.magnet:i==1?state.sticky:0;
                bool ok=bag>=cost;
                if(remain>0)CounterPatch(r,510,12,106,44,remain+" left",CardFace[i]);
                Type(r,PowerText[i],166,61,436,65,25,Ink,Left);
                Type(r,ok?"Worth "+Money(state.CostOf(cost))+" coins":"Catch "+(cost-bag)+" more",
                    163,132,171,72,23,Ink);
                Keycap(r,"Trade "+cost+(cost==1?" prize":" prizes"),350,134,267,71,ok?Sea:Oat,
                    ok?()=>game.Exchange(i):(Action)null,28,null,false,ok?Snow:Cocoa);
            }else{
                int rank=state.mods[i],cost=state.ModPrice(i);
                bool unlocked=state.ModAccess(i),ok=unlocked&&state.coins>=cost;
                Type(r,ModTips[i],166,54,216,77,24,Ink,Left);
                CounterPatch(r,373,13,69,40,rank+"/6",CardFace[i]);
                for(int n=0;n<6;n++)
                    Trim(r,n<rank?Finish.Plunger:Finish.Inset,165+n*34,138,28,14,n<rank?CardFace[i]:"efddbe",n<rank?CardInk[i]:"dab68b",7);
                string label=rank==6?"Maxed":!unlocked?"Cabinet "+(rank+1):ok?"Upgrade":"+"+Money(cost-state.coins)+" needed";
                if(unlocked){
                    Pin(r,"coin",455,16,54,false);
                    Big(r,Money(cost),511,15,99,52,27,Cocoa);
                }
                Keycap(r,label,402,77,214,72,ok?Sea:Oat,ok?()=>game.Upgrade(i+1):(Action)null,
                    26,unlocked?null:rank==6?"badge":"ui_lock",false,ok?Snow:Cocoa);
            }
        }
        void CounterPatch(RectTransform p,float x,float y,float w,float h,string label,string face)
        {
            var patch=ShapeAt(p,x,y,w,h,face,h*.5f,2).rectTransform;
            Big(patch,label,2,-1,w-4,h,22,Snow);
        }
    }
}
