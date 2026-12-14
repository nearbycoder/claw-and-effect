using UnityEngine;
using static PlushPanic.ToyArt;
using V = UnityEngine.Vector3;

namespace PlushPanic
{
    public sealed partial class Cabinet
    {
        public static readonly V Chute=new V(-4.49f,0,-1.46f);
        public static readonly V Feed=new V(2.83f,2.21f,3.1f);
        public static readonly string[][] Themes = {
            new[]{"87d9cd","55bbb1","e0f0d4","ff745d","ffe5b0","a1ddc7","237e7c","ffd477"},
            new[]{"f4a9a8","f68494","ffe6c4","da455a","ffdf99","ffc59f","a13850","fff1c9"},
            new[]{"6ac1e3","387fba","a9e6ed","f99359","ffefb9","88d5dd","225c8e","a9e7fb"},
            new[]{"95c781","588b64","d8e4ad","db7043","f5d69b","adce83","305b53","ffd768"},
            new[]{"696aa5","43487a","7879b4","ad82de","fdd098","8b89c9","30295c","f4bbff"},
            new[]{"eb99b4","b85d93","ffd6b0","df476d","ffe0a3","efb8c0","87356d","ffcd51"}
        };
        readonly ToyArt art;
        readonly Mesh paint,roof;
        public const int CanopyLayer=9;
        public Transform Root {get; private set;}
        public Transform Hatch {get;private set;}
        readonly Transform[] lights=new Transform[20];
        readonly Transform[] bulbs=new Transform[20];
        string[] palette;
        int room;
        public Cabinet(ToyArt library,Transform parent,int room)
        {
            art=library;
            Root=Group(parent,"Prize bay",V.zero);
            this.room=room;palette=Themes[room];
            BuildCase();BuildChute();BuildFeed();Theme();
            paint=art.CombineCabinet(Root,Hatch);
            // The high camera looks through the open top, as if the lid swung away.
            var bay=Root;
            Root=Group(bay,"Marquee",V.zero);
            Marquee();
            roof=art.CombineCabinet(Root,Hatch,CanopyLayer);
            Root=bay;
        }

        public void Dispose()
        {
            Root.gameObject.SetActive(false);
            Object.Destroy(paint);Object.Destroy(roof);Object.Destroy(Root.gameObject);
        }

        Transform Box(float x,float y,float z,float w,float h,float d,string col,int finish=2,string mesh="casecube",Transform root=null)
            =>art.Part(root?root:Root,mesh,new V(x,y,z),new V(w,h,d),col,finish);
        Transform Ball(float x,float y,float z,float size,string col)
            =>art.Part(Root,"sphere",new V(x,y,z),V.one*size,col);
        Transform Stripe(V a,V b,float width,string col,Transform parent=null)
        {
            var obj=art.Part(parent?parent:Root,"barrel",(a+b)*.5f,new V(width,(b-a).magnitude,width),col,2);
            obj.up=b-a;
            return obj;
        }

