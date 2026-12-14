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
            Trim(sheet,Finish.Cloth,15,13,1018,183,Inked[z],Tide[z],38);
            Pin(sheet,"bookworm",15,-31,173,true,4);
            Big(sheet,"Plush album",188,24,404,76,54,Paper,Left,Navy);
            Stars(sheet,565,38,28);
            var total=Trim(sheet,Finish.Ticket,644,25,276,85,Sunny,Mango,16,1,-2);
            Big(total,state.AlbumCount+" / "+Catalog.Count+" toys",8,5,260,40,30,Cocoa);
            Type(total,state.Variants+" / "+(Catalog.Count*3)+" colors",8,43,260,35,21,Cocoa);
            CloseKey();
            for(int i=0;i<Catalog.Rooms;i++){
                int zone=i;
                bool current=albumRoom==zone;
                var tab=Trim(sheet,Finish.Plunger,45+i*162,current?117:128,155,current?84:73,
                    current?Paper:Tide[i],Cover[i],22);
                Icon(tab,Catalog.Star(zone),2,current?6:3,64);
                Big(tab,ShortRoom[i],61,current?9:3,89,56,25,Inked[i]);
                if(current)Trim(tab,Finish.Tape,23,62,104,9,Sky[i],Tide[i],1);
                Tap(tab,()=>{albumRoom=zone;page=0;ToPanel(Panel.Album);});
            }
            Trim(sheet,Finish.Paper,24,188,999,488,Paper,"f7d6a2",19);
            Binding(208,83,6);
            var ids=new System.Collections.Generic.List<int>();
            for(int j=0;j<Catalog.Slots;j++){
                int id=albumRoom*Catalog.Slots+j;
                if(!gaps||state.counts[id]==0)ids.Add(id);
            }
            int pages=Math.Max(1,(ids.Count+9)/10);
            page=Mathf.Clamp(page,0,pages-1);
            Big(sheet,Catalog.RoomsList[z],60,194,264,46,30,Inked[z],Left);
            CounterPatch(sheet,329,198,119,38,state.RoomCount(z)+" / "+Catalog.Slots,Cover[z]);
            Type(sheet,z>state.furthest?"Unlock this cabinet to play":"Tap a toy to turn it around",539,193,455,46,23,Ink,Right);
            for(int j=0;j<10&&page*10+j<ids.Count;j++)Sticker(j,ids[page*10+j]);
            if(ids.Count==0){
                Pin(sheet,"parade",414,264,242,true,-4);
                Big(sheet,"All 50 found!",42,508,964,68,49,Inked[z]);
                Type(sheet,"Show all to browse your collection.",44,574,960,41,24,Ink);
            }
            Keycap(sheet,gaps?"Show all":"Missing only",44,688,250,70,gaps?Cherry:Sea,()=>{gaps=!gaps;page=0;ToPanel(Panel.Album);},27);
            PageArrow(326,false,pages);
            for(int n=0;n<pages;n++){
                int index=n;
                Keycap(sheet,(n+1).ToString(),427+99*n,688,81,70,page==n?Cherry:Oat,
                    ()=>{page=index;ToPanel(Panel.Album);},31,null,false,page==n?Snow:Ink);
            }
            PageArrow(923,true,pages);
        }
        void PageArrow(float x,bool right,int pages)
        {
            var b=Keycap(sheet,null,x,688,81,70,Sea,()=>{page=(page+(right?1:pages-1))%pages;ToPanel(Panel.Album);});
            Trim(b,Finish.Chevron,25,21,31,19,Snow,Snow,1,1,right?90:-90);
        }
        static readonly string[] StampInk={"28b29b","b36bc7","febb32"};
        void Sticker(int j,int id)
        {
            int z=albumRoom;
            bool found=state.counts[id]>0;
            bool star=Catalog.Star(z)==id;
            var row=Trim(sheet,Finish.Paper,56+(j%5)*191,247+(j/5)*211,181,198,
                found?Light:star?"ffedb9":"fff6da",found?Tide[z]:star?"ffc247":"e7cea6",19);
            Trim(row,found?Finish.Rays:Finish.Inset,6,6,169,115,
                found?Tide[z]:star?"fbd674":"efe5c7",found?Light:star?"e5a44c":"dac59b",15);
            int edition=(state.discoveries[id]&1)!=0?0:(state.discoveries[id]&2)!=0?1:found?2:0;
            var image=Icon(row,Catalog.Portrait(id,edition),32,3,118);
            if(!found)image.color=Hex("a6aaa4",.83f);
            if(star)Pin(row,"badge",129,-6,55);
            else if(found)Shine(row,138,19,22);
            Big(row,(id+1).ToString("000"),9,7,40,27,17,found?Inked[z]:Cocoa,Left);
            Big(row,Catalog.Names[id],5,122,171,36,24,found?Inked[z]:Ink);
            if(found){
                Big(row,"×"+state.counts[id],16,155,56,33,22,Inked[z],Left);
                for(int n=0;n<3;n++){
                    int mask=state.discoveries[id]&(1<<n);
                    var stamp=Trim(row,mask==0?Finish.Inset:Finish.Seal,70+n*31,157,27,27,
                        mask==0?"fff5d4":StampInk[n],mask==0?"cbb993":"ffda8d",14);
                    if(mask!=0)Shine(stamp,6,5,14,Snow);
                }
            }else if(state.CanFit(id)){
                Big(row,"Ready to catch",5,154,171,35,20,Sea);
            }else{
                Pin(row,"ui_lock",22,154,33,false);
                Type(row,"Claw LV "+Run.Required(id),57,155,120,33,19,Cocoa,Left);
            }
            Tap(row,()=>{inspected=id;dye=edition;ToPanel(Panel.Inspect);});
        }
        void Inspect()
        {
            int id=inspected,z=Catalog.Zone(id);
            Frame(Cover[z],Tide[z]);
            Studio(Catalog.Names[id],Catalog.RoomsList[z]+"    ·    Claw level "+Run.Required(id),
                "bookworm",Inked[z],Cover[z]);
            CounterPatch(sheet,715,45,130,50,"No. "+(id+1).ToString("000"),Inked[z]);
            modelArea=Trim(sheet,Finish.Paper,49,157,437,493,"fffef4",Paper,9,1,2);
            Trim(modelArea,Finish.Rays,13,13,411,383,Sky[z],Snow,5);
            Stars(modelArea,50,76,29);Stars(modelArea,338,271,31);
            Model(modelArea,id,dye,13,0,411);
            Trim(modelArea,Finish.Tape,132,-9,166,40,Tide[z],Cover[z],1,.9f,-5);
            Big(modelArea,state.counts[id]>0?"Caught "+state.counts[id]+(state.counts[id]==1?" time":" times"):"Still to find",10,403,417,45,32,Inked[z]);
            Type(modelArea,"Drag to rotate",15,445,407,38,23,Sub);
            Trim(sheet,Finish.Ticket,513,155,491,134,"ffe49d","f2b560",19,1,-1);
            Type(sheet,Catalog.Notes[id],550,168,423,104,26,Cocoa,Left);
            for(int i=0;i<3;i++)Swatch(id,i);
            Keycap(sheet,"Back to album",44,680,446,74,Sea,Back,29,"book");
            bool here=z==state.room;
            bool ready=state.CanFit(id);
            string button=!ready?"Needs claw LV "+Run.Required(id):!here?"Visit cabinet":
                game.IsExposed(id)?"Aim at this toy":"Request next refill";
            Action act=ready?(Action)(()=>{if(!here)game.VisitRoom(z);else game.Request(id);}):null;
            Keycap(sheet,button,518,680,486,74,ready?Cherry:Oat,act,29,
                ready?(here?"clasp":"ui_map"):"ui_lock",false,ready?Snow:Cocoa);
        }
        void Swatch(int id,int i)
        {
            bool seen=(state.discoveries[id]&(1<<i))!=0,picked=seen&&dye==i;
            var tile=Trim(sheet,picked?Finish.Cloth:Finish.Paper,513,313+117*i,491,102,
                picked?"98e4cd":seen?"fffdf1":"ecdfc8",picked?Snow:"dfc3a5",22);
            if(seen)Tap(tile,()=>{dye=i;ToPanel(Panel.Inspect);});
            var circle=Trim(tile,Finish.Seal,14,7,88,88,seen?StampInk[i]:"d4c2a4",seen?Paper:"b79e76",42);
            if(seen)Icon(circle,Catalog.Portrait(id,i),1,1,86);
            else Big(circle,"?",2,1,84,80,42,Snow);
            Big(tile,Catalog.ColorNames[i],115,12,209,42,30,Ink,Left);
            Type(tile,seen?state.held[id*3+i]+" in bag":"Not found yet",116,51,221,36,22,seen?Pine:Cocoa,Left);
            Pin(tile,"coin",301,23,58,false);
            Big(tile,Money(Run.Value(id,i)),358,19,113,62,29,Ink);
        }
    }
}
