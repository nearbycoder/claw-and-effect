using UnityEngine;
namespace PlushPanic
{
    public static class Emblems
    {
        public const int Across=6,Down=6;
        public static readonly string[] Keys={
            "ticket","coin","clasp","settings","bag","book",
            "camera","badge","magnet","ui_pad","ui_reel","ui_thread",
            "ui_bell","ui_sound","ui_motion","ui_lock","ui_map","trophy",
            "keeper","bookworm","lucky","listener","coach","parade",
            "double","cushion","shower","snackbag","grow","goldduck",
            "buzz","pin","check","music","starball","boop"
        };
        public static Rect RectOf(string name)
        {
            int i=System.Array.IndexOf(Keys,name);
            if(i<0)throw new System.ArgumentException("Unknown emblem "+name);
            return new Rect(i%Across/(float)Across,1-(i/Across+1)/(float)Down,1f/Across,1f/Down);
        }
    }
}