        void BuildCase()
        {
            string aqua=palette[0],teal=palette[1],cream=palette[2],coral=palette[3],rim=palette[4],floor=palette[5],dark=palette[6];
            Box(0,-2.75f,0,42,1.7f,34,dark,5);
            Box(0,-1.19f,-3.74f,12.1f,2.34f,.45f,teal);
            Box(0,-.424f,-3.756f,12.1f,.212f,.49f,rim);
            for(int i=-12;i<=12;i++)Box(i*.47f,-1.63f,-3.971f,.225f,2f,.032f,aqua,5);
            for(int t=-1;t<=1;t+=2)Box(t*6.19f,-.21f,.65f,.591f,3.49f,8.33f,teal);
            // The opening on the left is cut into the bed so a toy really drops below the lip.
            Box(1.2f,-.27f,0,9.46f,.54f,7.35f,floor,5);
            Box(-4.7f,-.27f,1.63f,2.54f,.54f,4.05f,floor,5);
            Box(-4.7f,-.27f,-3.06f,2.54f,.54f,1.25f,floor,5);
            Box(-5.72f,-.27f,-1.42f,.52f,.54f,2.16f,floor,5);
            Box(0,3.2f,3.87f,13.48f,7.62f,.54f,teal);
            Box(0,3.32f,3.54f,11.72f,6.75f,.18f,aqua);
            for(int i=-5;i<=5;i++)
            {
                float x=i*1.05f;
                Box(x,3.53f,3.418f,.53f,6.76f,.04f,cream,5);
                if(room==1)for(int j=0;j<6;j++)
                    Box(x+(j%2==0?0:.52f),j*1.04f+.53f,3.387f,.53f,.53f,.028f,aqua,5);
            }
            Box(0,1.29f,3.28f,11.8f,2.12f,.26f,teal);
            Box(0,.98f,3.11f,11.7f,1.82f,.12f,aqua);
            Box(0,2.32f,3.13f,11.73f,.095f,.17f,rim);
            Box(0,.218f,3.01f,11.8f,.41f,.46f,cream);
            Box(0,.058f,3.02f,11.6f,.12f,.58f,teal);
            Box(0,6.38f,3.08f,12.26f,.44f,.8f,teal);
            Box(0,6.12f,3.06f,12.14f,.16f,.65f,rim);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*5.93f;
                Box(x,3.18f,0,.42f,7.3f,7.6f,teal);
                Box(x-side*.21f,3.59f,0,.104f,5.6f,6.63f,cream,5);
                Box(x-side*.23f,1.1f,0,.16f,2.13f,7f,aqua);
                Box(x-side*.23f,.37f,0,.26f,.93f,7.1f,teal);
                Box(x-side*.27f,.86f,0,.22f,.135f,7.1f,rim);
                Box(x-side*.25f,2.14f,0,.19f,.146f,7.06f,rim);
                Box(x-side*.19f,5.66f,0,.13f,.2f,7.24f,rim);
                for(int j=0;j<6;j++)
                    Box(x-side*.29f,3.99f,2.61f-j*1.14f,.072f,3.4f,.58f,aqua,5);
                Box(x-side*.46f,3.04f,3.1f,.78f,6.84f,.74f,coral);
                Box(x-side*.46f,3.04f,2.732f,.55f,6.84f,.11f,"b55432");
                for(int j=0;j<10;j++)
                {
                    var p=new V(x-side*.46f,.52f+j*.59f,2.659f);
                    int n=j+(side==1?10:0);
                    bulbs[n]=art.Part(Root,"bulb",p,V.one*.348f);
                    lights[n]=art.Decal(Root,p-V.forward*.114f,V2(.91f,.91f),Hex("ffd24b",.75f),3,false);
                }
                Stripe(new V(x-side*.58f,0,2.61f),new V(x-side*.58f,6.5f,2.61f),.04f,rim);
                Stripe(new V(x-side*.46f,.78f,2.54f),new V(x-side*.46f,.78f,-3.4f),.085f,rim);
                Box(x,3.7f,-3.71f,.48f,8.8f,.47f,coral);
                Box(x-side*.28f,3.7f,-3.71f,.128f,8.8f,.39f,rim);
                Box(x+side*4.87f,2.39f,4.24f,10.3f,12,.6f,teal,5);
                art.Decal(Root,new V(side*5.59f,.008f,0),new Vector2(1.3f,11),Hex(dark,.34f));
            }
            Box(0,.01f,-3.65f,12f,.54f,.46f,coral);
            Box(0,.31f,-3.61f,12f,.14f,.39f,rim);
            art.Decal(Root,new V(0,.008f,3.02f),new Vector2(19,1.82f),Hex(dark,.39f));
            // Little enamel ornaments on the pinstriped rear panel.
            var decos=new[]{new V(-3.69f,3.9f,3.18f),new V(-1.79f,2.93f,3.19f),new V(.57f,4.65f,3.23f),
                            new V(3.79f,4.46f,3.18f),new V(1.25f,3.26f,3.16f),new V(-2.04f,5.48f,3.18f)};
            for(int i=0;room==0&&i<decos.Length;i++)
            {
                var p=decos[i];float w=i%2==0?1.52f:.86f;
                var symbol=i%2==0?"cloudsign":"badge";

                art.Part(Root,symbol,p,new V(w,w*.83f,w*.46f),i%2==0?null:palette[7]).localEulerAngles=V.forward*(i%2==0?0:16);
                art.Decal(Root,p+new V(.02f,-.084f,.206f),V2(w*1.7f,w),Hex(dark,.32f),0,false);
            }
            var rng=new System.Random(516+room);
            for(int i=0;i<44;i++){
                float x=(float)(rng.NextDouble()*10.8-5.4),y=(float)(rng.NextDouble()*5+.62);
                if(Mathf.Abs(x-2.83f)<1.2f && Mathf.Abs(y-2.25f)<1.27f)continue;
                var p=new V(x,y,y>2.4f?3.34f:3.02f);
                art.Part(Root,i%5==0?"badge":"sphere",p,V.one*(.058f+.075f*(i%3)),i%4==0?rim:"fff7d2");
            }
        }
        static Vector2 V2(float x,float y)=>new Vector2(x,y);

