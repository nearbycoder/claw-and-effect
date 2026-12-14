using System;
using UnityEngine;
using V=UnityEngine.Vector3;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public enum Motion { Aim, Nudge, Approach, Descend, Clamp, Lift, Slide, Deliver, Recover }
    public enum Panel { None, Counter, Powers, Album, Map, Settings, Help, Finale, Confirm, Inspect, Tokens }
    public partial class Arcade:MonoBehaviour
    {
        const string SaveKey="PlushPanic.Run1";
        public Run State {get;private set;}
        public Motion Phase {get;private set;}
        public Panel Menu {get;private set;}
        public string Message {get;private set;}
        public float MessageLife {get;private set;}
        public float Clock {get;private set;}
        public bool CanAim=>Phase==Motion.Aim;
        public bool InPlay=>Menu==Panel.None;
        public Prize Focus=>CanAim?hovered:target;
        public bool Wobbly =>CanAim?(hovered!=null&&State.AtRisk(hovered.Id,bed.Distance(hovered,goal))):danger;
        public bool Squeezed=>pressed;
        public bool Perfect=>perfect;
        public float Cursor=>Phase==Motion.Lift?fraction:0;
        public float Sweet {get;private set;}
        public float Band=>.115f+State.mods[0]*.009f+(State.assist?.062f:0);
        public Vector2 Project(V p)=>cam.Lens.WorldToScreenPoint(p);
        public int CurrentRoom=>State.room;
        public Camera Lens=>cam.Lens;
        // A menu stops the simulation. Reframe its live backdrop on rotation
        // without advancing a drop, a refill or the squeeze clock.
        public void FitCamera()=>cam.Position(0,hand,zoom,true);
        public bool HasHelp=>!State.seenStarter;
        public bool RefillBusy=>bed!=null&&!bed.Still;

        ToyArt art;
        ArcadeCamera cam;
        Cabinet cabinet;
        ClawRig rig;
        PrizeBed bed;
        GameHud hud;
        Jukebox audioKit;
        Charms particles;
        Transform aimRing,aimInner,aimLight,aimShadow;
        V goal,hand,grab,home,heldFrom,slot,release,returnFrom,oldHand;
        float gripSize,spread,tilt,roll,elapsed,length,fraction,push,hoverTime,zoom;
        float impactDelay;
        Prize highlighted;
        float currentSize,targetClose,mark,shutDuration,autoSave;
        bool danger,pressed,perfect,failed,finished,opening,menuQueued,quickRush;
        Prize hovered,target,second;
        Panel queued;
        System.Random dice;
        float Random(float a,float b)=>a+(b-a)*(float)dice.NextDouble();

        void Awake()
        {
            Application.targetFrameRate=60;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput=false;
#endif
            QualitySettings.vSyncCount=0;
            QualitySettings.antiAliasing=4;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            State=LoadRun();
            art=new ToyArt();
            cam=new ArcadeCamera(transform);
            rig=new ClawRig(art,transform);
            particles=new Charms(art,transform);
            audioKit=new Jukebox(transform,State);
            hud=new GameHud(this);
            aimRing=art.Reticle(transform);
            aimInner=art.Decal(transform,V.zero,Vector2.one,Color.white,1,true,.018f);
            aimLight=art.Decal(transform,V.zero,Vector2.one,Hex("ffffcb",.1f));
            aimShadow=art.Decal(transform,V.zero,Vector2.one,Hex("163c45",.22f));
            LoadCabinet(false);
            if(State.won&&(!State.seenFinish||State.FullAlbum&&!State.seenAlbum))Open(Panel.Finale);
        }
        void LoadCabinet(bool tumble)
        {
            cabinet?.Dispose();
            bed?.Dispose();
            particles.Clear();
            dice=new System.Random(State.layoutSeed);
            cam.High=State.highAngle;cam.Reduced=State.steady;
            cabinet=new Cabinet(art,transform,CurrentRoom);
            bed=new PrizeBed(State,art,transform,tumble);
            gripSize=currentSize=State.VisualSpan;
            PaintRig();
            rig.Touch(false);highlighted=null;
            goal=bed.First?.P??new V(0,0,-.43f);goal.y=0;
            hand=goal+V.up*Hover(goal.z);
            target=second=null;hovered=bed.Nearest(goal);spread=20;
            menuQueued=opening=finished=false;
            Phase=Motion.Aim;
            rig.Pose(hand,gripSize,spread,0,0,0);
            cam.Orbit=0;cam.Position(0,hand,0,true);
            audioKit.Room(CurrentRoom);
            UpdateReticle();
        }
        Run LoadRun()
        {
#if CLAW_QA
            return new Run();
#else
            foreach(var key in new[]{SaveKey,SaveKey+".prev"})
            {
                if(!PlayerPrefs.HasKey(key))continue;
                try{
                    var state=JsonUtility.FromJson<Run>(PlayerPrefs.GetString(key));
                    if(state!=null&&state.Valid())return state;
                }catch(Exception e){Debug.LogWarning("Could not read saved game. "+e.Message);}
            }
            return new Run();
#endif
        }
        public void Save()
        {
            autoSave=0;
#if !CLAW_QA
            if(State==null||(!CanAim&&Phase!=Motion.Recover))return;
            bed?.Snapshot();
            if(PlayerPrefs.HasKey(SaveKey))PlayerPrefs.SetString(SaveKey+".prev",PlayerPrefs.GetString(SaveKey));
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(State));PlayerPrefs.Save();
#endif
        }
        void OnApplicationPause(bool paused){if(paused)Save();}
        void OnApplicationFocus(bool focus){if(!focus){Save();CancelPointers();}}
        void OnApplicationQuit()=>Save();
        void OnDestroy()
        {
            CloseModel();bed?.Dispose();cabinet?.Dispose();hud?.Dispose();art?.Dispose();
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        bool pageOverlay;
        [UnityEngine.Scripting.Preserve]
        public void PageOverlay(int open)
        {
            pageOverlay=open!=0;
            AudioListener.pause=pageOverlay;
            CancelPointers();
            if(pageOverlay)Save();
        }
#endif
        void Update()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(pageOverlay)return;
#endif
#if CLAW_QA && UNITY_STANDALONE
            if(autoTesting)return;
#endif
            float dt=Mathf.Min(Time.unscaledDeltaTime,.06667f);
            ReadControls(dt);
            Advance(dt);
        }

        void Advance(float dt)
        {
            if(MessageLife>0)MessageLife-=dt;
            if(InPlay){
                Clock+=dt;State.AdvanceTime(dt);autoSave+=dt;
                if(autoSave>=15 && CanAim)Save();
                bed.Tick(dt,Clock,State.steady);
                SidePrizes();
                impactDelay-=dt;
                if(impactDelay<=0&&bed.Thump>.31f){
                    audioKit.Play(bed.Thump>.71f?"pop":"boop",bed.Thump*.23f);
                    impactDelay=.109f;
                }
                cabinet.Animate(State.steady?0:Clock,bed.Flap,State.rush>0);
                Step(dt);
                UpdateReticle();
                particles.Update(dt,cam.Lens.transform.rotation);
            }
            if(Menu==Panel.Inspect||Menu==Panel.Finale||Menu==Panel.Confirm)Spin(dt);
            audioKit.Tick(dt,InPlay);
            hud.Tick(dt);
        }
        public void Notify(string text,float seconds=2.25f)
        {
            Message=text;MessageLife=seconds;
        }
        public void Open(Panel panel)
        {
            if(!CanAim&&panel!=Panel.None){
                menuQueued=true;queued=panel;Notify("Opening after this grab",1.4f);return;
            }
            CancelPointers();
            if(panel!=Panel.Inspect)CloseModel();
            Menu=panel;
            if(panel==Panel.Finale){
                State.seenFinish=true;
                if(State.FullAlbum){State.seenAlbum=true;PaintRig();}
            }
            hud.Show(panel);
            if(panel!=Panel.None)Save();
        }
        public void NewGame()
        {
            var prev=State;
            State=new Run{steady=prev.steady,muted=prev.muted,musicOff=prev.musicOff,assist=prev.assist,highAngle=prev.highAngle};
            audioKit.Options(State);MessageLife=0;
            LoadCabinet(false);Open(Panel.None);Save();
        }
        public void ToggleCamera()
        {
            State.highAngle=!State.highAngle;cam.High=State.highAngle;cam.Orbit=0;
            Save();audioKit.Play("tap");
        }
        public void OptionsChanged()
        {
            cam.Reduced=State.steady;
            audioKit.Options(State);Save();
        }
        public void VisitRoom(int room)
        {
            if(room>State.furthest||room<0)return;
            if(room!=CurrentRoom){
                State.Visit(room);LoadCabinet(true);
                Notify(Catalog.RoomsList[room],2.1f);
            }
            Open(Panel.None);Save();
        }
        public void Exchange(int type)
        {
            if(!State.Power(type))return;
            if(type==2){
                bed.Dispose();bed=new PrizeBed(State,art,transform,true);
                hovered=null;
            }
            Open(Panel.None);
            Notify(type==0?"Magnet on  •  Grab two!":type==1?"Sticky pads  •  No slips!":"Fresh batch!",2.2f);
            audioKit.Play("power");Save();
        }
        public bool BellReady=>State.tickets>Run.BellCost && bed.CanRing;
        public void RingBell()
        {
            if(!CanAim || !BellReady)return;
            int count=bed.Ring();
            if(count<1)return;
            State.bells++;State.tickets-=Run.BellCost;
            Open(Panel.None);particles.Burst(V.up*1.86f,25,false);
            audioKit.Play("rush");Notify(count+" rare prizes!  Find the gold one.");Save();
        }
        public void Sell()
        {
            int amount=State.SellBag();
            if(amount>0){
                audioKit.Play("coins");Notify("Sold for "+GameHud.Money(amount)+" coins");Save();hud.Show(Menu);
            }
        }
        public void Upgrade(int mod)
        {
            if(mod==0&&State.NextReady){
                State.OpenNext();LoadCabinet(true);Open(Panel.None);
                Notify(Catalog.RoomsList[CurrentRoom]+"  •  New cabinet!",3);
            }else if(mod==0){
                if(!State.Grow())return;
                if(State.room!=State.furthest){State.Visit(State.furthest);LoadCabinet(true);}
                gripSize=State.VisualSpan;
                bed.Replace(2);Open(Panel.None);
                Notify("Level "+State.Level+"  •  "+Run.Reach(State.furthest,State.grade)+" claw",2.2f);
                particles.Burst(hand+V.up*.73f,22,true);
            }else{
                if(!State.Improve(mod-1))return;
                hud.Show(Menu);
                Notify(Run.ModNames[mod-1]+" upgraded");
            }
            audioKit.Play("level");Save();
        }
        public void ClickSound()=>audioKit.Play("tap",.6f);
        void PaintRig()=>rig.Dye(Cabinet.Themes[CurrentRoom][3],Cabinet.Themes[CurrentRoom][1],State.FullAlbum);

        void UpdateReticle()
        {
            bool aiming=CanAim||Phase==Motion.Approach||Phase==Motion.Descend;
            bool locked=hovered!=null&&!State.CanFit(hovered.Id);
            float size=gripSize*1.53f;
            var c=Hex(hovered==null?"fff3be":locked?"ff7453":Wobbly?"ffbe27":"43fff0");
            var focus=aiming?Focus:null;
            if(highlighted!=focus){
                if(highlighted!=null&&highlighted.Body)art.Set(highlighted.Body,Glow,0f);
                if(focus!=null&&focus.Body)art.Set(focus.Body,Glow,.11f);
                highlighted=focus;
            }
            bool live=focus!=null;
            V p=CanAim?goal:hand;
            p.y=live?focus.P.y:.033f;
            aimRing.gameObject.SetActive(aiming);aimInner.gameObject.SetActive(aiming&&!live);
            aimLight.gameObject.SetActive(aiming&&!live);aimShadow.gameObject.SetActive(aiming);
            if(!aiming)return;
            float span=live?Mathf.Max(focus.Size*1.44f,1.26f):size;
            aimRing.position=p;
            aimRing.rotation=live?cam.Lens.transform.rotation:Quaternion.Euler(90,0,0);
            aimRing.localScale=V.one*(span*(1+(State.steady?0:.019f*Mathf.Sin(Clock*5))));
            aimInner.position=p+V.up*.003f;aimLight.position=p-V.up*.012f;
            aimInner.localScale=V.one*(size*.88f);aimLight.localScale=V.one*size*1.42f;
            aimShadow.position=new V(p.x,.024f,p.z);
            aimShadow.localScale=new V(size*.95f,size*.82f,1);
            art.Set(aimRing,Tint,c);
            c.a=.88f;art.Set(aimInner,Tint,c);c.a=.33f;art.Set(aimLight,Tint,c);
        }
        float Hover(float z)=>3.39f+z*.036f-.11f*(gripSize-1);
        static float Ease(float t)=>t*t*(3-2*t);
        static float Out(float t)=>1-(1-t)*(1-t)*(1-t);
        void StartPhase(Motion next,float seconds)
        {
            Phase=next;elapsed=0;fraction=0;length=seconds;
        }
        public void Action()
        {
            if(!InPlay)return;
            if(Phase==Motion.Lift){
                if(pressed)return;
                pressed=true;
                perfect=Mathf.Abs(Cursor-Sweet)<=Band;
                if(perfect){
                    audioKit.Play("sweet");particles.Burst(hand,9,false);
                }else audioKit.Play("boop",.62f);
                return;
            }
            if(!CanAim)return;
            if(State.tickets==0){
                State.GiveTickets(4);
                audioKit.Play("coins");Notify("4 free tokens  •  Try again");Save();return;
            }
            hovered=target=bed.Nearest(goal);
            if(target!=null&&!State.CanFit(target.Id)){
                home=goal;oldHand=hand;heldFrom=target.P;
                State.nudges++;CancelPointers();MessageLife=0;
                StartPhase(Motion.Nudge,.47f);audioKit.Play("whirr",.55f);return;
            }
            if(target==null && !bed.Still && bed.Toys.TrueForAll(p=>p.Inbound)){
                Notify("Restocking!",.9f);return;
            }
            if(!State.Begin())return;
            MessageLife=0;
            pressed=perfect=failed=finished=opening=quickRush=false;
            danger=target!=null&&State.AtRisk(target.Id,bed.Distance(target,goal));
            second=null;
            if(target!=null&&State.magnet>0){
                second=bed.Nearest(target.P,target,true);
            }
            Sweet=Random(.398f,.688f);
            mark=Random(0,1);shutDuration=.39f/State.Speed;
            grab=target!=null?target.P:new V(goal.x,.15f,goal.z);
            home=goal;heldFrom=hand;oldHand=hand;
            var gap=PrizeBed.Separation(hand,goal);
            StartPhase(Motion.Approach,Mathf.Min(.87f,.11f+gap*.087f));
            audioKit.Play("whirr",.74f);CancelPointers();
        }
        void Step(float dt)
        {
            elapsed+=dt;
            fraction=Mathf.Clamp01(elapsed/Mathf.Max(.001f,length));
            float t=fraction,u=Ease(t);
            var before=hand;
            float newZoom=0;
            float sway=0,swing=0,carrying=0,scale=1,spin=0;
            currentSize=Mathf.Lerp(currentSize,gripSize,1-Mathf.Exp(-dt*5));
            switch(Phase)
            {
                case Motion.Aim:
                    hovered=bed.Nearest(goal);
                    hoverTime+=dt;
                    push=State.steady?0:Mathf.Sin(hoverTime*2.81f)*.044f;
                    var dest=goal+V.up*(Hover(goal.z)+push);
                    hand=V.MoveTowards(hand,V.Lerp(hand,dest,1-Mathf.Exp(-dt*13.4f)),dt*12f);
                    spread=Mathf.Lerp(spread,20+push*34,1-Mathf.Exp(-dt*6));
                    if(hovered!=null){
                    if(!State.CanFit(hovered.Id))spread=Mathf.Min(spread,17);
                    }
                    break;
                case Motion.Nudge:
                    hand=V.Lerp(oldHand,heldFrom+V.up*(target.Size*.32f),u);
                    spread=Mathf.Lerp(20,-25,u);
                    if(t>=1){
                        if(target.Available)bed.Nudge(target,home);
                        audioKit.Play("boop");cam.Shake=.057f;
                        particles.Burst(hand,6,false);Notify("Boop!   Free nudge",1.19f);
                        Recover(true);
                    }
                    break;
                case Motion.Approach:
                    hand=V.Lerp(heldFrom,home+V.up*Hover(home.z),u);
                    spread=Mathf.Lerp(20,25,u);
                    if(t>=1){oldHand=hand;StartPhase(Motion.Descend,.75f/State.Speed);}
                    break;
                case Motion.Descend:
                    if(target!=null){
                        if(!target.Available||PrizeBed.Separation(target.P,home)>target.Size*.63f+.61f){
                            target=null;second=null;grab=home+V.up*.21f;
                        }else grab=target.P;
                    }
                    hand=V.Lerp(oldHand,V.Lerp(grab,new V(home.x,grab.y,home.z),.37f),u);
                    spread=25;
                    if(t>=1)
                    {
                        oldHand=hand;
                        targetClose=target==null?-29:Mathf.Clamp((target.Size/gripSize*.441f-.471f)*81,-30,3);
                        audioKit.Play("grab");
                        if(target!=null){bed.Hold(target);bed.Scatter(grab,.69f);}
                        StartPhase(Motion.Clamp,shutDuration);
                    }
                    break;
                case Motion.Clamp:
                    hand=V.Lerp(oldHand,grab,Out(t));
                    spread=Mathf.Lerp(25,targetClose,Out(t))-3*Mathf.Sin(t*Mathf.PI);
                    if(target!=null){
                        target.Squash=Mathf.Sin(t*Mathf.PI)*.46f;
                        carrying=u;
                    }
                    if(t>=1)
                    {
                        if(target==null){Fail("Just missed!");break;}
                        if(second!=null){
                            if(!second.Available)second=null;
                            else {bed.Hold(second);heldFrom=second.P;audioKit.Play("power",.53f);}
                        }
                        slot=grab;slot.y=Mathf.Max(grab.y+1.12f,3.32f+.086f*(gripSize-1));
                        audioKit.Play("rise");
                        StartPhase(Motion.Lift,State.assist?1.73f:1.29f);
                    }
                    break;
                case Motion.Lift:
                    hand=V.Lerp(grab,slot,Ease(Mathf.Clamp01(t*1.38f)));
                    sway=Mathf.Sin(t*14f)*(danger&&!perfect?8:2.1f);
                    carrying=pressed?1.23f:1;
                    spread=targetClose+(danger&&!perfect?5*t:0)-(perfect?4:0);
                    newZoom=Mathf.Clamp01(t*2.31f);
                    if(t>=1){
                        if(pressed&&!perfect)Notify("Off beat",.54f);
                        if(State.assist&&!pressed)perfect=true;
                        if(danger&&!perfect&&State.sticky<=0&&!State.assist)
                        {
                            bed.Release(target,hand,new V(Random(-2.6f,2.6f),.98f,Random(-1.9f,.9f)));
                            if(second!=null)bed.Release(second,second.P,V.up);
                            bed.Scatter(hand,1.39f);
                            particles.Burst(hand,7,false);
                            Fail("Slipped!  Squeeze on gold");break;
                        }
                        if(mark<.27f || Catalog.Rank(target.Id)==4)SpillCharm();
                        release=Cabinet.Chute+V.up*2.6f;
                        var travel=.66f+PrizeBed.Separation(slot,release)*.107f;
                        StartPhase(Motion.Slide,travel/State.Speed);
                    }
                    break;
                case Motion.Slide:
                    hand=V.Lerp(slot,release,u)+V.up*(.24f*Mathf.Sin(t*Mathf.PI));
                    sway=9.5f*Mathf.Sin(t*6.28f);
                    swing=-3*Mathf.Sin(t*6.28f);
                    spread=targetClose+(perfect?-4:0)+2.5f*Mathf.Sin(t*13);
                    carrying=1;
                    newZoom=Mathf.Clamp01(1.12f-t*2.26f);
                    if(t>=1){
                        audioKit.Play("grab",.74f);StartPhase(Motion.Deliver,.76f/State.Speed);
                    }
                    break;
                case Motion.Deliver:
                    hand=release+V.up*(.13f*u);
                    spread=Mathf.Lerp(targetClose,24,Mathf.Clamp01(t*3.9f));
                    scale=1-u*Mathf.Clamp01(1-1.46f/target.Size);
                    spin=-t*t*84f;
                    if(t>=1){
                        Score();break;
                    }
                    break;
                case Motion.Recover:
                    hand=V.Lerp(returnFrom,home+V.up*Hover(home.z),u);
                    if(!failed)hand.y+=.3f*Mathf.Sin(t*Mathf.PI);
                    spread=Mathf.Lerp(failed?-5:24,20,Out(t));
                    if(t>=1){
                        goal=home;hovered=bed.Nearest(goal);Phase=Motion.Aim;
                        if(finished)Open(Panel.Finale);
                        else if(opening)Open(Panel.Map);
                        else if(menuQueued)Open(queued);
                        else if(quickRush)Notify(PrizeBed.RushNames[CurrentRoom]+"!   3 bonus grabs",2.45f);
                        menuQueued=finished=opening=quickRush=false;
                    }
                    break;
            }
            if(!State.steady){
                tilt=Mathf.Lerp(tilt,Mathf.Clamp((before.x-hand.x)/Mathf.Max(.004f,dt),-10,10),1-Mathf.Exp(-dt*10));
                roll=Mathf.Lerp(roll,Mathf.Clamp((hand.z-before.z)/Mathf.Max(.004f,dt),-7,7),1-Mathf.Exp(-dt*10));
            }else tilt=roll=sway=swing=0;
            rig.Pose(hand,currentSize,spread,tilt+sway,roll+swing,-cam.Orbit*.65f);
            rig.Touch(Phase==Motion.Descend||Phase==Motion.Clamp||Phase==Motion.Lift||Phase==Motion.Nudge);
            if(target!=null&&target.Held){
                if(Phase>=Motion.Lift&&Phase<=Motion.Deliver)
                {
                    target.P=hand-V.up*(target.Size*.031f)+V.right*(sway*.012f);
                    if(Phase==Motion.Deliver)target.P=release-V.up*(3.13f*Mathf.Pow(fraction,2.1f));
                }
                bed.Draw(target,Clock,State.steady?0:1,carrying,tilt+sway,scale,spin);
                if(second!=null&&second.Held){
                    V anchor=hand+new V(target.Size*.38f,-target.Size*.381f,-.18f);
                    float pull=Phase==Motion.Lift?Ease(Mathf.Min(1,fraction*1.8f)):1;
                    second.P=V.Lerp(heldFrom,anchor,pull);
                    if(Phase==Motion.Deliver)second.P=release-V.up*(.32f+3.42f*Mathf.Pow(fraction,2));
                    bed.Draw(second,Clock,1,.33f,-sway,.82f);
                }
            }
            if(Phase==Motion.Aim&&State.drops==0) newZoom=.06f;
            newZoom*=Mathf.Lerp(1,.52f,Mathf.InverseLerp(1.58f,2.72f,currentSize));
            zoom=Mathf.Lerp(zoom,newZoom,1-Mathf.Exp(-dt*5.8f));
            cam.Position(dt,hand,zoom);
            rig.SetCeiling(cam.Lens.cullingMask==-1 ? 7.08f : 20.7f);
        }
        void SpillCharm()
        {
            if(State.steady||target==null)return;
            bool duck=target.Id==4||target.Id==Catalog.Star(Run.LastRoom);
            particles.Toss(duck?"duck":"badge",hand+V.up*.27f,duck?.52f:.32f);
            audioKit.Play(duck?"duck":"pop",.44f);
        }
        void SidePrizes()
        {
            for(int i=bed.Toys.Count-1;i>=0;i--){
                var p=bed.Toys[i];
                if(p.Inbound||p.Held||p.P.y>=-.38f)continue;
                if(!State.CanFit(p.Id)||p==target||p==second||!State.seenStarter){
                    bed.Return(p);
                    continue;
                }
                var extra=State.Land(p.Id,p.Variant,false,true);
                State.sideCatches++;bed.Delete(p);bed.Refill(true);
                audioKit.Play("coins",.71f);hud.Reward(p.Id,p.Variant,extra.firstColor);
                Notify(extra.set?SetMessage():"Tumbled in!  "+p.Label+"   +"+GameHud.Money(extra.pay),2.42f);
                particles.Burst(Cabinet.Chute+V.up*.85f,13,true);
                if(extra.finale||extra.cleared){
                    var next=extra.finale?Panel.Finale:Panel.Map;
                    if(CanAim)Open(next);else {menuQueued=true;queued=next;}
                }
                Save();
            }
        }
        void Score()
        {
            int id=target.Id;
            Run.Reward result=State.Land(id,target.Variant,perfect);
            int gain=result.pay;
            bool order=result.order,set=result.set;
            opening=result.cleared&&State.NextReady;finished=result.finale;
            bed.Delete(target);
            if(second!=null){
                Run.Reward bonus=State.Land(second.Id,second.Variant,false,true);
                gain+=bonus.pay;order|=bonus.order;set|=bonus.set;
                opening|=bonus.cleared&&State.NextReady;finished|=bonus.finale;
                bed.Delete(second);
            }
            State.EndPull();
            quickRush=State.rush==3;
            if(quickRush)StartRush();
            bed.Refill(true);
            particles.Burst(Cabinet.Chute+V.up*.71f,finished?53:perfect?22:12,true);
            bool isNew=result.firstColor;
            string suffix=State.magnet==1&&State.offBeat==0&&!perfect?"Buddy ready!":order?"Order filled!":second!=null?"Double catch!":result.capsule?"+3 tokens":isNew?"New!":perfect?"Perfect!":"Got it!";
            string label=(isNew?target.Label:Catalog.Names[id]);
            bool teach=State.CanGrow&&!State.seenTrade;
            Notify(set?SetMessage():teach?"Tap the bag to grow your claw!  +"+GameHud.Money(gain):
                suffix+"  "+label+"   +"+GameHud.Money(gain),teach||set?3.8f:2.76f);
            audioKit.Play(finished||opening||set?"level":order||isNew?"chime":"coins");
            hud.Reward(id,target.Variant,isNew);
            Recover(false);
        }
        void Fail(string text)
        {
            int change=State.Miss();
            Notify(State.misses%2==0?"Soft landing!  +3 sticky grabs  +1 token":text+"   +"+GameHud.Money(change),2.33f);
            audioKit.Play("slip");
            if(State.rush==3){quickRush=true;StartRush();}
            Recover(true);
        }
        string SetMessage()=>Catalog.RoomsList[CurrentRoom]+"  •  All "+Catalog.Slots+" found!";
        void StartRush()
        {
            audioKit.Play("rush",.76f);
            bed.StartRush();
            if(!State.steady)particles.Burst(V.up*2.6f,40,true);
        }
        void Recover(bool miss)
        {
            failed=miss;target=second=null;returnFrom=hand;
            StartPhase(Motion.Recover,miss?.63f:.86f/State.Speed);
            Save();
        }
    }
}
