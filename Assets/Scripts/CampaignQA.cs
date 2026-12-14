// Compiled only into the local test player. The bot uses the real state machine,
// live target selection, refill rules, shop transactions and win condition.
#if CLAW_QA && UNITY_STANDALONE
using System;
using System.IO;
using System.Globalization;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Rng=System.Random;

namespace PlushPanic
{
    public partial class Arcade
    {
        bool autoTesting;
        void TestTick(int frames)
        {
            const float dt=.05f;
            for(int i=0;i<frames;i++)
            {
                Clock+=dt;
                State.AdvanceTime(dt);
                bed.Tick(dt,Clock,false);
                SidePrizes();Step(dt);
                particles.Update(dt,cam.Lens.transform.rotation);
            }
        }
        Prize BotTarget(Rng r,bool casual)
        {
            Prize best=null;float bestValue=-1;
            foreach(var p in bed.Toys){
                if(!p.Available||!State.CanFit(p.Id)||bed.Nearest(PrizeBed.Limit(p.P,.15f))!=p)continue;
                float score=(float)r.NextDouble()*(casual?88:18);
                if(!p.Capsule)
                {
                    score+=Catalog.Rank(p.Id)*9+p.Variant*37;
                    if(!State.HasStar(State.room)&&p.Id==Catalog.Star(State.room))score+=499;
                    if(State.counts[p.Id]==0)score+=150;
                }
                else score+=casual?19:33;
                if(State.taskId==p.Id)score+=casual?17:60;
                if(score>bestValue){best=p;bestValue=score;}
            }
            return best;
        }

