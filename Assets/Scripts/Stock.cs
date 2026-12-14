using UnityEngine;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class PrizeBed
    {
        int Active(int id)
        {
            int count=0;
            foreach(var p in Toys)if(p.Id==id&&!p.Held)count++;
            return count;
        }
        int OfSize(int rank)
        {
            int count=0;
            foreach(var p in Toys)if(!p.Capsule&&Catalog.Rank(p.Id)==rank)count++;
            return count;
        }
        int PickRank(int rank)
        {
            int start=rng.Next(Catalog.Slots),best=-1,bestCost=int.MaxValue;
            for(int j=0;j<Catalog.Slots;j++)
            {
                int id=Offset+(j+start)%Catalog.Slots;
                if(Catalog.Rank(id)!=rank)continue;
                int cost=Active(id)*12+(run.counts[id]>0?3:0);
                if(cost<bestCost){bestCost=cost;best=id;}
            }
            return best;
        }
        int Choose(bool filling=false)
        {
            int star=Catalog.Star(run.room);
            if(!filling&&run.wish>=Offset&&run.wish<Offset+Catalog.Slots&&run.CanFit(run.wish)){
                int requested=run.wish;run.wish=-1;
                return requested;
            }
            if(run.taskId>=Offset&&run.taskId<Offset+Catalog.Slots&&Active(run.taskId)==0)return run.taskId;
            if(run.Highest==5&&run.counts[star]==0&&Active(star)==0)return star;
            if(Active(Catalog.Capsule)<(run.rush>0?5:3)&&rng.NextDouble()<.31)return Catalog.Capsule;
            // Keep a wide range of sizes in view. A few giants make a mountain,
            // but an unlimited supply of giants would bury every small prize.
            int k=rng.Next(100);
            int rank=k<25?0:k<50?1:k<71?2:k<88?3:k<97?4:5;
            if(!filling){
                if(rng.NextDouble()<.63)rank=run.Highest;
                else rank=rng.Next(run.Highest+1);
                if(run.rush>0&&rng.NextDouble()<.22)rank=0;
            }
            if(rank==5&&OfSize(5)>=(run.Highest==5?4:2))rank=4;
            if(rank==4&&OfSize(4)>=(run.Highest>=4?7:5))rank=3;
            if(rank==3&&OfSize(3)>=14)rank=2;
            if(rank==2&&OfSize(2)>=20)rank=1;
            return PickRank(rank);
        }
        int ColorOf(int id)
        {
            if(id==Catalog.Capsule||run.counts[id]==0)return 0;
            int variant=run.RollColor(rng);
            return run.rush>0&&variant==0&&rng.NextDouble()<.5?1:variant;
        }
        V RandomSpot(float radius)=>Limit(new V(Random(-5.23f,5.23f),0,Random(-3.16f,2.68f)),radius);
        V FindSpot(Prize skip,float radius)
        {
            var best=V.zero;
            float clearance=-50;
            for(int i=0;i<32;i++)
            {
                var q=RandomSpot(radius);
                float closest=100;
                foreach(var p in Toys){
                    if(p==skip||p.Held)continue;
                    var point=p.Inbound?p.Landing:p.P;
                    float gap=Separation(q,point)-p.Radius-radius;
                    closest=Mathf.Min(closest,gap-(p.Inbound?1.25f:.44f*point.y));
                }
                if(closest>clearance){clearance=closest;best=q;}
            }
            return best;
        }
        void Populate(bool spill)
        {
            bool intro=run.room==0&&run.drops==0&&!spill;
            // Settle two loose layers. Leave the signature plushies near the top.
            int[] anchors={Offset+5,Offset+4,Offset+3,Offset+2,Offset+1,Offset};
            var positions=new[]{new V(3.93f,0,1.19f),new V(1.33f,0,.82f),new V(-2.43f,0,-1.26f),
                new V(2.35f,0,-1.3f),new V(-3.29f,0,1.8f),new V(0,0,-.46f)};
            for(int i=0;i<Capacity;i++){
                int signature=i-(Capacity-6);
                int id=signature<0?Choose(true):anchors[signature];
                V pos=signature<0?FindSpot(null,SizeOf(id)*.43f):positions[signature];
                pos.y=signature>=0?4.18f:1.03f+2.08f*(i/26)+Random(0,.35f);
                var p=Add(id,ColorOf(id),pos);
                if(signature>=0){
                    p.Rest=Quaternion.Euler(6,signature==0?11:0,signature==3?-14:0);
                    p.Rigid.rotation=p.Rest;
                }
                if(spill){
                    p.Wait=.024f*i+.01f;p.Shower=true;
                    p.Landing=pos;p.Landing.y=0;
                    p.Hull.enabled=false;p.Rigid.isKinematic=true;
                    Visible(p,false);
                }else if(i==25||i==Capacity-7){
                    Settle(63);
                }
            }
            if(!spill){
                Settle(127);
                if(intro){
                    var duck=Toys[Capacity-1];
                    // Centre the first grab on a real, fully settled duck.
                    if(Nearest(duck.P)!=duck){
                        duck.Rigid.position=new V(0,4.1f,-.37f);
                        duck.Rigid.rotation=Quaternion.Euler(5,-6,0);
                        Settle(96);
                    }
                    First=duck;
                }
            }
        }
        public Prize First {get;private set;}
        void Settle(int steps)
        {
            Physics.SyncTransforms();
            for(int j=0;j<steps;j++){
                Physics.Simulate(Step);
                if(j%17!=16 && j<steps-1)continue;
                foreach(var p in Toys){
                    p.P=p.Rigid.position;
                    if(p.P.y<-.25f || Mathf.Abs(p.P.x)>5.9f||Mathf.Abs(p.P.z)>3.7f){
                        p.P=RandomSpot(p.Radius)+V.up*3.77f;
                        p.Rigid.position=p.P;p.Rigid.linearVelocity=V.zero;
                    }
                }
            }
        }
        void Visible(Prize p,bool show)
        {
            p.Body.gameObject.SetActive(show);p.Shadow.gameObject.SetActive(show);
            p.Contact.gameObject.SetActive(show);if(p.Glint)p.Glint.gameObject.SetActive(show);
        }
        public void Return(Prize p,float delay=.03f)
        {
            p.Wait=delay;p.Flight=.48f;p.Shower=false;
            p.Landing=FindSpot(p,p.Radius);p.P=Cabinet.Feed;
            p.Hull.enabled=false;p.Rigid.isKinematic=true;
            p.LastSpeed=0;
            Visible(p,false);
        }
        public void Refill(bool animate)
        {
            int count=0;
            foreach(var p in Toys)if(p.Inbound&&!p.Shower)count++;
            while(Toys.Count<Capacity){
                int id=Choose();
                var p=Add(id,ColorOf(id),Cabinet.Feed);
                if(animate)Return(p,.016f+.129f*count++);
                else p.Rigid.position=RandomSpot(p.Radius)+V.up*3.61f;
            }
        }
        public void Replace(int count)
        {
            for(int i=0;i<count;i++){
                Prize discard=null;
                int best=-1;
                foreach(var p in Toys){
                    if(!p.Available||p.Capsule||p.Variant!=0||p.Id==run.taskId||p.Id==run.wish||
                        p.Id==Catalog.Star(run.room))continue;
                    int weight=Active(p.Id)*2+(run.counts[p.Id]>0?3:0)+rng.Next(3);
                    if(weight>best){discard=p;best=weight;}
                }
                if(discard==null)break;
                Delete(discard);
            }
            Refill(true);
        }
        public Prize FindVisible(int id)
        {
            foreach(var p in Toys)if(p.Available&&p.Id==id&&Nearest(p.P)==p)return p;
            return null;
        }
        public bool CanRing=>Toys.Exists(p=>p.Available&&!p.Capsule&&p.Variant==0&&run.CanFit(p.Id));
        public int Ring()
        {
            var pool=Toys.FindAll(p=>p.Available&&!p.Capsule&&p.Variant==0&&run.CanFit(p.Id)&&Nearest(p.P)==p);
            int count=Mathf.Min(3,pool.Count);
            for(int i=0;i<count;i++){
                int idx=rng.Next(pool.Count);
                var p=pool[idx];pool.RemoveAt(idx);p.Variant=i==0?2:1;
                art.Set(p.Body,Paint,Hex(Catalog.Paint(p.Id,p.Variant)));
                art.Set(p.Body,Trim,Hex(Catalog.Trim(p.Id,p.Variant)));
                if(p.Variant==2)art.Set(p.Body,Gold,1);
                AddGlint(p);
                p.Rigid.AddForce(V.up*3.77f,ForceMode.VelocityChange);
            }
            return count;
        }
    }
}
