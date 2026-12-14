using UnityEngine;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;
namespace PlushPanic
{
    // Offstage, on its own lens. A collector can turn the actual prize over,
    // including its back and bottom, without disturbing the cabinet.
    public partial class Arcade
    {
        Camera portrait;
        Transform model;
        RenderTexture photo;
        Vector3 center;
        float yaw,pitch,turnTime;
        int viewing=-1;
        public Texture Preview(int id,int variant)
        {
            if(!portrait){
                portrait=Group(transform,"Album lens",new V(100,0,-3)).gameObject.AddComponent<Camera>();
                portrait.enabled=false;portrait.orthographic=true;
                portrait.clearFlags=CameraClearFlags.SolidColor;portrait.backgroundColor=Color.clear;
                portrait.nearClipPlane=.01f;portrait.farClipPlane=8;
                portrait.allowHDR=false;portrait.aspect=1;
            }
            if(!photo){
                photo=new RenderTexture(512,512,24,RenderTextureFormat.ARGB32){antiAliasing=4};
                portrait.targetTexture=photo;
            }
            if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);}
            if(viewing!=id){yaw=-12;pitch=7;turnTime=0;viewing=id;}
            string key=Catalog.Models[id];
            model=art.Part(transform,key,V.zero,V.one,null,-1,Catalog.Paint(id,variant),Catalog.Trim(id,variant),variant==2);
            var bounds=art.Bounds(key);
            portrait.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)*.62f;
            center=bounds.center;
            Spin(0);
            return photo;
        }
        void Spin(float dt)
        {
            if(!model)return;
            if(owner==-7&&!State.steady)turnTime+=dt;
            float sway=State.steady?0:Mathf.Sin(turnTime*1.47f)*13;
            model.rotation=Quaternion.Euler(pitch,yaw+sway,0);
            model.position=new V(100,0,0)-model.rotation*center;
            portrait.Render();
        }
        void CloseModel()
        {
            if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);model=null;}
            if(photo){portrait.targetTexture=null;photo.Release();Destroy(photo);photo=null;}
            viewing=-1;
        }
        public bool IsExposed(int id)=>bed.FindVisible(id)!=null;
        public void Request(int id)
        {
            if(!State.CanFit(id)||Catalog.Zone(id)!=CurrentRoom)return;
            var found=bed.FindVisible(id);
            if(found==null){
                State.wish=id;
                Notify(Catalog.Names[id]+"  •  Next refill",2.98f);
            }else{
                goal=found.P;goal.y=0;hovered=found;
                State.wish=-1;
                Notify("Aiming at "+found.Label);
            }
            Open(Panel.None);Save();
        }
    }
}