        IEnumerator Simulate(string profiles)
        {
            autoTesting=true;PrizeBed.Headless=true;
            string path=Path.Combine(snapshotPath,"balance.csv");
            File.WriteAllText(path,"profile,seed,cabinet,attempts,catches,slips,perfect,roomSeconds,menuSeconds,totalSeconds,coins,bag,variants,orders,level,nudges,side,album,bells\n");
            foreach(var scenario in profiles.Split(','))
            {
                string[] pieces=scenario.Split('-');
                int seed=int.Parse(pieces[1]);
                string who=pieces[0];bool casual=who=="casual";bool expert=who=="expert",collect=who=="collector";
                var bot=new Rng(seed);
                State=new Run{muted=true,musicOff=true};
                audioKit.Options(State);
                Menu=Panel.None;hud.Show(Panel.None);LoadCabinet(false);
                float menu=0,lastTime=0;
                int pulls=0,lastRoom=0,level=State.Level;
                while((!State.won || collect && State.AlbumCount<Catalog.Count) && pulls<3500)
                {
                    if(!CanAim)throw new Exception("Bot starting during "+Phase);
                    if(!InPlay)Open(Panel.None);
                    if(State.NextReady&&(!collect||State.RoomCount(State.room)==Catalog.Slots))
                    {
                        Upgrade(0);level=State.Level;menu+=casual?13:5;
                        TestTick(39);
                    }
                    if(State.room!=lastRoom){
                        lastRoom=State.room;
                        Check(State.furthest==State.room,"progression");
                    }
                    if(State.CanGrow){
                        if(State.coins<State.UpgradeCost)State.SellBag();
                        Upgrade(0);menu+=casual?9:4;
                        Check(State.Level==level+1,"correct level");level=State.Level;
                    }
                    if(State.grade>=2)
                    {
                        foreach(int mod in new[]{1,2,0}){
                            if(!State.ModAccess(mod)||State.coins+State.BagPrice<State.ModPrice(mod))continue;
                            if(expert&&mod==0)continue;
                            State.SellBag();Upgrade(mod+1);Open(Panel.None);menu+=casual?7:3;
                        }
                    }
                    if(State.magnet<=0&&State.BagCount>=3 && (expert||bot.NextDouble()<(casual?.022:.06))){
                        Exchange(0);menu+=casual?7:2.9f;
                    }
                    if(State.sticky<=0&&State.BagCount>=2 && casual&&bot.NextDouble()<.038){
                        Exchange(1);menu+=5;
                    }
                    if(State.Grade==8&&!State.HasStar(State.room)&&bed.FindVisible(Catalog.Star(State.room))==null){
                        Request(Catalog.Star(State.room));menu+=casual?5:2;
                    }
                    if(collect&&State.Grade==8&&State.HasStar(State.room)){
                        int first=State.room*Catalog.Slots;
                        for(int id=first;id<first+Catalog.Slots;id++){
                            if(State.counts[id]!=0)continue;
                            Request(id);menu+=4.5f;break;
                        }
                    }
                    if(BellReady&&State.tickets>=13&&(expert||bot.NextDouble()<(casual?.015:.056))){RingBell();menu+=casual?6:2;}
                    if(State.tickets==0){Action();menu+=1.1f;}
                    int pause=expert?9:casual?bot.Next(60,146):bot.Next(19,46);
                    TestTick(pause);
                    if(!InPlay)Open(Panel.None);
                    if(State.won&&(!collect||State.AlbumCount==Catalog.Count))break;
                    var chosen=BotTarget(bot,casual);
                    if(chosen==null){
                        TestTick(55);chosen=BotTarget(bot,casual);
                        Check(chosen!=null,"no available prize at "+State.Level);
                    }
                    goal=chosen.P;goal.y=0;
                    var error=(float)(bot.NextDouble()*(casual?.65:.56));
                    if(expert)error=0;
                    if(!expert && bot.NextDouble()<(casual?.055:.021))error+=.72f;
                    var a=(float)bot.NextDouble()*6.283f;
                    goal+=new V(Mathf.Cos(a),0,Mathf.Sin(a))*(error*(.238f*chosen.Size+.315f*gripSize));
                    goal=PrizeBed.Limit(goal,.15f);
                    TestTick(3);
                    if(!InPlay)Open(Panel.None);
                    Action();
                    if(CanAim){goal=chosen.P;goal.y=0;Action();}
                    if(CanAim)throw new Exception("Could not start pull at level "+State.Level);
                    bool wellTimed=expert||bot.NextDouble()<(casual?.31:.81);
                    float tap=wellTimed?Sweet:1.33f;
                    int elapsedTicks=0;
                    while(!CanAim&&elapsedTicks<240){
                        if(Phase==Motion.Lift&&!pressed&&Cursor>=tap)Action();
                        TestTick(1);elapsedTicks++;
                    }
                    Check(CanAim,"stuck on "+Phase);
                    Check(State.Valid(),"invalid state after pull");
                    pulls++;
                    if((State.won||State.NextReady)&&(!collect||State.RoomCount(State.room)==Catalog.Slots)){
                        string row=string.Join(",",new[]{who,seed.ToString(),stateNum(State.room+1),stateNum(pulls),
                            stateNum(State.totalCatches),stateNum(State.misses),stateNum(State.perfects),stateNum((int)(State.seconds-lastTime)),
                            stateNum((int)menu),stateNum((int)(State.seconds+menu)),stateNum(State.coins),stateNum(State.BagCount),
                            stateNum(State.Variants),stateNum(State.ordersCompleted),stateNum(State.Level),stateNum(State.nudges),stateNum(State.sideCatches),stateNum(State.AlbumCount),stateNum(State.bells)});
                        File.AppendAllText(path,row+"\n");lastTime=State.seconds;
                        Debug.Log("QA sim "+row);
                    }
                    if(pulls%100==0)Debug.Log("QA "+who+" "+pulls+" turns L"+State.Level+" t="+State.seconds+" +"+menu);
                    if(pulls%12==0)yield return null;
                }
                Check(State.won&&State.HasStar(Run.LastRoom)&&State.AlbumCount>=Run.Milestone*Catalog.Rooms,"did not reach King Capy");
                if(collect)Check(State.AlbumCount==Catalog.Count,"incomplete collection");
                Check(JsonUtility.FromJson<Run>(JsonUtility.ToJson(State)).Valid(),"save round trip");
            }
            Debug.Log("QA complete");
            Application.Quit();
        }
        static string stateNum(int i)=>i.ToString(CultureInfo.InvariantCulture);
    }
}
#endif
