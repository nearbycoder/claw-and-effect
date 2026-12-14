#if CLAW_QA && UNITY_STANDALONE
using System;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
namespace PlushPanic
{
    public partial class Arcade
    {
        int Seen(Prize p)
        {
            if(p==null)return 0;
            int score=0;
            var lens=cam.Lens;
            for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){
                V point=p.P+(lens.transform.right*x+lens.transform.up*y)*p.Radius*.47f;
                if(bed.At(lens.ScreenPointToRay(Project(point)))==p)score++;
            }
            return score;
        }
        bool Facing(Prize p)
        {
            if(p==null)return false;
            var q=p.Rigid.rotation;
            return V.Dot(q*V.up,V.up)>.62f && V.Dot(q*V.back,(cam.Lens.transform.position-p.P).normalized)>.58f;
        }
        IEnumerator Layouts(int count)
        {
            autoTesting=true;
            float best=-100;
            for(int i=0;i<count;i++){
                int seed=73169+i;
                State=new Run{layoutSeed=seed,muted=true,musicOff=true};
                audioKit.Options(State);LoadCabinet(false);Steps(21);
                var duck=bed.First;
                var capy=bed.Toys[PrizeBed.Capacity-5];var bun=bed.Toys[PrizeBed.Capacity-6];
                int options=0;
                foreach(var p in bed.Toys)
                    if(p.Available&&State.CanFit(p.Id)&&bed.Nearest(p.P)==p&&Seen(p)>=4)options++;
                float score=Seen(duck)+(Facing(duck)?8:0)+Seen(capy)*.66f+(Facing(capy)?4:0)+
                    Seen(bun)*.46f+(Facing(bun)?2:0)+options*.39f-Mathf.Abs(duck.P.x)*2-
                    Mathf.Abs(duck.P.y-1.81f)*2.1f-Mathf.Abs(duck.P.z+.69f);
                if(hovered!=duck||!duck.Available||!Facing(duck)||Seen(duck)<6||duck.P.y>2.52f)score-=35;
                score+=V.Dot(duck.Rigid.rotation*V.back,(cam.Lens.transform.position-duck.P).normalized)*8;
                score+=Mathf.Min(2.14f,duck.P.y)*2.25f;
                if(score>best||score>42){
                    bed.Snapshot();
                    var layout=new Run.Layout{slots=State.arrangement};
                    System.IO.File.WriteAllText(System.IO.Path.Combine(snapshotPath,"layout"+seed+".json"),JsonUtility.ToJson(layout,true));
                    Capture("layout"+seed,1152,648);best=Mathf.Max(best,score);
                }
                Debug.Log("QA layout "+seed+" score "+score+" options "+options+" duck "+Seen(duck)+" "+duck.P);
                yield return null;
            }
            Debug.Log("QA complete");Application.Quit();
        }
    }
}
#endif
