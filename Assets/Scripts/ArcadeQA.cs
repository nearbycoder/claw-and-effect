#if CLAW_QA && UNITY_STANDALONE
using UnityEngine;
using System;
using System.IO;
using System.Collections;
namespace PlushPanic
{
    public partial class Arcade
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ReportStartupFailures()
        {
            Application.logMessageReceived+=(str,trace,type)=>{if(type==LogType.Exception)Application.Quit(2);};
        }
        string snapshotPath;
        IEnumerator Start()
        {
            snapshotPath=Environment.GetEnvironmentVariable("CLAW_OUTPUT");
            if(string.IsNullOrEmpty(snapshotPath))yield break;
            yield return null;
            yield return null;
            if(int.TryParse(Environment.GetEnvironmentVariable("CLAW_LAYOUT"),out int layouts)){
                yield return Layouts(layouts);yield break;
            }
            if(Environment.GetEnvironmentVariable("CLAW_ALBUM")=="1"){
                autoTesting=true;
                yield return hud.TestAllStickers();
                Debug.Log("QA complete");Application.Quit();yield break;
            }
            var profiles=Environment.GetEnvironmentVariable("CLAW_SIM");
            if(!string.IsNullOrEmpty(profiles)){
                yield return Simulate(profiles);yield break;
            }
            try{
                if(Environment.GetEnvironmentVariable("BAKE_ART")=="1"){BakePortraits();BakeEmblems();}
                else if(Environment.GetEnvironmentVariable("BAKE_ART")=="2")BakeEmblems();
                else CheckPlayer();
                Debug.Log("QA complete");
            }
            catch(Exception e){Debug.LogException(e);Application.Quit(1);yield break;}
            Application.Quit();
        }
        static void Check(bool ok,string m)
        {
            if(!ok)throw new Exception("QA failure: "+m);
        }
        void Steps(int frames)
        {
            for(int i=0;i<frames;i++)Advance(1f/60);
        }
        void Until(Motion phase)
        {
            for(int i=0;i<600;i++){if(Phase==phase)return;Advance(1f/60);}
            throw new Exception("Timed out waiting for "+phase+" during "+Phase);
        }
        void CheckPlayer()
        {
            Capture("front",1440,810);
            Capture("wide",1624,750);
            Capture("tall",720,1280);
            Action();
            Until(Motion.Lift);
            Steps(28);
            Capture("lift",1440,810);Capture("lift-phone",780,1620);
            while(Cursor<Sweet && Phase==Motion.Lift)Steps(1);
            Action();Check(Perfect,"timed squeeze");
            Until(Motion.Aim);Steps(14);
            cam.High=true;Capture("high",1440,810);
            Capture("high-mobile",750,1340);
            Check(State.totalCatches==1&&State.BagCount==1,"prize delivered");
            Check(State.counts[0]==1 && State.coins>0,"duck stamped");
            cam.High=false;
            Open(Panel.Counter);Capture("shop",1440,810);
            Open(Panel.Powers);Capture("trade",1440,810);
            Open(Panel.Album);Capture("album",1440,810);TestAlbum();
            Open(Panel.Map);Capture("map",1440,810);
            Open(Panel.Settings);Capture("pause",1440,810);
            Open(Panel.Confirm);Capture("confirm",1440,810);
            Open(Panel.Help);Capture("help",1440,810);
            Open(Panel.None);
            State.grade=6;gripSize=currentSize=State.VisualSpan;
            var capy=bed.FindVisible(4);Check(capy!=null,"first capy visible");
            goal=capy.P;goal.y=0;Steps(60);Action();
            Until(Motion.Lift);Steps(49);Capture("capy",1440,810);
            Until(Motion.Aim);
            Check(State.counts[4]==1,"capy delivered");
            for(int i=1;i<6;i++)
            {
                State.furthest=State.room=i;State.grade=5;State.layoutSeed=87397*i;
                State.NextOrder();LoadCabinet(false);Steps(158);
                Capture("room"+i,1280,720);
            }
            Open(Panel.Finale);Capture("finale",1440,810);TestPhysics();TestInterface();
            for(int i=0;i<Catalog.Rooms;i++)Capture("sheet"+(i+1),2112,1296,i);
        }
        void Capture(string name,int w,int h,int poster=-1)
        {
            if(poster<0&&Menu!=Panel.None&&w>h)
                Capture(name+"-phone",780,1620);
            var camera=cam.Lens;
            var original=camera.targetTexture;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var last=RenderTexture.active;
            camera.targetTexture=rt;
            camera.aspect=w/(float)h;
            cam.Position(0,hand,zoom,true);hud.Tick(0);
            if(poster>=0)hud.Poster(poster);
            Canvas.ForceUpdateCanvases();
            camera.Render();
            if(poster<0)hud.CheckLabels(name);
            RenderTexture.active=rt;
            var im=new Texture2D(w,h,TextureFormat.RGB24,false);
            im.ReadPixels(new Rect(0,0,w,h),0,0);im.Apply();
            File.WriteAllBytes(Path.Combine(snapshotPath,name+".png"),im.EncodeToPNG());
            camera.targetTexture=original;camera.ResetAspect();RenderTexture.active=last;
            Destroy(im);RenderTexture.ReleaseTemporary(rt);
        }
    }
}
#endif
