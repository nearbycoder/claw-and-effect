using UnityEngine;
using V = UnityEngine.Vector3;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed class ClawRig
    {
        readonly Transform root, crown, cord;
        readonly Transform[] fingers=new Transform[3];
        readonly Transform armature;
        readonly Rigidbody[] tips=new Rigidbody[3];
        readonly CapsuleCollider[] pads=new CapsuleCollider[3];
        readonly ToyArt art;
        public V Point=>root.position;
        public ClawRig(ToyArt art,Transform parent)
        {
            this.art=art;
            root=Group(parent,"Star grabber",V.zero);
            armature=Group(root,"Spring",V.zero);
            crown=art.Part(armature,"rig_crown",new V(0,.84f,0),V.one);
            cord=art.Part(parent,"rig_stem",V.zero,V.one);
            for(int i=0;i<3;i++){
                Transform pivot=Group(armature,"Knuckle "+i,V.zero);
                pivot.localEulerAngles=new V(0,-90+i*120,0);
                fingers[i]=art.Part(pivot,"rig_toe",new V(.228f,.706f,0),V.one);
                var t=Group(parent,"Rubber pad "+i,V.zero);
                tips[i]=t.gameObject.AddComponent<Rigidbody>();tips[i].isKinematic=true;
                pads[i]=t.gameObject.AddComponent<CapsuleCollider>();
                pads[i].enabled=false;
            }
        }
        public void Dye(string paint,string trim,bool gilt=false)
        {
            if(gilt){paint="ffbd29";trim="ffc339";}
            art.Set(crown,Paint,Hex(paint));art.Set(crown,Trim,Hex(trim));
            art.Set(crown,Tint,Hex(gilt?"ffdc81":"ffffff"));art.Set(crown,Gold,gilt?1f:0f);
            foreach(Transform t in fingers){
                art.Set(t,Paint,Hex(paint));art.Set(t,Tint,Hex(gilt?"ffe29b":"ffffff"));
                art.Set(t,Gold,gilt?1f:0f);
            }
        }
        public void Touch(bool active)
        {
            for(int i=0;i<3;i++){
                if(!active){pads[i].enabled=false;continue;}
                var a=fingers[i].TransformPoint(.257f,-.696f,0);
                var b=fingers[i].TransformPoint(.313f,-.325f,0);
                var place=(a+b)*.5f;
                var rot=Quaternion.FromToRotation(V.up,b-a);
                if(!pads[i].enabled){
                    pads[i].radius=root.localScale.x*.079f;
                    pads[i].height=(a-b).magnitude+pads[i].radius*2;
                    tips[i].position=place;tips[i].rotation=rot;pads[i].enabled=true;
                }else{
                    tips[i].MovePosition(place);tips[i].MoveRotation(rot);
                }
            }
        }
        public void Pose(V point,float size,float spread,float sway,float swing,float rotation)
        {
            root.position=point;
            root.localScale=V.one*size;
            armature.localRotation=Quaternion.Euler(swing,rotation,sway);
            // Pull all three finger ends inward together; a fully open grabber spans 1.5 units.
            foreach(var finger in fingers) finger.localRotation=Quaternion.Euler(0,0,spread);
            cord.position=armature.TransformPoint(0,1.115f,0);
            SetCeiling(20.7f);
        }
        public void SetCeiling(float height)
        {
            float size=root.localScale.x;
            cord.localScale=new V(size,Mathf.Max(.2f,height-cord.position.y),size);
        }
    }
}
