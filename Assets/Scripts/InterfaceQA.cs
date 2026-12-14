#if CLAW_QA && UNITY_STANDALONE
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
        public void CheckLabels(string view)
        {
            foreach(var label in root.GetComponentsInChildren<Text>()){
                if(label.text.Length==0)continue;
                var layout=label.cachedTextGenerator;
                if(layout.characterCountVisible<label.text.Length)
                    throw new Exception("Clipped label "+view+" "+layout.characterCountVisible+"/"+label.text.Length+" "+label.text);
                if(layout.fontSizeUsedForBestFit<.66f*label.fontSize*canvas.scaleFactor)
                    Debug.Log("UI density "+view+" "+layout.fontSizeUsedForBestFit+" of "+label.fontSize*canvas.scaleFactor+" "+label.text);
            }
        }
        public System.Collections.IEnumerator TestAllStickers()
        {
            state.room=state.furthest=Run.LastRoom;state.grade=Run.Grades-1;
            for(int id=0;id<Catalog.Count;id++){
                state.counts[id]=3;state.discoveries[id]=7;
            }
            var lens=game.Lens;
            var original=lens.targetTexture;
            for(int pass=0;pass<2;pass++){
                int width=pass==0?844:390,height=pass==0?390:844;
                var screen=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
                try{
                    lens.targetTexture=screen;lens.aspect=width/(float)height;Tick(0);
                    game.Open(Panel.Album);
                    for(int id=0;id<Catalog.Count;id++){
                        if(id%10==0){
                            albumRoom=Catalog.Zone(id);page=(id%Catalog.Slots)/10;
                            game.Open(Panel.Album);
                            Tick(0);Canvas.ForceUpdateCanvases();lens.Render();CheckLabels("album "+id);
                            yield return null;
                        }
                        inspected=id;
                        for(dye=0;dye<3;dye++){
                            game.Open(Panel.Inspect);
                            Tick(0);Canvas.ForceUpdateCanvases();lens.Render();CheckLabels("toy "+id+" "+dye);
                        }
                        dye=2;
                        if(id%5==4)yield return null;
                    }
                    Debug.Log("QA rendered all "+Catalog.Count+" toy cards and "+(3*Catalog.Count)+" color previews at "+width+" x "+height);
                }finally{
                    lens.targetTexture=original;lens.ResetAspect();RenderTexture.ReleaseTemporary(screen);
                }
            }
        }
        public Vector2 HudPoint(float x,float y){
            Canvas.ForceUpdateCanvases();
            if(x<0)x+=R;else x+=L;
            if(y<0)y+=B;else y+=T;
            return RectTransformUtility.WorldToScreenPoint(game.Lens,board.TransformPoint(x-W*.5f,H*.5f-y,0));
        }
    }
    public partial class Arcade
    {
        void HitBoard(float x,float y){
            // The batch runner advances many camera steps without presenting a frame.
            // Let screen-space canvas geometry catch up before issuing a screen tap.
            hud.Tick(0);Canvas.ForceUpdateCanvases();cam.Lens.Render();
            var pt=hud.HudPoint(x,y);
            Press(-1,pt);Release(-1);Steps(3);
        }
        void CheckRotation()
        {
            State.steady=false;State.assist=false;State.highAngle=false;
            NewGame();Steps(60);
            var lens=cam.Lens;
            var old=lens.targetTexture;
            var phone=RenderTexture.GetTemporary(390,844,24);
            var wide=RenderTexture.GetTemporary(844,390,24);
            void Display(RenderTexture target){
                lens.targetTexture=target;lens.aspect=target.width/(float)target.height;
                hud.Tick(0);Canvas.ForceUpdateCanvases();lens.Render();
                if(target==wide)Check(lens.fieldOfView<40,"wide camera framing");
                if(target==phone)Check(lens.fieldOfView>68,"portrait camera framing");
            }
            try{
                Display(phone);
                HitBoard(211,-100);
                Check(Menu==Panel.Album,"portrait album button");
                HitSheet(559,169);Check(hud.PageZone==2,"portrait cabinet tab");
                HitSheet(540,1145);Check(hud.AlbumPage==4,"portrait last page");
                HitSheet(533,1018);Check(Menu==Panel.Inspect&&viewing==149,"portrait last toy");
                Display(wide);Check(Menu==Panel.Inspect&&viewing==149,"rotation keeps inspection");
                HitSheet(197,718);Check(hud.AlbumPage==4&&hud.PageZone==2,"rotation keeps album page");
                Display(phone);HitSheet(525,341);Check(hud.MissingOnly&&hud.AlbumPage==0,"portrait missing filter");
                HitSheet(639,65);HitBoard(82,-111);Check(Menu==Panel.Counter,"portrait shop");
                HitSheet(506,222);Check(Menu==Panel.Powers,"portrait power tab");
                Display(wide);Check(Menu==Panel.Powers,"rotation keeps shop tab");
                HitSheet(984,61);Steps(16);
                Check(InPlay&&Focus!=null&&Focus.Id==0,"starter duck remains targeted");
                HitBoard(-165,-86);Until(Motion.Lift);Steps(26);
                int ticketCount=State.tickets;
                float at=Cursor;
                Display(phone);Check(Phase==Motion.Lift&&Cursor==at,"rotation keeps grip timing");
                while(Cursor<Sweet&&Phase==Motion.Lift)Steps(1);
                HitBoard(-170,-86);Check(Perfect,"squeeze after rotating");
                Display(wide);Until(Motion.Aim);
                Check(State.tickets==ticketCount&&State.BagCount==1&&State.counts[0]==1,"one charge and one duck");
                Debug.Log("QA portrait buttons and rotation during shop, album, preview and lift passed");
            }finally{
                lens.targetTexture=old;lens.ResetAspect();
                RenderTexture.ReleaseTemporary(wide);RenderTexture.ReleaseTemporary(phone);
            }
        }
        void TestInterface()
        {
            HitBoard(89,55);Check(Menu==Panel.Tokens,"tap tickets");
            HitSheet(524,628);Check(Menu==Panel.None&&State.bells==1,"tap to ring");
            State.tickets=0;Capture("empty",1280,720);
            HitBoard(-160,-98);Check(State.tickets==4&&CanAim,"free refill button");
            HitBoard(290,53);Check(Menu==Panel.Counter,"tap coins");
            State.coins=1234;State.held[0]=8;State.held[1]=4;State.held[2]=3;State.held[16]=1;
            Open(Panel.Counter);Capture("upgrades",1440,810);
            for(int i=0;i<3;i++){
                int expected=State.coins-State.ModPrice(i);
                HitSheet(180+332*i,706);
                Check(State.mods[i]==1&&State.coins==expected,"mod "+i);
            }
            Capture("installed",1440,810);
            HitSheet(733,186);Check(Menu==Panel.Powers,"power tab");
            Capture("powers",1440,810);
            for(int i=0;i<3;i++){
                Open(Panel.Powers);
                int before=State.BagCount;
                HitSheet(186+332*i,716);
                Check(Menu==Panel.None&&State.BagCount==before-State.PowerCost(i),"trade "+i);
            }
            Check(State.magnet==4&&State.sticky==6&&State.shuffles==1,"trade effects");
            Steps(230);State.rush=3;State.chain=12;State.taskId=-2;State.tickets=18;
            Capture("rush",1024,768);Capture("rush-tall",828,1792);
            HitBoard(78,-101);Check(Menu==Panel.Counter,"shop sign");
            int proceeds=State.coins+State.BagPrice;
            HitSheet(190,369);Check(State.BagCount==0&&State.coins==proceeds,"sell button");
            State.coins=9;State.held[0]=1;Open(Panel.Counter);
            HitSheet(819,372);Check(State.Level==2&&State.coins==1&&InPlay,"sell and grow button");
            HitBoard(220,-102);Check(Menu==Panel.Album,"album sign "+Menu+" "+Phase);
            HitSheet(983,60);Check(InPlay,"exit album");
            HitBoard(340,-101);Check(State.highAngle,"camera key");
            HitBoard(-61,53);Check(Menu==Panel.Settings,"settings gear");
            HitSheet(260,253);HitSheet(742,253);HitSheet(255,462);HitSheet(742,462);
            Check(State.muted&&State.musicOff&&State.assist&&State.steady,"switches");
            HitSheet(263,579);Check(Menu==Panel.Help,"guide");
            HitSheet(538,734);Check(InPlay,"exit guide");
            HitBoard(-81,56);HitSheet(771,594);Check(Menu==Panel.Confirm,"confirm restart");
            HitSheet(980,63);Check(Menu==Panel.Settings&&State.Level==2,"cancel restart");
            HitSheet(511,688);Check(InPlay,"resume");
            HitBoard(160,148);Check(Menu==Panel.Help,"order help");
            Open(Panel.None);HitBoard(-170,143);Check(Menu==Panel.Map,"map badge");
            State.grade=8;
            for(int i=0;i<18;i++){State.counts[i]=1;State.discoveries[i]=1;}
            State.coins=12345678;
            Open(Panel.Map);Capture("next",1440,810);
            HitSheet(542,289);Check(State.room==1&&InPlay,"next cabinet postcard");
            Open(Panel.Map);HitSheet(204,290);Check(State.room==0&&InPlay,"return to first cabinet");
            State.grade=8;State.furthest=5;State.room=5;State.won=true;
            State.mods=new[]{5,6,4};State.tickets=4;
            State.taskId=Catalog.Count-1;State.steps=2;State.taskCount=3;MessageLife=0;
            LoadCabinet(false);Steps(25);
            Capture("late",1440,810);
            Open(Panel.Counter);Capture("late-shop",1440,810);
            Open(Panel.Map);Capture("late-map",1440,810);
            Open(Panel.Tokens);Capture("save-tokens",1440,810);
            Open(Panel.Confirm);HitSheet(775,683);
            Check(State.AlbumCount==0&&State.Level==1&&State.steady&&State.assist,"confirm restart and retain options");
            Debug.Log("QA HUD taps, settings, shop, trades, travel and restart passed");
            CheckRotation();
        }
    }
}
#endif
