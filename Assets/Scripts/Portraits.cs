#if CLAW_QA && UNITY_STANDALONE
using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;

namespace PlushPanic
{
    public partial class Arcade
    {
        void BakePortraits()
        {
            var root=ToyArt.Group(transform,"Portrait table",new V(100,10,0));
            var lens=ToyArt.Group(root,"Lens",new V(0,0,-4)).gameObject.AddComponent<Camera>();
            lens.enabled=false;
            lens.orthographic=true;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=Color.clear;
            lens.allowHDR=false;
            lens.nearClipPlane=.1f; lens.farClipPlane=10;
            const int w=96,cols=Catalog.Columns;
            int rows=Catalog.Rows, total=Catalog.Models.Length;
            Check(Catalog.Count==300,"expected 300 toys");
            var names=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<Catalog.Count;i++){
                string model=Catalog.Models[i];
                Check(names.Add(Catalog.Names[i]),"duplicate "+model);
                Check(art.HasModel(model)&&art.Hull(model).vertexCount>=4,"no collision geometry for "+model);
            }
            var image=new Texture2D(cols*w,rows*w,TextureFormat.RGBA32,false);
            image.SetPixels32(new Color32[cols*rows*w*w]);
            var rt=RenderTexture.GetTemporary(w,w,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=rt;
            lens.aspect=1;
            for(int a=0;a<total+2*Catalog.Count;a++)
            {
                int variant=a<total?0:1+(a-total)/Catalog.Count;
                int id=a<total?a:(a-total)%Catalog.Count;
                string key=Catalog.Models[id];
                var obj=art.Part(root,key,V.zero,V.one,null,-1,Catalog.Paint(id,variant),Catalog.Trim(id,variant),variant==2);
                var bounds=art.Bounds(key);
                var turn=key=="ticket"?-21:key=="bag"?-5:key=="coin"?11:key=="magnet"?18:0;
                obj.localRotation=Quaternion.Euler(key=="bag"?8:4,id<Catalog.Count?-10:0,turn);
                obj.localPosition=-(obj.localRotation*bounds.center);
                lens.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.y)*.541f;
                if(key=="ticket")lens.orthographicSize=.546f;
                if(key=="magnet")lens.orthographicSize=.53f;
                lens.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,w,w),(a%cols)*w,(rows-1-a/cols)*w);
                obj.gameObject.SetActive(false);
            }
            image.Apply();
            int stride=image.width;
            var atlas=image.GetPixels32();
            var editions=new System.Collections.Generic.HashSet<ulong>();
            for(int i=0;i<Catalog.Count;i++)for(int v=0;v<3;v++){
                int a=Catalog.Portrait(i,v);
                int left=a%cols*w, bottom=(rows-1-a/cols)*w;
                int filled=0;
                ulong code=0;
                for(int y=0;y<w;y++)for(int x=0;x<w;x++){
                    var px=atlas[(bottom+y)*stride+left+x];
                    if(px.a<128)continue;
                    filled++;
                    code=unchecked(1099511628211UL*code+px.r+256UL*px.g+65536UL*px.b);
                }
                Check(filled>550,"blank "+Catalog.Names[i]);
                if(!editions.Add(code))Debug.Log("QA repeated "+i+" "+v+" "+code+" px "+filled);
            }
            Debug.Log("QA "+editions.Count+" distinct portraits / "+names.Count+" distinct named collider meshes");
            Check(editions.Count==900,"All stamps different");
            File.WriteAllBytes(Path.Combine(snapshotPath,"Charms.png"),image.EncodeToPNG());
            lens.targetTexture=null;RenderTexture.active=null;
            RenderTexture.ReleaseTemporary(rt);
            Destroy(image);
            // App icon rendered from the same clay and fleece shaders as the cabinet.
            art.Part(root,"casecube",new V(0,.1f,1.2f),new V(3,3,.32f),"66cfc2");
            for(int i=-3;i<=3;i++)art.Part(root,"casecube",new V(.29f*i,.1f,1f),new V(.131f,3,.056f),"8cdec3");
            art.Part(root,"capy",new V(0,-.068f,-.02f),V.one).localRotation=Quaternion.Euler(4,-9,-6);
            art.Part(root,"badge",new V(-.351f,.331f,.21f),V.one*.21f).localRotation=Quaternion.Euler(0,0,15);
            art.Part(root,"badge",new V(.381f,.27f,.26f),V.one*.14f);
            lens.orthographicSize=.58f;
            var appIcon=RenderTexture.GetTemporary(1024,1024,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            lens.targetTexture=appIcon;lens.Render();RenderTexture.active=appIcon;
            var icon=new Texture2D(1024,1024,TextureFormat.RGB24,false);
            icon.ReadPixels(new Rect(0,0,1024,1024),0,0);icon.Apply();
            File.WriteAllBytes(Path.Combine(snapshotPath,"CabinetIcon.png"),icon.EncodeToPNG());
            lens.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(appIcon);
            Destroy(icon);
            Destroy(root.gameObject);
        }
    }
}
#endif
