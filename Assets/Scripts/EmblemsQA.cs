#if CLAW_QA && UNITY_STANDALONE
using System;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public partial class Arcade
    {
        Transform studio;
        // Bake every pin and map illustration from a little diorama of the
        // collection meshes. The UI can then use just two texture atlases.
        Transform Stamp(string key,float x,float y,float z,float span,float roll=0,float yaw=0,float pitch=6,int finish=0,string tint=null)
        {
            var bounds=art.Bounds(key);
            float s=span/Mathf.Max(bounds.size.x,bounds.size.y);
            int id=Array.IndexOf(Catalog.Models,key);
            var obj=art.Part(studio,key,V.zero,V.one*s,tint,-1,
                finish==0?null:Catalog.Paint(id,finish),finish==0?null:Catalog.Trim(id,finish),finish==2);
            obj.localRotation=Quaternion.Euler(pitch,yaw,roll);
            obj.localPosition=new V(x,y,z)-obj.localRotation*bounds.center*s;
            return obj;
        }
        void IconStage(string id){
            void pin(float x,float y,float d,float r)=>Stamp("badge",x,y,-.03f,d,r,-4,3);
            switch(id){
                case "keeper":
                    Stamp("capy",-.04f,.054f,.085f,.849f,-7,-10);
                    Stamp("bag",.211f,-.238f,-.325f,.434f,-12,8);
                    Stamp("coin",-.294f,-.299f,-.29f,.261f,14,-12);pin(.345f,.257f,.181f,-11);break;
                case "bookworm":
                    Stamp("bunny",.009f,.111f,.163f,.846f,-6,-6);
                    Stamp("book",.008f,-.21f,-.317f,.762f,-2,-5);
                    pin(.35f,.299f,.177f,-9);break;
                case "lucky":
                    Stamp("ui_bell",.02f,.015f,0,.826f,-17,-15);
                    pin(-.356f,.236f,.183f,14);pin(.308f,-.287f,.187f,12);break;
                case "listener":
                    Stamp("duck",-.016f,-.048f,0,.682f,5,-6);
                    Stamp("headphones",-.037f,.037f,.02f,.922f,5,-6);
                    Stamp("music",.319f,.248f,-.243f,.236f,-9,8,3,0,"ffce50");break;
                case "coach":
                    Stamp("clasp",.01f,.168f,.007f,.651f,0,-3);
                    Stamp("duck",.005f,-.132f,-.075f,.533f,-4,-9);
                    pin(.354f,-.225f,.159f,12);pin(-.361f,.27f,.154f,-18);break;
                case "parade":
                    Stamp("king",0,.015f,.072f,.809f,7,-7);
                    Stamp("trophy",.21f,-.251f,-.296f,.402f,-14,9);pin(-.343f,.239f,.135f,-9);break;
                case "double":
                    Stamp("magnet",.018f,.049f,.103f,.767f,163,4);
                    Stamp("duck",-.211f,-.224f,-.16f,.427f,14,-15);
                    Stamp("frog",.216f,-.232f,-.196f,.388f,-8,8);
                    pin(.37f,.261f,.141f,-18);break;
                case "cushion":
                    Stamp("ui_pad",0,-.006f,0,.803f,-14,-6,13);
                    pin(-.331f,.256f,.134f,12);pin(.347f,-.239f,.166f,8);break;
                case "shower":
                    Stamp("bunny",.121f,.122f,.165f,.627f,-16,7);
                    Stamp("duck",-.207f,.021f,-.103f,.443f,10,-11);
                    Stamp("capsule",.252f,-.235f,-.29f,.364f,-21,-4);
                    Stamp("apple",-.065f,-.222f,-.352f,.396f,11,-11);
                    pin(-.336f,.266f,.179f,12);break;
                case "snackbag":
                    Stamp("bag",0,-.095f,.156f,.761f,-3,0);
                    Stamp("duck",-.053f,.157f,-.015f,.481f,4,-4);
                    Stamp("coin",.272f,-.217f,-.292f,.348f,-21,16);
                    pin(.306f,.239f,.174f,-15);break;
                case "grow":
                    Stamp("clasp",0,.011f,0,.765f,-7,-10);
                    pin(.322f,.251f,.221f,19);pin(-.338f,-.189f,.205f,-14);break;
                case "goldduck": Stamp("royalduck",0,0,0,.855f,-3,-8,7,2);break;
                case "buzz":Stamp("honeybee",.051f,.002f,0,.748f,-18,-10);pin(-.317f,.237f,.195f,13);break;
                case "pin":
                    Stamp("ui_map",.002f,-.01f,.136f,.795f,-9,-9);
                    Stamp("duck",-.189f,.145f,-.25f,.487f,9,-16);pin(.278f,-.317f,.183f,-4);break;
                case "check":Stamp("royalduck",-.017f,-.007f,.01f,.822f,7,-9);pin(.327f,.231f,.189f,-13);break;
                case "music":Stamp("headphones",.0f,-.022f,0,.805f,-8,-14);Stamp("music",.112f,-.078f,-.279f,.412f,3,0,0,0,"ffe87c");break;
                case "starball":Stamp("capsule",0,0,0,.842f,-19,-8,14);break;
                case "boop":Stamp("frog",0,-.061f,0,.725f,13,-9);pin(.247f,.261f,.239f,-14);break;
                default:
                    float tilt=id=="ticket"?-18:id=="ui_pad"||id=="ui_thread"?-14:id=="settings"?8:id=="bag"?6:id=="book"?-7:0;
                    Stamp(id,0,0,0,id=="ticket"?.823f:.854f,tilt,id=="coin"?-15:-8,id=="ui_thread"?17:7);
                    break;
            }
        }
        void Diorama(int zone)
        {
            void deco(string key,float x,float y,float span,float roll=0,string color=null,float z=.54f)
                => Stamp(key,x,y,z,span,roll,0,key=="ringplanet"?22:4,0,color);
            void plush(string key,float x,float y,float span,float roll,float yaw=0,float z=.015f)
                => Stamp(key,x,y,z,span,roll,yaw);
            switch(zone){
                case 0:
                    deco("rainbow",-.32f,.16f,.679f,15);
                    deco("cloudsign",.513f,.229f,.436f,6);
                    deco("cloudsign",-.486f,-.025f,.46f,7,"fff4e7");
                    plush("bunny",.048f,.006f,.819f,-10,-10);
                    plush("duck",-.413f,-.127f,.427f,10,-15,-.145f);
                    plush("frog",.454f,-.133f,.384f,-6,8,-.19f);break;
                case 1:
                    deco("candywheel",.524f,.162f,.412f,-35);
                    deco("candywheel",-.461f,.139f,.318f,13);
                    plush("pancakes",.013f,.055f,.735f,6,-6);
                    plush("cupcake",-.429f,-.12f,.469f,8,-15,-.176f);
                    plush("macaron",.405f,-.111f,.425f,-16,7,-.171f);break;
                case 2:
                    for(int j=0;j<4;j++)deco("bubble",-.569f+.344f*j,.192f+.09f*(j%2),.093f+j*.027f);
                    deco("reef",.487f,.229f,.319f,7,"ffe297");
                    plush("whale",-.052f,.072f,.805f,-9,-8);
                    plush("starfish",-.454f,-.11f,.44f,13,-12,-.148f);
                    plush("octo",.391f,-.105f,.468f,-7,8,-.169f);break;
                case 3:
                    for(int j=0;j<6;j++)deco("spruce",-.64f+j*.25f,.048f,.465f+(j%3)*.072f,5-j*3);
                    plush("stag",0,.033f,.785f,-7,7);
                    plush("mushroom",-.398f,-.106f,.446f,12,-9,-.138f);
                    plush("hedgie",.389f,-.114f,.459f,-12,6,-.168f);
                    deco("blossom",.529f,.243f,.149f,28,"ffa39a");break;
                case 4:
                    deco("ringplanet",-.414f,.21f,.454f,21);
                    deco("crescent",.451f,.231f,.291f,-20);
                    plush("cosmo",.003f,.034f,.796f,-8,8);
                    plush("spark",-.437f,-.112f,.46f,19,-9,-.18f);
                    plush("saucer",.428f,-.099f,.454f,-14,7,-.17f);break;
                default:
                    for(int j=-3;j<=3;j++)deco("pennant",j*.208f,.306f-.043f*Mathf.Cos(j),.239f,j*7,
                        new[]{"ffd359","56bfbd","fff8b5","e45a4e"}[Mathf.Abs(j)]);
                    plush("king",.005f,.037f,.78f,-3,-6);
                    plush("royalduck",-.415f,-.108f,.461f,8,-10,-.145f);
                    plush("popcorn",.415f,-.111f,.488f,-8,7,-.156f);break;
            }
            for(int j=0;j<6;j++){
                float x=-.714f+j*.281f;
                deco("cloudsign",x,-.285f-.035f*Mathf.Cos(j),.526f,0,"fff4da",-.482f);
            }
            deco("badge",-.338f,.207f,.131f,18,null,-.14f);
            deco("badge",.356f,.138f,.087f,-12,null,-.261f);
        }
        void BakeEmblems()
        {
            void atlas(string name,int w,int h,int columns,int rows,Action<int> compose)
            {
                var cg=Group(transform,"Badge lens",new V(100,0,-4)).gameObject.AddComponent<Camera>();
                cg.orthographic=true;cg.enabled=false;cg.allowHDR=false;cg.nearClipPlane=.01f;cg.farClipPlane=9;
                cg.clearFlags=CameraClearFlags.SolidColor;cg.backgroundColor=Color.clear;
                var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
                cg.targetTexture=rt;cg.aspect=w/(float)h;cg.orthographicSize=name=="Pins"?.55f:.5f;
                var sheet=new Texture2D(w*columns,h*rows,TextureFormat.RGBA32,false);
                var current=RenderTexture.active;
                for(int j=0;j<columns*rows;j++){
                    studio=Group(transform,"Studio",new V(100,0,0));
                    compose(j);cg.Render();RenderTexture.active=rt;
                    sheet.ReadPixels(new Rect(0,0,w,h),j%columns*w,(rows-1-j/columns)*h);
                    studio.gameObject.SetActive(false);Destroy(studio.gameObject);
                }
                sheet.Apply();RenderTexture.active=current;cg.targetTexture=null;
                RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(Path.Combine(snapshotPath,name+".png"),sheet.EncodeToPNG());
                Debug.Log("QA "+name+" rendered "+(columns*rows)+" designs");
                Destroy(sheet);Destroy(cg.gameObject);
            }
            atlas("Pins",256,256,Emblems.Across,Emblems.Down,i=>IconStage(Emblems.Keys[i]));
            atlas("Postcards",512,320,2,3,Diorama);
        }
    }
}
#endif
