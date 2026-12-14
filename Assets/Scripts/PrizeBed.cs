using UnityEngine;
using System.Collections.Generic;
using Rng=System.Random;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed class Prize
    {
        public int Id,Variant;
        public float Size,Floor,Squash,Wait,Flight,Phase,LastSpeed;
        public V P,Landing;
        public Quaternion Rest;
        public Rigidbody Rigid;
        public Collider Hull;
        public Transform Body,Shadow,Contact,Glint;
        public bool Held,Shower;
        public bool Inbound=>Wait>0||Flight>0;
        public float Radius=>Size*.445f;
        public bool Available=>!Held&&!Inbound&&P.y>-.35f&&P.y<3.52f;
        public bool Capsule=>Id==Catalog.Capsule;
        public string Label=>(Variant==1?"Sorbet ":Variant==2?"Gold ":"")+Catalog.Names[Id];
        public void Remove()
        {
            foreach(var obj in new[]{Body,Rigid.transform,Shadow,Contact,Glint})
                if(obj){obj.gameObject.SetActive(false);Object.Destroy(obj.gameObject);}
        }
    }

    // Unity's 3D solver runs at a fixed cadence in game time. The shop pauses the
    // entire pile, including falling prizes. The campaign tests step the same world.
    public sealed partial class PrizeBed
    {
        public readonly List<Prize> Toys=new List<Prize>();
        public readonly Transform Root;
        public float Flap,Thump;
        public const int Capacity=64;
        public const int PrizeLayer=8;
        const float Step=1f/60f;
        float carry,lighting;
        readonly Run run;
        readonly ToyArt art;
        readonly Rng rng;
        readonly PhysicsMaterial cloth,rubber;
        readonly Dictionary<Collider,Prize> colliders=new Dictionary<Collider,Prize>();
        public bool Still=>Toys.TrueForAll(t=>!t.Inbound);
        public int Live=>Toys.Count;
#if CLAW_QA
        public static bool Headless;
#endif
        int Offset=>run.room*Catalog.Slots;
        float Random(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
        static float SizeOf(int id)=>id==Catalog.Capsule?1.06f:Run.Size[Catalog.Rank(id)];
        public PrizeBed(Run state,ToyArt library,Transform parent,bool spill)
        {
            run=state;art=library;rng=new Rng(run.layoutSeed);
            Root=Group(parent,"Stuffed friends",V.zero);
            Physics.simulationMode=SimulationMode.Script;
            Physics.gravity=V.down*(run.room==4?10.9f:16.25f);
            Physics.bounceThreshold=1.25f;
            Physics.reuseCollisionCallbacks=true;
            cloth=new PhysicsMaterial("Plush"){staticFriction=.54f,dynamicFriction=.42f,
                bounciness=run.room==1?.46f:.238f,bounceCombine=PhysicsMaterialCombine.Maximum};
            rubber=new PhysicsMaterial("Capsule"){staticFriction=.26f,dynamicFriction=.19f,
                bounciness=.56f,bounceCombine=PhysicsMaterialCombine.Maximum};
            Walls();
            if(!spill && run.room==0 && run.drops==0 && run.layoutSeed==Run.InitialSeed && run.arrangement==null){
                var saved=Resources.Load<TextAsset>("Opening");
                if(saved){
                    run.arrangement=JsonUtility.FromJson<Run.Layout>(saved.text).slots;
                    run.savedRoom=0;
                }
            }
            if(spill||!Restore()) Populate(spill);
            Physics.SyncTransforms();
            foreach(var p in Toys) Draw(p,0,0);
            ContactShading();
        }
        void Walls()
        {
            void Block(V position,V size)
            {
                var box=Group(Root,"Cushion",position).gameObject.AddComponent<BoxCollider>();
                box.size=size;box.sharedMaterial=cloth;
            }
            // Three floor slabs around a real opening. Loose prizes can topple in.
            Block(new V(1.09f,-.40f,0),new V(9.14f,.80f,7.1f));
            Block(new V(-4.53f,-.40f,1.43f),new V(2.25f,.8f,3.81f));
            Block(new V(-4.53f,-.40f,-3.11f),new V(2.25f,.8f,1.31f));
            Block(new V(0,4.2f,-3.65f),new V(12,12,.59f));
            Block(new V(0,4.2f,3.13f),new V(12,12,.57f));
            for(int t=-1;t<=1;t+=2){
                Block(new V(t*5.75f,4.2f,0),new V(.64f,12,8));
                Block(Cabinet.Chute+new V(t*1.01f,-.65f,0),new V(.23f,2.54f,2.22f));
                Block(Cabinet.Chute+new V(0,-.65f,t*1.01f),new V(2.22f,2.54f,.23f));
            }
        }
        public void Snapshot()
        {
            if(Toys.Count!=Capacity)return;
            var saved=new Run.Slot[Capacity];
            for(int j=0;j<Toys.Count;j++){
                var p=Toys[j];
                var pos=p.Inbound?p.Landing+V.up*3.75f:p.P;
                var q=p.Inbound?p.Rest:p.Rigid.rotation;
                saved[j]=new Run.Slot{id=p.Id,color=p.Variant,x=pos.x,y=pos.y,z=pos.z,qx=q.x,qy=q.y,qz=q.z,qw=q.w};
            }
            run.arrangement=saved;run.savedRoom=run.room;
        }
        bool Restore()
        {
            var slots=run.arrangement;
            if(slots==null||slots.Length!=Capacity||run.savedRoom!=run.room)return false;
            foreach(var s in slots){
                float length=s.qx*s.qx+s.qy*s.qy+s.qz*s.qz+s.qw*s.qw;
                if(s.id<0||s.id>Catalog.Capsule||(s.id!=Catalog.Capsule&&Catalog.Zone(s.id)!=run.room)||
                    s.color<0||s.color>2||float.IsNaN(s.x+s.y+s.z+length)||Mathf.Abs(length-1)>.02f||
                    Mathf.Abs(s.x)>6||Mathf.Abs(s.z)>4||s.y< -2||s.y>10)return false;
            }
            foreach(var s in slots){
                var p=Add(s.id,s.color,new V(s.x,s.y,s.z));
                p.Rigid.rotation=new Quaternion(s.qx,s.qy,s.qz,s.qw);
            }
            if(run.room==0&&run.drops==0){
                First=Toys.FindLast(p=>p.Id==0);
                if(run.nudges==0)foreach(var p in Toys)p.Rigid.Sleep();
            }
            return true;
        }
        Prize Add(int id,int variant,V pos)
        {
            string model=Catalog.Models[id];
            float size=SizeOf(id);
            var q=Quaternion.Euler(Random(-8,13),pos.x*2.4f+Random(-23,23),Random(-18,18));
            var t=Group(Root,model+" filling",pos);
            t.rotation=q;t.localScale=V.one*size;t.gameObject.layer=PrizeLayer;
            Collider collider;
            if(id==Catalog.Capsule){
                var shell=t.gameObject.AddComponent<SphereCollider>();shell.radius=.428f;
                collider=shell;collider.sharedMaterial=rubber;
            }else{
                var mesh=t.gameObject.AddComponent<MeshCollider>();
                mesh.convex=true;mesh.sharedMesh=art.Hull(model);
                collider=mesh;collider.sharedMaterial=cloth;
            }
            var rb=t.gameObject.AddComponent<Rigidbody>();
            rb.mass=.57f+size*size*size*.39f;
            rb.linearDamping=.24f;rb.angularDamping=id==Catalog.Capsule?.83f:1.77f;
            rb.maxAngularVelocity=11;rb.maxDepenetrationVelocity=3.9f;
            rb.solverIterations=8;rb.solverVelocityIterations=2;
            rb.sleepThreshold=.028f;
            var bounds=art.Bounds(model);
            rb.centerOfMass=(bounds.center+V.down*(bounds.size.y*(id==Catalog.Capsule?.06f:.205f)))*size;
            var p=new Prize{Id=id,Variant=variant,Size=size,Floor=-bounds.min.y*size*.96f,
                P=pos,Phase=Random(0,6.28f),Rest=q,Rigid=rb,Hull=collider};
            colliders.Add(collider,p);
            p.Body=art.Part(Root,model,pos,V.one*size,null,-1,
                p.Capsule?new[]{"ff6655","ffc042","7c96fb"}[rng.Next(3)]:Catalog.Paint(id,variant),
                Catalog.Trim(id,variant),variant==2);
            p.Shadow=art.Decal(Root,V.zero,new Vector2(1.82f,1.57f)*size,Hex("173445",.49f));
            p.Contact=art.Decal(Root,V.zero,new Vector2(1.13f,.91f)*size,Hex("0b4038",.66f));
            if(variant>0)AddGlint(p);
            Toys.Add(p);
            return p;
        }
        void AddGlint(Prize p)=>p.Glint=art.Decal(Root,p.P,Vector2.one*.24f,Hex(p.Variant==2?"ffed83":"fffbef"),4,false);
        public void Delete(Prize p){colliders.Remove(p.Hull);Toys.Remove(p);p.Remove();}
        public void Dispose(){
            Root.gameObject.SetActive(false);Object.Destroy(Root.gameObject);
            Object.Destroy(cloth);Object.Destroy(rubber);
        }
        public static float Separation(V a,V b)=>Mathf.Sqrt((a.x-b.x)*(a.x-b.x)+(a.z-b.z)*(a.z-b.z));
        public static V Limit(V p,float radius)
        {
            p.x=Mathf.Clamp(p.x,-5.40f+radius,5.40f-radius);
            p.z=Mathf.Clamp(p.z,-3.27f+radius,2.80f-radius);
            float x=Cabinet.Chute.x+1.09f+radius,z=Cabinet.Chute.z+1.11f+radius;
            if(p.x<x&&p.z<z){
                if(x-p.x<z-p.z)p.x=x;else p.z=z;
            }
            return p;
        }
        public float Distance(Prize toy,V aim)
        {
            float radius=.238f*toy.Size+.315f*run.VisualSpan;
            return Separation(toy.P,aim)/radius;
        }
        public Prize At(Ray r)
        {
            if(Physics.Raycast(r,out var hit,100f,1<<PrizeLayer) && colliders.TryGetValue(hit.collider,out var p) && p.Available)
                return p;
            return null;
        }
        public Prize Nearest(V aim,Prize exclude=null,bool magnetic=false)
        {
            if(!magnetic){
                var top=At(new Ray(new V(aim.x,9,aim.z),V.down));
                if(top!=null&&top!=exclude&&Distance(top,aim)<1.08f)return top;
            }
            float best=magnetic?3.7f:1f;Prize chosen=null;
            foreach(var toy in Toys){
                if(toy==exclude||!toy.Available)continue;
                if(magnetic&&(!run.CanFit(toy.Id)||toy.Size>run.VisualSpan*.98f))continue;
                float d=magnetic?(toy.P-aim).magnitude:Distance(toy,aim);
                if(d>=best)continue;
                var above=At(new Ray(new V(toy.P.x,9,toy.P.z),V.down));
                if(above!=null&&above!=toy&&above!=exclude&&above.P.y>toy.P.y)continue;
                best=d;chosen=toy;
            }
            return chosen;
        }
        public void Scatter(V from,float power)
        {
            foreach(var p in Toys){
                if(!p.Available)continue;
                var delta=p.P-from;float d=delta.magnitude;
                if(d>power+1.29f)continue;
                float s=(1-d/(power+1.29f))*power;
                delta.y=0;
                p.Rigid.AddForce((delta.normalized*1.83f+V.up*1.95f)*s,ForceMode.VelocityChange);
                p.Rigid.AddTorque(new V(Random(-1,1),Random(-1,1),Random(-1,1))*s*2,ForceMode.VelocityChange);
            }
        }
        public void Nudge(Prize p,V at)
        {
            V dir=p.P-at;dir.y=0;
            if(dir.sqrMagnitude<.04f)dir=new V(Random(-1,1)-p.P.x*.25f,0,Random(-1,1)-p.P.z*.41f);
            dir.Normalize();
            Scatter(p.P,1.15f);
            p.Rigid.AddForce(dir*4.34f+V.up*2.7f,ForceMode.VelocityChange);
            p.Rigid.AddTorque(V.Cross(V.up,dir)*5.8f,ForceMode.VelocityChange);
            p.Squash=1;
        }
        public void Hold(Prize p)
        {
            p.Held=true;
            p.Rigid.isKinematic=true;
            p.Rest=p.Rigid.rotation;
        }
        public void Release(Prize p,V at,V velocity)
        {
            p.P=Limit(at,p.Radius);
            p.P.y=Mathf.Max(.2f,at.y);
            p.Rigid.position=p.P;p.Rigid.isKinematic=false;
            p.Rigid.linearVelocity=velocity;
            p.Rigid.angularVelocity=new V(Random(-4,4),Random(-2,2),Random(-5,5));
            p.Held=false;
        }
        // A short burst of motion when a star rush starts. Each
        // cabinet moves its existing stack in its own way. Gravity, the walls
        // and the other toys handle the landing, including accidental wins.
        public static readonly string[] RushNames={
            "Cotton swirl","Popcorn pop","High tide","Leaf flurry","Moon hop","Parade confetti"
        };
        public void StartRush()
        {
            Replace(6);
            foreach(var p in Toys)
            {
                if(!p.Available)continue;
                V flat=new V(p.P.x,0,p.P.z),side=V.Cross(V.up,flat.normalized);
                float spring=Mathf.Clamp(1.33f/p.Size,.72f,1.17f);
                V velocity;
                switch(run.room){
                    case 0: velocity=side*1.66f+V.up*Random(1.64f,3.35f);break;
                    case 1: velocity=new V(Random(-.7f,.7f),Random(2.03f,5.22f),Random(-.84f,.84f));break;
                    case 2: velocity=new V(-1.66f,2.68f+.92f*Mathf.Sin(flat.x*1.27f),-.58f);break;
                    case 3: velocity=side*.63f-flat.normalized*1.21f+V.up*Random(1.62f,3.16f);break;
                    case 4: velocity=side*.39f+V.up*Random(3.02f,4.53f);break;
                    default:velocity=flat.normalized*1.38f+V.up*Random(2.61f,4.98f);break;
                }
                p.Rigid.AddForce(velocity*spring,ForceMode.VelocityChange);
                p.Rigid.AddTorque(new V(Random(-1.3f,1.3f),Random(-2.2f,2.2f),Random(-1.6f,1.6f))*spring,
                    ForceMode.VelocityChange);
            }
        }
        public void Tick(float dt,float clock,bool calm)
        {
            Flap=Mathf.MoveTowards(Flap,0,dt*3.2f);
            Thump=0;
            foreach(var p in Toys){
                if(!p.Inbound)continue;
                if(p.Wait>0){
                    p.Wait=Mathf.Max(0,p.Wait-dt);
                    if(p.Wait>0)continue;
                    Visible(p,true);
                    if(p.Shower){
                        p.P=p.Landing+V.up*(4.51f+p.Radius);
                        p.Rigid.position=p.P;
                        p.Hull.enabled=true;p.Rigid.isKinematic=false;
                        p.Rigid.linearVelocity=V.down*1.5f;
                        p.Rigid.angularVelocity=new V(Random(-1,1),Random(-.65f,.65f),Random(-1.5f,1.5f));
                        continue;
                    }
                }
                // The feed lifts the toy through the hatch, then releases its body
                // into the same solver as the settled stack.
                float u=Mathf.Clamp01(1-p.Flight/.48f);
                p.P=V.Lerp(Cabinet.Feed,p.Landing+V.up*3.89f,u);
                p.P.y+=Mathf.Sin(u*Mathf.PI)*1.08f;
                Flap=1;
                p.Flight=Mathf.Max(0,p.Flight-dt);
                if(p.Flight==0){
                    p.Rigid.position=p.P;
                    p.Hull.enabled=true;
                    p.Rigid.isKinematic=false;
                    V slide=(p.Landing-Cabinet.Feed);slide.y=0;
                    p.Rigid.linearVelocity=slide*.24f+V.down*1.87f;
                    p.Rigid.angularVelocity=new V(Random(-1.2f,1.8f),Random(-.8f,.8f),Random(-2.5f,2.5f));
                }
            }
            carry+=dt;
            while(carry+1e-6f>=Step){Physics.Simulate(Step);carry-=Step;}
            foreach(var p in Toys){
                if(p.Held||p.Wait>0)continue;
                if(!p.Inbound){
                    p.P=p.Rigid.position;
                    if((Mathf.Abs(p.P.x)>5.94f||Mathf.Abs(p.P.z)>3.93f||p.P.y>7||
                        (p.P.y<-.31f&&Separation(p.P,Cabinet.Chute)>1.4f))){
                        // A pinched toy crossing a boundary goes back through the return.
                        Return(p);
                        continue;
                    }
                    float speed=p.Rigid.linearVelocity.y;
                    float hit=speed-p.LastSpeed;
                    if(hit>2.1f){
                        p.Squash=Mathf.Clamp01(hit*.11f);
                        Thump=Mathf.Max(Thump,p.Squash);
                    }
                    p.LastSpeed=speed;
                }
                p.Squash=Mathf.MoveTowards(p.Squash,0,dt*5.1f);
#if CLAW_QA
                if(Headless)continue;
#endif
                Draw(p,clock,calm?0:1);
            }
#if CLAW_QA
            if(Headless)return;
#endif
            lighting-=dt;
            if(lighting<=0){lighting=.09f;ContactShading();}
        }

        public void Draw(Prize p,float time,float life,float squeeze=0,float tilt=0,float scale=1,float spin=0)
        {
            float bob=Mathf.Sin(time*2.27f+p.Phase)*life;
            float h=p.P.y-p.Floor;
            float squash=p.Squash*.215f*life-squeeze*.095f;
            float shrink=p.Inbound?Mathf.Lerp(1,.18f,Mathf.SmoothStep(0,1,(p.Flight-.092f)/.388f)):1;
            float s=p.Size*scale*shrink;
            p.Body.localScale=new V(s*(1+squash*.58f),s*(1-squash+bob*.008f),s*(1+squash*.42f));
            p.Body.position=p.P+V.down*(p.Floor*squash*.47f);
            var rot=p.Rigid.rotation;
            if(p.Held){
                // A successful lift straightens a plush in the pads.
                rot=Quaternion.Slerp(p.Rest,Quaternion.Euler(6,-6,0),Mathf.Clamp01(squeeze*.93f));
                rot=Quaternion.Euler(spin,0,tilt)*rot;
                p.Rigid.MovePosition(p.P);
                p.Rigid.MoveRotation(rot);
            }else if(p.Inbound)rot=Quaternion.Euler(0,0,p.Flight*499*life)*p.Rest;
            p.Body.rotation=Quaternion.Euler(0,0,bob*.72f)*rot;
            V where=p.P;where.y=.017f;
            p.Shadow.localPosition=where+new V(.083f,0,.06f);
            float blur=Mathf.Clamp01(h/3);
            p.Shadow.localScale=new V(1.77f,1.53f,1)*s*(1+blur*.44f);
            art.Set(p.Shadow,Tint,Hex("153947",Mathf.Lerp(.50f,.09f,blur)));
            p.Contact.localPosition=where+V.up*.006f;
            p.Contact.localScale=new V(1.22f,1f,1)*s*Mathf.Clamp01(1-h*2.4f);
            if(p.Glint){
                p.Glint.position=p.P+new V(.269f,.37f,-.4f)*s;
                p.Glint.localScale=V.one*(p.Wait>0?0:s*(.15f+.109f*Mathf.Sin(time*4+p.Phase)));
                p.Glint.localEulerAngles=new V(17,0,time*40);
            }
        }

        readonly float[] distance=new float[4];
        readonly Vector4[] neighbors=new Vector4[4];
        // Local ambient shadows follow the nearest pieces even on WebGL, where
        // rendering 64 separate dynamic shadow casters is expensive.
        void ContactShading()
        {
            foreach(var p in Toys){
                if(p.Wait>0)continue;
                for(int i=0;i<4;i++){distance[i]=2f;neighbors[i]=Vector4.zero;}
                foreach(var n in Toys){
                    if(n==p||n.Inbound)continue;
                    float sum=p.Radius+n.Radius;
                    float d=(n.P-p.P).sqrMagnitude/(sum*sum);
                    if(d>=distance[3])continue;
                    int k=3;
                    while(k>0&&d<distance[k-1]){
                        neighbors[k]=neighbors[k-1];distance[k]=distance[k-1];k--;
                    }
                    neighbors[k]=new Vector4(n.P.x,n.P.y,n.P.z,n.Radius);
                    distance[k]=d;
                }
                art.Contact(p.Body,neighbors);
            }
        }
    }
}
