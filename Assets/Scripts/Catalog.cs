using System;

namespace PlushPanic
{
    public static partial class Catalog
    {
        public const int Rooms=6, Count=Rooms*Slots, Capsule=Count, Columns=32;
        public static int Rows=>(Models.Length+2*Count+Columns-1)/Columns;
        public static readonly string[] RoomsList={
            "Cotton Cove","Sugar Street","Tide Pool","Mossy Hollow","Starlight Station","Dream Parade"
        };
        public static readonly string[] ColorNames={"Classic","Sorbet","Gilded"};
        static readonly string[] Pastels={"ef9bbc","a696f1","81dfce","81bbf8","f597a4","ac97fc"};
        public static int Rank(int id)=>Ranks[id];
        public static int Star(int zone)=>zone*Slots+5;
        public static int Zone(int id)=>id/Slots;
        public static string Paint(int id,int variant)=>variant==2?"ffcc42":variant==1?Pastels[id%Pastels.Length]:null;
        public static string Trim(int id,int variant)=>variant==2?"ff9146":variant==1?"ffda84":null;
        public static int Portrait(int id,int variant)=>variant==0?id:Models.Length+(variant-1)*Count+id;
        public static int Icon(string name)=>Array.IndexOf(Models,name);
    }
}