        void BuildChute()
        {
            float x=Chute.x,z=Chute.z;
            string rim=palette[4],coral=palette[3],edge=palette[6];
            for(int t=-1;t<=1;t+=2)
            {
                Box(x+t*1.011f,-.84f,z,.22f,2.72f,2.21f,coral);
                Box(x,-.84f,z+t*1.01f,2.22f,2.72f,.24f,coral);
                Box(x+t*1.005f,.54f,z,.216f,.18f,2.24f,rim,2,"bigbutton");
                Box(x,.54f,z+t,2.23f,.18f,.218f,rim,2,"bigbutton");
                Box(x+t*.906f,-1.1f,z,.052f,1.86f,1.92f,edge,5);
                Box(x,-1.1f,z+t*.91f,1.85f,1.86f,.042f,edge,5);
                for(int j=0;j<2;j++){
                    Box(x+t*.164f,.32f-j*.239f,z+.861f,.435f,.101f,.087f,"fff4c5",4,"bigbutton").localEulerAngles=V.forward*t*29;
                }
            }
            Box(x,-1.94f,z,2,.15f,2,"31283f",5);
            Box(x,.26f,z-1.13f,1.95f,.37f,.065f,palette[1]);
            for(int i=-2;i<=2;i++) Ball(x+i*.33f,.25f,z-1.168f,.098f,"fff1a8");
            art.Decal(Root,new V(x,.014f,z),V2(4.5f,4.5f),Hex(edge,.38f));
        }

        void BuildFeed()
        {
            float x=Feed.x;
            Box(x,Feed.y,3.13f,2.2f,1.82f,.46f,palette[4],2,"bigbutton");
            Box(x,Feed.y,2.88f,2.05f,1.69f,.18f,palette[6],5,"bigbutton");
            Hatch=Group(Root,"Restock flap",new V(x,Feed.y+.78f,2.71f));
            Box(0,-.78f,0,1.93f,1.542f,.152f,palette[0],2,"bigbutton",Hatch);
            for(int t=-1;t<=1;t+=2){
                Box(t*.462f,.036f,-.028f,.301f,.155f,.245f,palette[7],2,"bigbutton",Hatch);
                Box(t*.131f,-.964f,-.108f,.38f,.117f,.088f,"fff6cd",2,"bigbutton",Hatch).localEulerAngles=V.forward*t*33;
                Box(t*.126f,-1.19f,-.108f,.364f,.101f,.088f,"fff6cd",2,"bigbutton",Hatch).localEulerAngles=V.forward*t*33;
            }
            art.Part(Hatch,"badge",new V(0,-.483f,-.115f),new V(.61f,.61f,.27f));
        }

        public void Animate(float t,float open,bool party)
        {
            Hatch.localRotation=Quaternion.Euler(open*81,0,0);
            for(int i=0;i<lights.Length;i++)
            {
                float wave=.5f+.5f*Mathf.Cos((i%10)*.95f-t*(party?9:2.2f));
                lights[i].localScale=V.one*(1.26f+wave*(party?.74f:.35f));
            }
        }
    }
}
