using UnityEngine;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;
namespace PlushPanic
{
    public sealed partial class Cabinet
    {
        Transform Sign(string key,float x,float y,float width,string ink=null,float roll=0,float depth=3.23f)
        {
            var prop=art.Part(Root,key,new V(x,y,depth),new V(width,width,width*.48f),ink);
            prop.localEulerAngles=new V(key=="ringplanet"?23:0,0,roll);
            return prop;
        }
        void Marquee()
        {
            string gold=palette[4],cream="fff0ca",trim=palette[3],aqua=palette[1];
            // Top and apron are visible when the viewport is tall or tilted.
            Box(0,6.98f,1.47f,12.22f,.43f,6.39f,aqua);
            Box(0,7.17f,-1.82f,12.34f,1.27f,.45f,trim,2,"bigbutton");
            Box(0,7.14f,-2.05f,11.91f,.886f,.29f,gold,2,"bigbutton");
            Box(0,7.17f,-2.21f,11.57f,.647f,.19f,palette[6],2,"bigbutton");
            for(int t=-1;t<=1;t+=2){
                Sign("cloudsign",t*1.256f,7.12f,1.884f,cream,t*11,-2.49f);
                for(int j=0;j<6;j++)
                    Sign("bulb",t*(2.64f+.553f*j),7.16f,.26f,null,0,-2.373f);
            }
            Sign("badge",0,7.17f,1.47f,null,0,-2.58f);
        }
        void Theme()
        {
            string gold=palette[4],cream="fff0ca",trim=palette[3],aqua=palette[1];
            for(int i=-4;i<=4;i++)Sign("badge",1.297f*i,-1.235f,i%2==0?.489f:.325f,
                i%2==0?gold:cream,16*i,-4.044f);
            switch(room){
                case 0: return;
                case 1:
                    for(int i=-9;i<=9;i++){
                        var x=.599f*i;
                        string color=i%2==0?"f27078":"ffedbd";
                        Box(x,5.189f,3.19f,.607f,1.754f,.244f,color,5);
                        art.Part(Root,"sphere",new V(x,4.337f,3.181f),new V(.611f,.674f,.251f),color);
                    }
                    foreach(var x in new[]{-3.83f,-2.07f,4.41f}){
                        float y=x< -3?3.31f:2.968f;
                        Stripe(new V(x,2.29f,3.169f),new V(x+.14f,y,3.169f),.056f,cream);
                        Sign("candywheel",x+.16f,y,x< -3?1.146f:.793f,null,x*28);
                    }
                    Sign("badge",1.667f,3.56f,.552f,gold,23);
                    break;
                case 2:
                    for(int j=-7;j<=7;j++){
                        var x=j*.767f;
                        art.Part(Root,"sphere",new V(x,2.39f+.152f*Mathf.Sin(x*2),3.29f),
                            new V(1.21f,.973f,.135f),j%2==0?"64c4da":"75d8dc");
                    }
                    for(int k=0;k<17;k++){
                        float x=(k%4)*2.44f-4.3f+.238f*Mathf.Sin(k);
                        Sign("bubble",x,2.913f+(k/4)*.617f,.25f+.32f*(k%3)*.5f,null,0,3.133f);
                    }
                    Sign("reef",-3.244f,3.577f,1.29f,"ffad56",14,3.101f);
                    Sign("reef",-2.089f,3.107f,.771f,"ffe8ad",-19,3.101f);
                    Sign("reef",1.638f,3.832f,1.046f,"f5907b",8,3.101f);
                    Sign("reef",3.789f,4.361f,.74f,cream,-9,3.101f);
                    break;
                case 3:
                    for(int j=0;j<12;j++){
                        float h=.82f+Mathf.Abs(Mathf.Sin(j*9))*.98f;
                        if(j==8||j==9)continue;
                        Sign("spruce",j*.93f-5.07f,2.21f+h*.41f,h,null,0,3.055f);
                    }
                    for(int k=0;k<7;k++)
                        Sign("blossom",k*1.433f-4.41f,4.33f+.35f*Mathf.Sin(k*13),k%2==0?.58f:.412f,null,k*81);
                    Sign("cloudsign",-2.626f,3.772f,1.24f);
                    Sign("cloudsign",2.41f,3.61f,1.83f);
                    break;
                case 4:
                    Box(0,4.317f,3.371f,10.661f,3.841f,.098f,"454477",5);
                    var points=new[]{new V(-4.721f,3.32f,3.23f),new V(-3.99f,3.911f,3.23f),
                        new V(-3.406f,3.343f,3.23f),new V(-2.325f,3.666f,3.23f),new V(-2.121f,4.376f,3.23f)};
                    for(int i=1;i<points.Length;i++)Stripe(points[i-1],points[i],.024f,"abadf7");
                    foreach(var p in points)Sign("badge",p.x,p.y,.307f,cream,13,3.164f);
                    Sign("ringplanet",-1.596f,2.98f,1.492f,null,19,3.039f);
                    Sign("ringplanet",3.643f,4.079f,1.93f,null,-22,3.037f);
                    for(int k=0;k<37;k++){
                        float x=Mathf.Repeat(k*1.592f,10.294f)-5.147f;
                        float y=2.636f+Mathf.Repeat(k*1.379f,3.19f);
                        Sign(k%4==0?"badge":"sphere",x,y,k%4==0?.187f:.067f,cream,k*43,3.275f);
                    }
                    break;
                case 5:
                    var colors=new[]{"ff7065","ffda6c","71ddd2","a6a9f8","fff1c5"};
                    V last=V.zero;
                    for(int k=0;k<19;k++){
                        float x=(k-9)*.569f,y=4.43f+.41f*Mathf.Cos((k-9)*.613f);
                        var p=new V(x,y,3.153f);
                        if(k>0)Stripe(last,p,.038f,cream);
                        Sign("pennant",x,y-.279f,.621f,colors[k%5],8*Mathf.Sin(x),3.15f);
                        last=p;
                    }
                    Sign("music",-4.18f,3.38f,.889f,cream,19);
                    Sign("music",-2.56f,2.899f,.681f,gold,-14);
                    Sign("music",1.768f,3.462f,.733f,cream,9);
                    Sign("badge",-3.228f,3.222f,.472f,trim,13);
                    Sign("badge",4.26f,3.031f,.652f,gold,13);
                    break;
            }
        }
    }
}
