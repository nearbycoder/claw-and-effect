#if CLAW_QA && UNITY_STANDALONE
using System;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
        public Vector2 SheetPoint(float x,float y)
        {
            Canvas.ForceUpdateCanvases();
            return RectTransformUtility.WorldToScreenPoint(game.Lens,sheet.TransformPoint(x-SheetWidth*.5f,SheetHeight*.5f-y,0));
        }
        public int AlbumPage=>page;
        public int PageZone=>albumRoom;
        public bool MissingOnly=>gaps;
    }
    public partial class Arcade
    {
        void HitSheet(float x,float y)
        {
            Press(-1,hud.SheetPoint(x,y));Release(-1);Steps(2);
        }
        void TestAlbum()
        {
            HitSheet(121,344);
            Check(Menu==Panel.Inspect&&viewing==0,"open stamped duck");
            Capture("inspect",1440,810);
            var tap=hud.SheetPoint(243,360);
            float before=yaw;
            Press(-1,tap);Drag(-1,tap+new Vector2(80,40));Release(-1);Steps(2);
            Check(Mathf.Abs(yaw-before)>15,"rotate plushie");
            HitSheet(204,711);Check(Menu==Panel.Album,"return to album");
            HitSheet(461,158);Check(hud.PageZone==2,"cabinet tab");
            HitSheet(872,723);Check(hud.AlbumPage==4,"page five");
            HitSheet(930,563);
            Check(viewing==149&&Menu==Panel.Inspect,"last toy in Tide Pool");
            HitSheet(227,723);HitSheet(99,721);
            Check(hud.MissingOnly&&hud.AlbumPage==0,"missing filter resets to start");HitSheet(870,720);
            HitSheet(980,720);
            Check(hud.AlbumPage==0,"wrap sheet");
            HitSheet(87,158);
            Check(hud.PageZone==0,"first tab");
            HitSheet(107,344);Check(viewing==1,"filter skips stamped duck");
            Capture("locked",1440,810);Open(Panel.None);
        }

        int CountStacked()
        {
            int count=0;
            foreach(var p in bed.Toys)if(p.Hull.enabled&&p.Hull.bounds.min.y>.14f)count++;
            return count;
        }
        void TestPhysics()
        {
            NewGame();Steps(48);
            Check(bed.Live==64&&CountStacked()>=10,"physical pile");
            Check(hovered==bed.First&&Seen(hovered)>=6,"duck visible after settling");
            int tickets=State.tickets;
            var big=bed.FindVisible(5);
            Check(big!=null,"can see giant bunny");
            var positions=bed.Toys.ConvertAll(t=>t.P);
            goal=big.P;goal.y=0;Steps(7);Action();
            Check(Phase==Motion.Nudge,"free push");
            Until(Motion.Aim);Steps(53);
            int moved=0,fallen=0;
            for(int i=0;i<bed.Toys.Count;i++){
                var d=bed.Toys[i].P-positions[i];
                if(d.sqrMagnitude>.15f*.15f)moved++;
                if(d.y<-.18f)fallen++;
            }
            Debug.Log("QA nudge displaced "+moved+" objects, "+fallen+" fell, "+CountStacked()+" off floor");
            Check(State.tickets>=tickets&&State.drops==0&&moved>=3&&fallen>0,"nudge disturbs stack for free");
            Check(State.nudges==1,"nudge counted");
            bed.Snapshot();
            var saved=JsonUtility.FromJson<Run>(JsonUtility.ToJson(State));
            Check(saved.Valid()&&saved.arrangement.Length==PrizeBed.Capacity,"valid 3D save");
            State=saved;LoadCabinet(false);
            for(int i=0;i<bed.Live;i++){
                var p=bed.Toys[i];var s=saved.arrangement[i];
                Check(s.id==p.Id&&(p.P-new V(s.x,s.y,s.z)).sqrMagnitude<.001f,"restore "+i);
            }
            State.grade=8;gripSize=State.VisualSpan;
            int missing=-1;
            for(int i=0;i<Catalog.Slots;i++)
                if(!bed.Toys.Exists(p=>p.Id==i)){missing=i;break;}
            Check(missing>=0,"a toy absent from this pile");
            Request(missing);Check(State.wish==missing,"requested next refill");
            bed.Replace(1);Check(State.wish==-1&&bed.Toys.Exists(p=>p.Id==missing&&p.Inbound),"request shipped");
            Steps(8);Capture("feed",1440,810);
            Steps(168);Check(bed.Live==64,"automatic refill");
            int count=State.BagCount;
            var free=bed.Toys.Find(p=>p.Available&&!p.Capsule&&p.Size<1.41f);
            Check(free!=null,"loose toy available");
            State.seenStarter=true;
            free.Rigid.position=Cabinet.Chute+V.up*1.18f;
            free.Rigid.linearVelocity=V.down*2.21f;
            Steps(48);
            Check(State.sideCatches>0&&State.BagCount>count,"independent chute bonus");
            Check(bed.Live==64,"refill after chute");
            Open(Panel.Tokens);Capture("bell",1440,810);RingBell();
            Check(State.bells==1&&bed.Toys.Exists(p=>p.Variant==2),"lucky bell");
            State.held[0]=4;Exchange(2);Steps(54);
            Capture("shower",1440,810);Steps(241);
            Check(bed.Live==64&&bed.Still&&CountStacked()>=10,"restock settled");
            for(int room=0;room<Catalog.Rooms;room++){
                if(room>0){
                    State.room=State.furthest=room;State.layoutSeed=room*577;
                    State.NextOrder();LoadCabinet(false);
                }
                State.rush=3;StartRush();Steps(17);
                int countMoving=0;
                for(int j=0;j<bed.Toys.Count;j++)if(bed.Toys[j].Rigid.linearVelocity.sqrMagnitude>1)countMoving++;
                Check(countMoving>=8,"rush bounced the toys in "+Catalog.RoomsList[room]);
                if(room==4)Capture("moon",1440,810);
                Steps(249);
                // A late chute catch or a toy knocked over the rim starts another
                // feed. Keep the pile at capacity throughout that final delivery.
                for(int j=0;j<120&&!bed.Still;j++){
                    Check(bed.Live==PrizeBed.Capacity,"rush refill count in "+room);
                    Steps(1);
                }
                Check(bed.Live==PrizeBed.Capacity&&bed.Still,"rush restocked room "+room);
            }
            CheckCollector();
            Debug.Log("QA contact, gravity, motion, restock, album, bonus and save checks passed");
        }
        void CheckCollector()
        {
            NewGame();State.seenStarter=true;
            State.grade=Run.Grades-1;
            for(int i=0;i<Catalog.Count-1;i++){
                State.room=State.furthest=Catalog.Zone(i);
                Run.Reward result=State.Land(i,0,i%2==0);
                Check(result.set==((i+1)%Catalog.Slots==0),"cabinet completion badge");
                Check(!result.album,"album earned too soon");
            }
            Check(State.won&&State.AlbumCount==299,"can keep playing after the finale");
            State.SellBag();
            Check(State.BagCount==0&&State.AlbumCount==299,"album survives a sale");
            var final=State.Land(Catalog.Count-1,0,true);
            Check(final.set&&final.album&&final.finale&&State.FullAlbum,"golden claw");
            Check(!State.Land(Catalog.Count-1,2,true).album,"golden claw unlocks once");
            LoadCabinet(false);Open(Panel.Finale);Steps(1);
            Capture("gold",1440,810);
            Open(Panel.Album);Capture("complete",1440,810);
            Open(Panel.None);Steps(75);Capture("gilded",1440,810);
            Check(State.seenAlbum&&State.Valid(),"completion saved");
            NewGame();Steps(10);
            Check(State.AlbumCount==0&&!State.seenAlbum&&State.Level==1,"fresh restart");
        }
    }
}
#endif
