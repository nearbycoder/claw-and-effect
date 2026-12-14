using System;
using UnityEngine;
using UnityEngine.UI;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public abstract partial class CandyCanvas
    {
        // These numbers are the signed distance shapes in Trimmings.shader.
        protected enum Finish { Cloth=1, Paper, Ticket, Awning, Plunger, Ribbon, Rays, Dots, Backdrop, Sparkle, Tape, Inset, Sewn, Seal, Chevron }
        protected const string Cherry="f66051",Merlot="ac3940",Sea="13716c",Pool="38bca7",Ice="c3efe4",
            Denim="315673",Navy="1a3e50",Paper="fff5d9",Mango="ffbf49",Caramel="bf6628",Leaf="418462";
        Material trims,transfer;
        Font display;
        Texture2D stickers,postcards;
        void LoadPins(){
            display=Resources.Load<Font>("Fonts/Lilita/LilitaOne");
            stickers=Resources.Load<Texture2D>("Icons/Pins");
            postcards=Resources.Load<Texture2D>("Icons/Postcards");
            trims=new Material(Resources.Load<Shader>("Shaders/Trimmings"));
            transfer=new Material(Resources.Load<Shader>("Shaders/DieCut"));
        }
        protected static RectTransform Tilt(RectTransform item,float angle)
        {
            item.localEulerAngles=new Vector3(0,0,angle);return item;
        }
        protected CandyShape Art(RectTransform parent,Finish finish,float x,float y,float w,float h,string face,string edge,
                                  float corner=21,float alpha=1,float turn=0)
        {
            var g=ShapeAt(parent,x,y,w,h,face,corner,(int)finish,alpha);
            g.secondary=Hex(edge);g.material=trims;
            if(turn!=0)Tilt(g.rectTransform,turn);
            return g;
        }
        protected RectTransform Trim(RectTransform parent,Finish finish,float x,float y,float w,float h,string face,string edge,
                                     float corner=21,float alpha=1,float turn=0)
            =>Art(parent,finish,x,y,w,h,face,edge,corner,alpha,turn).rectTransform;
        protected Text Big(RectTransform parent,string text,float x,float y,float w,float h,int size,string color=Ink,
            TextAnchor align=TextAnchor.MiddleCenter,string extrusion=null)
        {
            var g=Type(parent,text,x,y,w,h,size,color,align);
            g.font=display;
            if(extrusion!=null){
                var rim=g.gameObject.AddComponent<Shadow>();rim.effectColor=Hex(extrusion,.95f);
                rim.effectDistance=new Vector2(0,-Mathf.Clamp(size*.066f,1.4f,4.5f)*TextScale);
            }
            return g;
        }
        protected RawImage Pin(RectTransform parent,string key,float x,float y,float size,bool cut=true,float angle=0)
        {
            var r=Box(parent,key,x,y,size,size);
            var p=r.gameObject.AddComponent<RawImage>();p.raycastTarget=false;
            p.texture=stickers;p.uvRect=Emblems.RectOf(key);
            if(cut)p.material=transfer;
            if(angle!=0)Tilt(r,angle);
            return p;
        }
        protected void SetPin(RawImage pin,string key)=>pin.uvRect=Emblems.RectOf(key);
        protected RawImage Postcard(RectTransform parent,int room,float x,float y,float w,float h)
        {
            var r=Box(parent,"Cabinet postcard",x,y,w,h);
            var stamp=r.gameObject.AddComponent<RawImage>();stamp.raycastTarget=false;stamp.texture=postcards;
            stamp.uvRect=new Rect((room%2)*.5f+.0012f,1-(room/2+1)/3f+.0014f,.4976f,1f/3-.0028f);
            return stamp;
        }
        protected void Shine(RectTransform p,float x,float y,float d,string fill="fff8c8",float angle=0)
            =>Trim(p,Finish.Sparkle,x,y,d,d*1.15f,fill,"ffffff",0,1,angle);
        protected void Stars(RectTransform p,float x,float y,float d)
        {
            Shine(p,x,y,d);Shine(p,x+d*.92f,y-d*.37f,d*.58f,Mango,9);
            ShapeAt(p,x+d*1.19f,y+d*.67f,d*.254f,d*.254f,Snow,21);
        }
        protected static string Lip(string face)
        {
            switch(face){
                case Coral:case Cherry:case Berry:return "b03335";
                case Mint:case Pool:case Sea:return "0e575b";
                case Denim:case Navy:return "142c48";
                case Sunny:case Lemon:case Mango:return "c77727";
                case "9063ac":return "583573";
                case "eee0be":return "caa775";
                case "e58440":case "f79530":case Honey:return "a74925";
                case "b08576":return "704b43";
                case "eed6ac":return "b49a72";
                case "c3d7cc":return "81978a";
                default:return "154646";
            }
        }
        protected RectTransform Keycap(RectTransform parent,string word,float x,float y,float w,float h,string face,
                                      Action press,int size=27,string icon=null,bool major=false,string color=Snow)
        {
            var r=Box(parent,"Keycap",x,y,w,h);
            float ring=major?6:0;
            if(major){
                ShapeAt(r,-1,-1,w+2,h+2,"99513a",h*.5f,2);
                ShapeAt(r,0,-2,w,h,Paper,h*.5f);
            }
            Trim(r,Finish.Plunger,ring,ring-1,w-ring*2,h-ring*2,face,Lip(face),Mathf.Min(h*.47f,34));
            float iconW=icon==null?0:h*.84f;
            if(icon!=null)Pin(r,icon,ring+5,(h-iconW)*.5f-3,iconW,false);
            bool dark=color==Ink||color==Navy;
            if(word!=null)Big(r,word,ring+iconW+7,-3,w-2*ring-iconW-14,h-2,size,color,TextAnchor.MiddleCenter,
                dark?null:Lip(face));
            if(press!=null)Tap(r,press);
            return r;
        }
        protected void Rule(RectTransform p,float x,float y,float width,string color="d5b890"){
            int n=Mathf.Max(1,Mathf.FloorToInt(width/15));
            for(int j=0;j<n;j++)ShapeAt(p,x+j*(width/n),y,width/n*.61f,2.4f,color,2);
        }
    }
}
