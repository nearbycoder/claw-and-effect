using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {

        void Settings()
        {
            Frame(Plum,"d7baff","faefff","d6bbee");
            Studio("Take a break","Claw & Effect     ·     "+state.Duration+" played","listener","5d3886","9568bd");
            // Pair two speaker grilles with the deck's time display.
            if(!tallMenu)for(int i=0;i<2;i++)
                for(int j=0;j<4;j++)
                    Trim(sheet,Finish.Inset,665+97*i,37+j*17,76,10,"8863b6","472969",6);
            Option(0,"Sound effects","Claws, coins and squeaks","ui_sound",!state.muted,()=>state.muted=!state.muted);
            Option(1,"Music","A tune for every cabinet","music",!state.musicOff,()=>state.musicOff=!state.musicOff);
            Option(2,"Reduced motion","Steady camera, less bounce","ui_motion",state.steady,()=>state.steady=!state.steady);
            Option(3,"Grip assist","Longer window, auto squeeze","cushion",state.assist,()=>state.assist=!state.assist);
            if(tallMenu){
                Keycap(sheet,"How to play",42,977,300,81,Sea,()=>ToPanel(Panel.Help),28,"coach");
                Keycap(sheet,"Start over",362,977,300,81,Oat,()=>ToPanel(Panel.Confirm),28,"book",false,Cocoa);
                Keycap(sheet,"Resume",42,1070,620,85,Cherry,Back,40,null,true);
                Type(sheet,"Progress saves on this device.",50,1157,604,40,23,Plum);
                return;
            }
            Keycap(sheet,"How to play",44,552,464,74,Sea,()=>ToPanel(Panel.Help),30,"coach");
            Keycap(sheet,"Start over",536,552,468,74,"eee0be",()=>ToPanel(Panel.Confirm),30,"book",false,Cocoa);
            Keycap(sheet,"Resume",44,642,960,91,Cherry,Back,40,null,true);
            Type(sheet,"Progress saves automatically on this device.",64,733,920,37,21,Plum);
        }
        void Option(int n,string title,string note,string icon,bool enabled,Action change)
        {
            var tile=Trim(sheet,Finish.Paper,tallMenu?42:42+n%2*492,tallMenu?199+n*193:158+n/2*192,tallMenu?620:471,173,"fffcfa","ebceee",24);
            Trim(tile,Finish.Rays,10,11,142,150,n%3==0?"ffc9bd":"cebbe2",Paper,19);
            Pin(tile,icon,7,11,148,true,4);
            Big(tile,title,155,10,tallMenu?450:305,45,tallMenu?35:31,"4a376f");
            Type(tile,note,153,55,tallMenu?450:308,34,tallMenu?24:21,Navy);
            var flip=Trim(tile,Finish.Inset,tallMenu?285:213,97,186,61,enabled?"2bb6a0":"92839c",enabled?Pine:"584769",31);
            Big(flip,enabled?"ON":"OFF",enabled?15:64,-1,106,60,28,Snow);
            Trim(flip,Finish.Plunger,enabled?117:5,4,64,54,Paper,"c7926a",28);
            Pin(flip,"badge",enabled?126:15,3,45,false);
            Tap(tile,()=>{change();game.OptionsChanged();ToPanel(Panel.Settings);});
        }
        void Confirm()
        {
            Frame("a63643","ffc2ae","fff3d9","ffc5a0");
            Studio("Start a new collection?","You can keep playing after you finish the parade.","book","a53333","cd4841");
            Trim(sheet,Finish.Awning,26,tallMenu?180:140,SheetWidth-52,62,"f77156","ffdd9b",13);
            var photo=Trim(sheet,Finish.Paper,tallMenu?174:64,tallMenu?273:238,357,360,"ffffff",Snow,10,1,4);
            Trim(photo,Finish.Rays,12,13,333,288,"ffae9a","fff2ce",6);
            Model(photo,Catalog.Star(0),0,20,-3,311);
            Trim(photo,Finish.Tape,105,-11,151,37,"ffb997","ff7163",3,.91f,-4);
            Big(photo,"Jumbo Bun",10,303,337,51,28,Cocoa);
            if(tallMenu){
                Big(sheet,"Erase your progress?",47,664,610,75,43,Merlot);
                Type(sheet,"This removes your coins, upgrades and your entire collection from this device.",
                    62,760,580,138,31,Cocoa);
                Big(sheet,"You can’t undo this.",55,910,594,57,31,Merlot);
                Keycap(sheet,"Keep playing",50,985,604,89,Sea,()=>ToPanel(Panel.None),33);
                Keycap(sheet,"Erase and restart",50,1091,604,84,Berry,game.NewGame,31);
                return;
            }
            Big(sheet,"Erase your progress?",459,237,542,78,42,Merlot,Left);
            Type(sheet,"This removes your coins, upgrades and your"+
                " entire collection from this device.",463,326,515,166,32,Cocoa,Left);
            Big(sheet,"You can’t undo this.",463,512,507,59,31,Merlot,Left);
            Keycap(sheet,"Keep playing",45,648,467,90,Sea,()=>ToPanel(Panel.None),33);
            Keycap(sheet,"Erase and restart",535,648,467,90,Berry,game.NewGame,31);
        }
        void Help()
        {
            Frame("16697d","8be1df","fff6de","f2d9a4");
            Studio("How to play","Your order pays "+Money(state.OrderReward)+" coins and 2 tokens.","coach","126870","309389");
            if(tallMenu)Binding(242,164,5);else Binding(189,109,5);
            string[] icons={"boop","ui_pad","ticket","keeper","parade"};
            string[] titles={"Aim for the middle","Squeeze on gold","One token per drop","Sell or trade your haul","Complete the parade"};
            string[] notes={
                "Tap a prize or use WASD. Press DROP or Space. NUDGE big toys for free.",
                "Tap again on gold for 45% extra. Three off-beat drops earn a magnet.",
                "Get one every 9 seconds. Out of tokens? Tap REFILL for 4 free plays.",
                "Sell for upgrades or trade for powers. Star rush starts every 18 drops.",
                "Catch 18 different toys, including the giant. Request toys in the album."
            };
            for(int i=0;i<5;i++){
                float y=tallMenu?190+164*i:144+105*i;
                var entry=Box(sheet,"Step",59,y,tallMenu?605:935,tallMenu?160:102);
                Trim(entry,Finish.Rays,13,3,112,92,Tide[i],Light,21,1,i%2==0?4:-3);
                Pin(entry,icons[i],17,-7,111,true,-4);
                CounterPatch(entry,0,0,37,37,(i+1).ToString(),Cover[i]);
                if(tallMenu){
                    Big(entry,titles[i],140,3,462,45,31,Inked[i],Left);
                    Type(entry,notes[i],141,48,455,106,25,Ink,TextAnchor.UpperLeft,false);
                    if(i<4)Trim(entry,Finish.Tape,132,155,460,4,"ebcb97","fff2d8",0);
                    continue;
                }
                Big(entry,titles[i],145,1,778,40,28,Inked[i],Left);
                Type(entry,notes[i],146,38,778,58,22,Ink,Left,false);
                if(i<4)Trim(entry,Finish.Tape,143,100,780,3,"ebcb97","fff2d8",0);
            }
            if(tallMenu){
                Type(sheet,"B   shop     Tab   album     M   map\nC   view     Q / E   rotate     Esc   pause",44,1007,616,80,23,Navy);
                Keycap(sheet,"Back to the claw",52,1106,600,80,Sea,Back,32);
                return;
            }
            Type(sheet,"B   shop      Tab   album      M   map      C   view      Q / E   rotate      Esc   pause",45,667,958,38,21,Navy);
            Keycap(sheet,"Back to the claw",183,704,682,60,Sea,Back,28);
        }
    }
}
