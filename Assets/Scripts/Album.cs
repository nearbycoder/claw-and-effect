using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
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

        void Binding(float from,float stride,int count)
        {
            for(int i=0;i<count;i++){
                float y=from+stride*i;
                ShapeAt(sheet,17,y-5,29,29,Cocoa,16,2);
                ShapeAt(sheet,20,y-2,23,23,"613f3d",12);
                Trim(sheet,Finish.Plunger,-11,y,50,18,"ffd67d","a75c2c",9);
                ShapeAt(sheet,-1,y+3,33,4,Snow,3);
            }
        }
        void Album()
        {
            int z=albumRoom;
            Frame(Cover[z],Tide[z],"fff8dd","ffdfab");
            string toys=state.AlbumCount+" / "+Catalog.Count+" toys";
            string colors=state.Variants+" / "+(Catalog.Count*3)+" colors";
            if(tallMenu){
                Trim(sheet,Finish.Cloth,15,13,674,287,Inked[z],Tide[z],38);
                Pin(sheet,"bookworm",7,-25,159,true,4);
                Big(sheet,"Plush album",163,16,400,70,51,Paper,Left,Navy);
                Type(sheet,toys+"    ·    "+colors,166,80,426,41,24,Light,Left);
            }else{
                Trim(sheet,Finish.Cloth,15,13,1018,183,Inked[z],Tide[z],38);
                Pin(sheet,"bookworm",15,-31,173,true,4);
                Big(sheet,"Plush album",188,24,404,76,54,Paper,Left,Navy);
                Stars(sheet,565,38,28);
                var total=Trim(sheet,Finish.Ticket,644,25,276,85,Sunny,Mango,16,1,-2);
                Big(total,toys,8,5,260,40,30,Cocoa);
                Type(total,colors,8,43,260,35,21,Cocoa);
            }
            CloseKey();
            for(int i=0;i<Catalog.Rooms;i++){
                int zone=i;
                bool current=albumRoom==zone;
                var tab=Trim(sheet,Finish.Plunger,tallMenu?40+i%3*211:45+i*162,
                    tallMenu?135+i/3*79:current?117:128,tallMenu?201:155,tallMenu?76:current?84:73,
                    current?Paper:Tide[i],Cover[i],22);
                Icon(tab,Catalog.Star(zone),2,current?6:3,64);
                Big(tab,ShortRoom[i],61,current?9:3,tallMenu?131:89,56,tallMenu?29:25,Inked[i]);
                if(current)Trim(tab,Finish.Tape,23,62,tallMenu?153:104,9,Sky[i],Tide[i],1);
                Tap(tab,()=>{albumRoom=zone;page=0;ToPanel(Panel.Album);});
            }
            if(tallMenu){
                Trim(sheet,Finish.Paper,23,296,658,793,Paper,"f7d6a2",19);
                Binding(316,121,7);
            }else{
                Trim(sheet,Finish.Paper,24,188,999,488,Paper,"f7d6a2",19);
                Binding(208,83,6);
            }
            var ids=new System.Collections.Generic.List<int>();
            for(int j=0;j<Catalog.Slots;j++){
                int id=albumRoom*Catalog.Slots+j;
                if(!gaps||state.counts[id]==0)ids.Add(id);
            }
            int pages=Math.Max(1,(ids.Count+9)/10);
            page=Mathf.Clamp(page,0,pages-1);
            if(tallMenu){
                Big(sheet,Catalog.RoomsList[z],55,307,239,59,29,Inked[z],Left);
                CounterPatch(sheet,293,317,109,41,state.RoomCount(z)+" / "+Catalog.Slots,Cover[z]);
            }else{
                Big(sheet,Catalog.RoomsList[z],60,194,264,46,30,Inked[z],Left);
                CounterPatch(sheet,329,198,119,38,state.RoomCount(z)+" / "+Catalog.Slots,Cover[z]);
                Type(sheet,z>state.furthest?"Unlock this cabinet to play":"Tap a toy to turn it around",539,193,455,46,23,Ink,Right);
            }
            for(int j=0;j<10&&page*10+j<ids.Count;j++)Sticker(j,ids[page*10+j]);
            if(ids.Count==0){
                var empty=Box(sheet,"All found",0,tallMenu?494:264,SheetWidth,340);
                Pin(empty,"parade",SheetWidth*.5f-121,0,242,true,-4);
                Big(empty,"All 50 found!",0,244,SheetWidth,68,49,Inked[z]);
                Type(empty,"Show all to browse your collection.",0,310,SheetWidth,41,24,Ink);
            }
            Keycap(sheet,gaps?"Show all":"Missing only",tallMenu?421:44,tallMenu?304:688,tallMenu?234:250,70,gaps?Cherry:Sea,()=>{gaps=!gaps;page=0;ToPanel(Panel.Album);},27);
            PageArrow(tallMenu?38:326,false,pages);
            for(int n=0;n<pages;n++){
                int index=n;
                Keycap(sheet,(n+1).ToString(),tallMenu?129+91*n:427+99*n,tallMenu?1106:688,81,tallMenu?79:70,page==n?Cherry:Oat,
                    ()=>{page=index;ToPanel(Panel.Album);},31,null,false,page==n?Snow:Ink);
            }
            PageArrow(tallMenu?585:923,true,pages);
        }
        void PageArrow(float x,bool right,int pages)
        {
            var b=Keycap(sheet,null,x,tallMenu?1106:688,81,tallMenu?79:70,Sea,()=>{page=(page+(right?1:pages-1))%pages;ToPanel(Panel.Album);});
            Trim(b,Finish.Chevron,25,21,31,19,Snow,Snow,1,1,right?90:-90);
        }
        static readonly string[] StampInk={"28b29b","b36bc7","febb32"};
        void Sticker(int j,int id)
        {
            int z=albumRoom;
            bool found=state.counts[id]>0;
            bool star=Catalog.Star(z)==id;
            var row=Trim(sheet,Finish.Paper,tallMenu?53+(j%2)*306:56+(j%5)*191,
                tallMenu?381+(j/2)*140:247+(j/5)*211,tallMenu?296:181,tallMenu?130:198,
                found?Light:star?"ffedb9":"fff6da",found?Tide[z]:star?"ffc247":"e7cea6",19);
            Trim(row,found?Finish.Rays:Finish.Inset,6,6,tallMenu?114:169,115,
                found?Tide[z]:star?"fbd674":"efe5c7",found?Light:star?"e5a44c":"dac59b",15);
            int edition=(state.discoveries[id]&1)!=0?0:(state.discoveries[id]&2)!=0?1:found?2:0;
            var image=Icon(row,Catalog.Portrait(id,edition),tallMenu?4:32,3,118);
            if(!found)image.color=Hex("a6aaa4",.83f);
            if(star)Pin(row,"badge",tallMenu?247:129,-6,tallMenu?46:55);
            else if(found)Shine(row,tallMenu?253:138,19,22);
            Big(row,(id+1).ToString("000"),tallMenu?132:9,7,46,27,tallMenu?21:17,found?Inked[z]:Cocoa,Left);
            var info=Box(row,"Sticker caption",tallMenu?120:0,tallMenu?40:122,181,75);
            Big(info,Catalog.Names[id],5,0,171,36,tallMenu?26:24,found?Inked[z]:Ink);
            if(found){
                Big(info,"×"+state.counts[id],16,33,56,33,22,Inked[z],Left);
                for(int n=0;n<3;n++){
                    int mask=state.discoveries[id]&(1<<n);
                    var stamp=Trim(info,mask==0?Finish.Inset:Finish.Seal,70+n*31,35,27,27,
                        mask==0?"fff5d4":StampInk[n],mask==0?"cbb993":"ffda8d",14);
                    if(mask!=0)Shine(stamp,6,5,14,Snow);
                }
            }else if(state.CanFit(id)){
                Big(info,"Ready to catch",5,32,171,35,tallMenu?23:20,Sea);
            }else{
                Pin(info,"ui_lock",18,32,33,false);
                Type(info,"Claw LV "+Run.Required(id),51,33,123,33,tallMenu?22:19,Cocoa,Left);
            }
            Tap(row,()=>{inspected=id;dye=edition;ToPanel(Panel.Inspect);});
        }
        void Inspect()
        {
            int id=inspected,z=Catalog.Zone(id);
            Frame(Cover[z],Tide[z]);
            Studio(Catalog.Names[id],Catalog.RoomsList[z]+"    ·    Claw level "+Run.Required(id),
                "bookworm",Inked[z],Cover[z]);
            if(tallMenu){
                Trim(sheet,Finish.Tape,492,263,170,41,Tide[z],Cover[z],2,.86f,-18);
                Stars(sheet,55,492,39);Stars(sheet,575,387,44);
            }else CounterPatch(sheet,715,45,130,50,"No. "+(id+1).ToString("000"),Inked[z]);
            modelArea=Trim(sheet,Finish.Paper,tallMenu?134:49,tallMenu?191:157,437,493,"fffef4",Paper,9,1,2);
            Trim(modelArea,Finish.Rays,13,13,411,383,Sky[z],Snow,5);
            Stars(modelArea,50,76,29);Stars(modelArea,338,271,31);
            Model(modelArea,id,dye,13,0,411);
            Trim(modelArea,Finish.Tape,132,-9,166,40,Tide[z],Cover[z],1,.9f,-5);
            Big(modelArea,state.counts[id]>0?"Caught "+state.counts[id]+(state.counts[id]==1?" time":" times"):"Still to find",10,403,417,45,32,Inked[z]);
            if(tallMenu)CounterPatch(sheet,40,214,139,55,"No. "+(id+1).ToString("000"),Inked[z]);
            Type(modelArea,"Drag to rotate",15,445,407,38,23,Sub);
            if(tallMenu){
                Trim(sheet,Finish.Ticket,34,700,636,94,"ffe49d","f2b560",19);
                Type(sheet,Catalog.Notes[id],62,703,580,88,26,Cocoa);
            }else{
                Trim(sheet,Finish.Ticket,513,155,491,134,"ffe49d","f2b560",19,1,-1);
                Type(sheet,Catalog.Notes[id],550,168,423,104,26,Cocoa,Left);
            }
            for(int i=0;i<3;i++)Swatch(id,i);
            if(tallMenu)Keycap(sheet,"Album",34,1117,220,76,Sea,Back,30,"book");
            else Keycap(sheet,"Back to album",44,680,446,74,Sea,Back,29,"book");
            bool here=z==state.room;
            bool ready=state.CanFit(id);
            string button=!ready?"Needs claw LV "+Run.Required(id):!here?"Visit cabinet":
                game.IsExposed(id)?"Aim at this toy":"Request next refill";
            Action act=ready?(Action)(()=>{if(!here)game.VisitRoom(z);else game.Request(id);}):null;
            Keycap(sheet,button,tallMenu?274:518,tallMenu?1117:680,tallMenu?396:486,74,ready?Cherry:Oat,act,29,
                ready?(here?"clasp":"ui_map"):"ui_lock",false,ready?Snow:Cocoa);
        }
        void Swatch(int id,int i)
        {
            bool seen=(state.discoveries[id]&(1<<i))!=0,picked=seen&&dye==i;
            var tile=Trim(sheet,picked?Finish.Cloth:Finish.Paper,tallMenu?35:513,tallMenu?804+102*i:313+117*i,tallMenu?634:491,tallMenu?94:102,
                picked?"98e4cd":seen?"fffdf1":"ecdfc8",picked?Snow:"dfc3a5",22);
            if(seen)Tap(tile,()=>{dye=i;ToPanel(Panel.Inspect);});
            var circle=Trim(tile,Finish.Seal,14,7,88,88,seen?StampInk[i]:"d4c2a4",seen?Paper:"b79e76",42);
            if(seen)Icon(circle,Catalog.Portrait(id,i),1,1,86);
            else Big(circle,"?",2,1,84,80,42,Snow);
            Big(tile,Catalog.ColorNames[i],115,12,209,42,30,Ink,Left);
            Type(tile,seen?state.held[id*3+i]+" in bag":"Not found yet",116,51,221,36,tallMenu?24:22,seen?Pine:Cocoa,Left);
            Pin(tile,"coin",tallMenu?408:301,23,58,false);
            Big(tile,Money(Run.Value(id,i)),tallMenu?466:358,19,tallMenu?141:113,62,29,Ink);
        }
    }
}
