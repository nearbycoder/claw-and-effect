using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace PlushPanic
{
    public sealed class Charms
    {
        sealed class Piece
        {
            public Transform Body;
            public V Velocity,Spin;
            public float Remaining,Life,Size;
            public int Bounces;
            public bool Star;
        }
        readonly List<Piece> all=new List<Piece>();
        readonly Transform root;
        readonly ToyArt art;
        static readonly string[] colors={"fff5ab","ffebbc","fff7db","ff7366","9bf7da","feba45"};
        public Charms(ToyArt art,Transform parent){
            this.art=art;root=ToyArt.Group(parent,"Prize effects",V.zero);
        }
        public void Clear(){
            foreach(var p in all)Object.Destroy(p.Body.gameObject);
            all.Clear();
        }
        public void Burst(V origin,int count,bool coins)
        {
            for(int i=0;i<count;i++){
                bool star=i%3==0;
                var t=star?art.Decal(root,origin,Vector2.one,ToyArt.Hex(colors[i%colors.Length]),4,false):
                    art.Part(root,coins&&i%4==1?"coin":"casecube",origin,V.one,colors[i%colors.Length]);
                float life=Random.Range(.49f,1.27f);
                var vel=Random.insideUnitSphere*(coins?3.2f:1.76f);
                vel.y=Mathf.Abs(vel.y)+Random.Range(2.1f,4.39f);
                all.Add(new Piece{Body=t,Velocity=vel,Spin=Random.insideUnitSphere*600,
                    Remaining=life,Life=life,Size=star?.27f:i%4==1?.226f:.093f,Star=star});
            }
        }
        public void Toss(string model,V point,float size)
        {
            var go=art.Part(root,model,point,V.one*size);
            all.Add(new Piece{Body=go,Velocity=new V(Random.value<.5f?-2.71f:2.71f,3.5f,-.45f),
                Spin=new V(64,-116,427),Remaining=1.65f,Life=1.65f,Bounces=2,Size=size});
        }
        public void Update(float dt,Quaternion camera)
        {
            for(int i=all.Count-1;i>=0;i--){
                var p=all[i];
                p.Remaining-=dt;
                if(p.Remaining<0){
                    Object.Destroy(p.Body.gameObject);all.RemoveAt(i);continue;
                }
                p.Velocity.y-=dt*(p.Star?10:14);
                p.Body.position+=p.Velocity*dt;
                if(p.Bounces>0 && p.Body.position.y<p.Size*.4f && p.Velocity.y<0){
                    p.Velocity.y*=-.52f;p.Bounces--;
                }
                float size=Mathf.Min(1,p.Remaining*3.6f)*p.Size;
                p.Body.localScale=p.Body.name=="casecube"?new V(.61f,1.64f,.29f)*size:V.one*size;
                if(p.Star)p.Body.rotation=camera*Quaternion.Euler(0,0,p.Remaining*122);
                else p.Body.Rotate(p.Spin*dt);
            }
        }
    }
}
