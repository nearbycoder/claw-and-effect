using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {

        // Light bulbs, a burst of stage light and stitched trim on the two prize stages.
        RectTransform bellCharm;
        float stageTime;
        void Stage(string baseColor,string stitch,string rays)
        {
            ShapeAt(sheet,-4,0,SheetWidth+8,SheetHeight+7,"61314b",52,2);
            Trim(sheet,Finish.Cloth,0,0,SheetWidth,SheetHeight,baseColor,stitch,52);
            Trim(sheet,Finish.Rays,18,18,SheetWidth-36,SheetHeight-37,baseColor,rays,37);
            int bulbs=tallMenu?11:17;
            for(int i=0;i<bulbs;i++){
                float x=62+i*57.6f;
                for(int j=0;j<2;j++){
                    if(j==0&&i>bulbs-3)continue;
                    float y=j==0?32:SheetHeight-59;
                    ShapeAt(sheet,x-6,y-6,40,40,Sunny,20,0,.18f);
                    ShapeAt(sheet,x,y,28,28,"db792f",14,2);
                    ShapeAt(sheet,x+2,y+1,24,24,i%2==0?"ffdb56":"fffba0",15,2);
                    ShapeAt(sheet,x+8,y+4,10,9,"fffeed",7);
                }
            }
            CloseKey();
        }
        void TokenTray()
        {
            Stage("63356f","eb9acc","eb7696");
            if(tallMenu){TallBell();return;}
            Stars(sheet,64,171,40);Stars(sheet,921,244,33);
            Big(sheet,"Lucky bell",164,69,720,82,68,"fff0ac",TextAnchor.MiddleCenter,"742452");
            var tickets=Trim(sheet,Finish.Ticket,51,76,234,73,"ffebae",Mango,18,1,4);
            Pin(tickets,"ticket",5,-3,78,false);
            Big(tickets,state.tickets+" / "+Run.TicketsMax,82,0,135,68,30,Cocoa);
            Trim(sheet,Finish.Seal,373,144,302,302,Mango,"ffed7f",151);
            ShapeAt(sheet,394,165,260,260,"b44763",130,2);
            bellCharm=Pin(sheet,"lucky",365,130,317,true,-4).rectTransform;
            stageTime=0;
            BellSample(93,0,2,"Gilded   ×4",3);
            BellSample(700,3,1,"Sorbet   ×2",-3);
            Stars(sheet,360,167,30);Stars(sheet,651,349,39);
            var note=Trim(sheet,Finish.Ticket,66,453,916,119,"fff4cc","ffba68",21);
            Big(note,"Give up to three toys a rare color",15,5,886,61,38,"702a4c");
            Type(note,"One turns gold for 4× value. The rest turn sorbet for 2×.",26,61,864,46,25,Cocoa);
            bool ready=game.BellReady;
            Keycap(sheet,ready?"Ring for "+Run.BellCost+" tokens":state.tickets<=Run.BellCost?
                "Save "+(Run.BellCost+1)+" tokens to ring":"No plain prizes in reach",206,585,636,85,
                ready?Cherry:Oat,ready?(Action)game.RingBell:null,34,"ticket",true,ready?Snow:Cocoa);
            Type(sheet,"Keep 1 token to play. Earn 1 every 9 seconds or refill for free at zero.",46,672,956,47,23,Milk);
        }
        void TallBell()
        {
            Big(sheet,"Lucky bell",73,72,558,89,68,"fff0ac",TextAnchor.MiddleCenter,"742452");
            var coupon=Trim(sheet,Finish.Ticket,196,174,312,79,"ffebae",Mango,18,1,2);
            Pin(coupon,"ticket",16,-4,87,false);
            Big(coupon,state.tickets+" / "+Run.TicketsMax,99,0,181,76,34,Cocoa);
            Stars(sheet,114,252,40);Stars(sheet,516,296,39);
            Trim(sheet,Finish.Seal,214,274,276,276,Mango,"ffed7f",138);
            ShapeAt(sheet,235,295,234,234,"b44763",117,2);
            bellCharm=Pin(sheet,"lucky",204,261,296,true,-4).rectTransform;
            stageTime=0;
            BellSample(62,0,2,"Gilded   ×4",3);
            BellSample(388,3,1,"Sorbet   ×2",-3);
            var note=Trim(sheet,Finish.Ticket,40,756,624,170,"fff4cc","ffba68",21);
            Big(note,"Give up to three toys a rare color",25,13,574,60,34,"702a4c");
            Type(note,"One turns gold for 4× value. The rest turn sorbet for 2×.",40,76,544,77,25,Cocoa);
            bool ready=game.BellReady;
            Keycap(sheet,ready?"Ring for "+Run.BellCost+" tokens":state.tickets<=Run.BellCost?
                "Save "+(Run.BellCost+1)+" tokens to ring":"No plain prizes in reach",64,954,576,91,
                ready?Cherry:Oat,ready?(Action)game.RingBell:null,32,"ticket",true,ready?Snow:Cocoa);
            Type(sheet,"Keep 1 token to play. Earn 1 every 9 seconds or refill for free at zero.",53,1052,598,90,25,Milk);
        }
        void BellSample(float x,int id,int variant,string label,float turn)
        {
            var tag=Tilt(Box(sheet,"Prize",x,tallMenu?450:160,254,269),turn);
            Icon(tag,Catalog.Portrait(id,variant),18,0,218);
            Trim(tag,Finish.Ribbon,-15,202,284,57,variant==1?"a454ab":"c96e33",Milk,1);
            Big(tag,label,10,201,234,54,29,Snow,TextAnchor.MiddleCenter,"793755");
        }
        void Finale()
        {
            bool complete=state.FullAlbum;
            Stage("154d77","9ee8e6","34ae9e");
            if(tallMenu){TallFinale(complete);return;}
            Stars(sheet,79,91,33);Stars(sheet,861,86,31);
            Big(sheet,complete?"Golden claw unlocked!":"King of the claw!",87,69,855,81,64,"ffed89",TextAnchor.MiddleCenter,Navy);
            Type(sheet,complete?"You caught every toy in all six cabinets.":"You finished all six cabinets. The parade is yours!",70,148,908,45,27,Snow);
            Trim(sheet,Finish.Seal,90,226,351,351,"ffb934","fff188",179);
            ShapeAt(sheet,109,245,313,313,"fee8a1",158,2);
            Model(sheet,Catalog.Star(Run.LastRoom),complete?2:0,61,187,408);
            Pin(sheet,"badge",68,227,75,true,11);Pin(sheet,"badge",372,427,71,true,-9);
            Trim(sheet,Finish.Ribbon,63,510,406,66,Cherry,Mango,1,1,3);
            Tilt(Big(sheet,"King Capy",78,507,377,66,38,Snow,TextAnchor.MiddleCenter,Merlot).rectTransform,3);
            Receipt(485,211,complete);
            Type(sheet,!complete?"Collect all 300 toys to turn your claw gold.":state.Variants==3*Catalog.Count?
                "Every toy. Every color. Even the tiny duck.":"Your claw shines in every cabinet. Try the rare colors!",44,586,960,51,26,Milk);
            Keycap(sheet,"Open album",64,646,448,72,Sea,()=>ToPanel(Panel.Album),29,"book",true);
            Keycap(sheet,"Keep playing",536,646,448,72,Cherry,()=>ToPanel(Panel.None),29,null,true);
        }
        void Receipt(float x,float y,bool complete)
        {
            var stats=Trim(sheet,Finish.Paper,x,y,481,367,"fff4dc","ffdb8f",18,1,-2);
            Trim(stats,Finish.Tape,175,-11,139,34,Ice,Pool,3,.83f,-2);
            Pin(stats,"trophy",12,16,107,true,6);
            Big(stats,state.AlbumCount+" / "+Catalog.Count,105,18,340,73,59,TerraInk);
            Big(stats,complete?"Plush collection complete":"Toys collected",106,84,339,39,25,Ink);
            Trim(stats,Finish.Tape,29,134,420,5,"f1ba79",Light,1);
            string[] tags={"Play time","Drops","Perfect squeezes","Best streak","Color stamps"};
            string[] totals={state.Duration,Money(state.drops),Money(state.perfects),Money(state.bestChain),state.Variants+" / "+(3*Catalog.Count)};
            for(int i=0;i<tags.Length;i++){
                Type(stats,tags[i],29,148+i*40,244,39,24,Ink,Left);
                Big(stats,totals[i],273,148+i*40,176,39,27,TerraInk,Right);
            }
        }
        void TallFinale(bool complete)
        {
            Big(sheet,complete?"Golden claw unlocked!":"King of the claw!",57,79,590,74,51,"ffed89",TextAnchor.MiddleCenter,Navy);
            Type(sheet,complete?"Every plush is yours!":"You finished all six cabinets!",44,154,616,47,26,Snow);
            Trim(sheet,Finish.Seal,205,213,294,294,"ffb934","fff188",147);
            ShapeAt(sheet,220,228,264,264,"fee8a1",132,2);
            Model(sheet,Catalog.Star(Run.LastRoom),complete?2:0,172,176,360);
            Pin(sheet,"badge",133,236,79,true,11);Pin(sheet,"badge",505,381,73,true,-9);
            Trim(sheet,Finish.Ribbon,151,455,402,64,Cherry,Mango,1,1,3);
            Tilt(Big(sheet,"King Capy",168,453,368,62,38,Snow,TextAnchor.MiddleCenter,Merlot).rectTransform,3);
            Receipt(112,549,complete);
            Type(sheet,!complete?"Collect all 300 toys to turn your claw gold.":state.Variants==3*Catalog.Count?
                "Every toy. Every color. Even the tiny duck.":"Your claw shines in every cabinet. Try the rare colors!",43,945,618,91,26,Milk);
            Keycap(sheet,"Open album",39,1058,298,86,Sea,()=>ToPanel(Panel.Album),29,"book",true);
            Keycap(sheet,"Keep playing",361,1058,304,86,Cherry,()=>ToPanel(Panel.None),29,null,true);
        }
        const string TerraInk="ae522e";
    }
}
