using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {

        void Map()
        {
            Frame("27788c","acf3e7","fff8dc","ffdba4");
            Studio("Cabinet tour",state.AlbumCount+" / "+Catalog.Count+" toys    ·    Catch 18 per stop, including the giant.",
                "pin","20647c","288da0");
            for(int i=0;i<Catalog.Rooms;i++)Destination(i);
            float buttonY=tallMenu?1060:687;
            if(state.won)Keycap(sheet,"See your trophy",tallMenu?42:202,buttonY,tallMenu?620:644,tallMenu?96:71,
                Cherry,()=>ToPanel(Panel.Finale),32,"trophy");
            else if(state.NextReady)Keycap(sheet,"Open "+Catalog.RoomsList[state.furthest+1],tallMenu?42:150,buttonY,tallMenu?620:748,tallMenu?96:71,Cherry,()=>game.Upgrade(0),32,"ui_map");
            else{
                var stub=Trim(sheet,Finish.Ticket,tallMenu?36:51,tallMenu?1047:685,tallMenu?632:946,tallMenu?125:74,"ffe7a0","eab574",17);
                int boss=Catalog.Star(state.furthest);
                Icon(stub,boss,29,tallMenu?4:-7,tallMenu?111:87);
                Big(stub,ProgressGoal(),tallMenu?158:127,4,tallMenu?434:775,tallMenu?112:63,tallMenu?31:27,Cocoa,Left);
            }
        }
        void Destination(int i)
        {
            bool open=i<=state.furthest,next=state.NextReady&&i==state.furthest+1;
            bool here=state.room==i;
            bool complete=state.RoomCount(i)==Catalog.Slots;
            var tile=Box(sheet,Catalog.RoomsList[i],tallMenu?32+i%2*328:40+i%3*328,
                tallMenu?210+i/2*274:154+i/3*264,312,242);
            if(here||next){
                Trim(tile,Finish.Cloth,-6,-6,324,255,"ffac32",Snow,31);
                ShapeAt(tile,1,1,310,240,Sunny,22);
            }else Trim(tile,Finish.Paper,0,0,312,242,Light,Tide[i],23);
            Trim(tile,Finish.Rays,6,6,300,181,Sky[i],Tide[i],18);
            Stars(tile,28,85,18);Shine(tile,261,76,23);
            Postcard(tile,i,6,11,300,179);
            Trim(tile,Finish.Ribbon,-5,148,322,50,Cover[i],Tide[i],0);
            Big(tile,Catalog.RoomsList[i],25,145,262,53,29,Snow,TextAnchor.MiddleCenter,Inked[i]);
            var number=ShapeAt(tile,12,12,49,47,Inked[i],24,4).rectTransform;
            Big(number,(i+1).ToString("00"),0,-1,49,48,22,Milk);
            if(!open&&!next)Pin(tile,"ui_lock",241,1,67,true,-8);
            else if(complete)Pin(tile,"trophy",232,-8,81,true,-9);
            string note=next?"Open now":!open?"Clear "+Catalog.RoomsList[i-1]+" first":
                state.RoomCount(i)+" / 50     ·     "+(here?"Playing":"Visit");
            Big(tile,note,9,198,294,38,23,here?Cocoa:Inked[i]);
            if(next)Tap(tile,()=>game.Upgrade(0));
            else if(open)Tap(tile,()=>game.VisitRoom(i));
        }
    }
}
