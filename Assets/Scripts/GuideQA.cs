#if CLAW_QA && UNITY_STANDALONE
using UnityEngine;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
        // The spoiler sheets are made from the same portraits, names and level
        // requirements as the album. No hand-maintained second catalog.
        public void Poster(int room)
        {
            SizeChanged();
            ClearBoard();ClearPaper();
            var theme=Cabinet.Themes[room];
            var backing=ShapeAt(board,-2,-2,W+4,H+4,theme[6],0).rectTransform;
            const float border=22;
            float margin=border+3;
            Icon(backing,Catalog.Star(room),margin,4,114);
            Type(backing,"CLAW  &  EFFECT     /     THE PLUSH ALBUM",158,14,774,33,20,Milk,Left);
            Type(backing,Catalog.RoomsList[room],156,43,811,66,53,Snow,Left);
            Type(backing,"CABINET   0"+(room+1)+" / 06",W-440,14,413,37,24,Milk,Right);
            Type(backing,"Toys "+(room*Catalog.Slots+1).ToString("000")+" to "+((room+1)*Catalog.Slots).ToString("000"),
                W-440,51,413,49,33,Snow,Right);
            float w=(W-2*border+4)/10f,h=(H-159)/5f;
            for(int k=0;k<Catalog.Slots;k++){
                int id=room*Catalog.Slots+k;
                bool star=Catalog.Star(room)==id;
                var tile=ShapeAt(backing,border+k%10*w,118+k/10*h,w-6,h-6,star?"ffdc88":Light,17,0).rectTransform;
                Type(tile,(id+1).ToString("000"),9,4,w-25,20,14,Sub,Left);
                Type(tile,"LV "+Run.Required(id),9,4,w-25,20,14,Sub,Right);
                float size=h-55;
                Icon(tile,id,(w-6-size)*.5f,19,size);
                Type(tile,Catalog.Names[id],4,h-34,w-14,24,16,Ink);
            }
            Type(backing,"Grow your claw to the level on each tag. Catch the giant on the gold tag and 17 other toys to finish the cabinet.",
                margin,H-39,W-2*margin,32,18,Snow,Left,false);
            Type(backing,"NEARBY CODER",W-297,H-39,273,32,18,Milk,Right);
        }
    }
}
#endif
