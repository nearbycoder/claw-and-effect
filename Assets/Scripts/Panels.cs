using UnityEngine;
using System;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud
    {
        bool tallMenu;
        float SheetWidth=>tallMenu?704:1048;
        float SheetHeight=>tallMenu?1224:794;
        RectTransform sheet;
        const string Light="fffaec";
        public void Back()
        {
            if(active==Panel.Inspect)ToPanel(Panel.Album);
            else if(active==Panel.Confirm)ToPanel(Panel.Settings);
            else ToPanel(Panel.None);
        }
        public void Show(Panel next)
        {
            Panel before=active;
            ClearPaper();active=next;building=true;
            board.gameObject.SetActive(next==Panel.None);
            if(next==Panel.None){building=false;return;}
            paper=Box(root,"Pause glass",0,0,W,H);
            var scrim=Trim(paper,Finish.Backdrop,-8,-8,W+16,H+16,"295268","0a1c2e",0,.81f);
            Tap(scrim,Back);
            tallMenu=B-T>(R-L)*1.12f;
            sheet=Box(paper,next.ToString(),C-SheetWidth*.5f,Y-SheetHeight*.5f+4,SheetWidth,SheetHeight);
            sheetScale=Mathf.Min(tallMenu?1.34f:1,(R-L-(tallMenu?40:58))/SheetWidth,(B-T-79)/SheetHeight);
            appear=(before==next||state.steady||before==Panel.Counter&&next==Panel.Powers||
                before==Panel.Powers&&next==Panel.Counter)?1f:0f;
            sheet.localScale=Vector3.one*sheetScale;
            Tap(sheet,null);
            switch(next){
                case Panel.Counter:case Panel.Powers:Shop(next==Panel.Powers);break;
                case Panel.Album:
                    if(before!=Panel.Album&&before!=Panel.Inspect){albumRoom=state.room;page=0;gaps=false;}
                    Album();break;
                case Panel.Map:Map();break;
                case Panel.Tokens:TokenTray();break;
                case Panel.Inspect:Inspect();break;
                case Panel.Settings:Settings();break;
                case Panel.Confirm:Confirm();break;
                case Panel.Help:Help();break;
                case Panel.Finale:Finale();break;
            }
            building=false;
        }
        float sheetScale,appear;
        void AnimateSheet(float dt)
        {
            if(!sheet||active==Panel.None)return;
            if(active==Panel.Tokens&&!state.steady&&bellCharm){
                stageTime+=dt;
                Tilt(bellCharm,-4+Mathf.Sin(3.5f*stageTime)*4);
            }
            if(appear>=1)return;
            appear=(dt==0||state.steady)?1:Mathf.Min(1,appear+dt*6f);
            float t=1-appear;
            sheet.localScale=Vector3.one*(sheetScale*(1+.102f*t*t-.178f*t*t*t));
        }
        static readonly string[] Cover={"16897f","cc4e65","207ab0","5d834c","725da7","b04c86"};
        static readonly string[] Tide={"a3eddf","ffb6be","9adff7","c9e588","c7b9f5","f6aedb"};
        static readonly string[] Sky={"5ecfc2","fa8d9a","4baee9","a7cf70","8470cd","dd6baa"};
        static readonly string[] Inked={"155953","952844","125587","375837","423a79","7e335e"};
        const string Cocoa="7d4134",Plum="674796",Ochre="9a4d20",Oat="eee0be",Lilac="9063ac";
        void Frame(string baseColor,string stitch,string paperColor=Paper,string grad="ffe6b1")
        {
            ShapeAt(sheet,-3,2,SheetWidth+6,SheetHeight+6,"412633",53,2);
            Trim(sheet,Finish.Cloth,0,0,SheetWidth,SheetHeight,baseColor,stitch,51);
            Trim(sheet,Finish.Paper,16,17,SheetWidth-32,SheetHeight-35,paperColor,grad,36);
        }
        void Studio(string title,string subtitle,string mascot,string face,string upper,
                    string subtitleColor=Snow)
        {
            if(tallMenu){
                Trim(sheet,Finish.Dots,16,15,672,191,face,upper,36);
                ShapeAt(sheet,16,165,672,45,Paper,0);
                Trim(sheet,Finish.Tape,16,159,672,12,face,upper,0);
                Pin(sheet,mascot,5,-25,170,true,5);
                Big(sheet,title,173,15,410,74,50,Snow,Left,Navy);
                Type(sheet,subtitle,178,83,414,73,25,subtitleColor,Left);
                CloseKey();return;
            }
            Trim(sheet,Finish.Dots,16,15,1016,151,face,upper,37);
            ShapeAt(sheet,16,125,1016,43,Paper,0);
            Trim(sheet,Finish.Tape,16,119,1016,12,face,upper,0);
            Stars(sheet,38,32,24);Shine(sheet,158,88,25);
            Pin(sheet,mascot,7,-34,179,true,5);
            Big(sheet,title,199,16,714,65,52,Snow,Left,Navy);
            Type(sheet,subtitle,202,75,725,41,24,subtitleColor,Left);
            Stars(sheet,854,40,34);
            CloseKey();
        }
        void CloseKey()
        {
            var cross=Keycap(sheet,null,SheetWidth-106,19,92,92,Cherry,Back,42,null,true);
            for(int j=-1;j<=1;j+=2)
                Tilt(ShapeAt(cross,40,15,12,50,Snow,6).rectTransform,j*45);
        }
        void Till(float x,float y)
        {
            var wallet=ShapeAt(sheet,x,y,228,73,Pine,37,4).rectTransform;
            Pin(wallet,"coin",-7,-5,82);
            Big(wallet,Money(state.coins),70,0,135,68,39,Snow,TextAnchor.MiddleCenter,Navy);
        }
        string ProgressGoal()
        {
            int zone=state.furthest;
            int remaining=Math.Max(0,Run.Milestone-state.RoomCount(zone));
            string star=Catalog.Names[Catalog.Star(zone)];
            if(!state.HasStar(zone))return remaining<=1?"Catch "+star+" to finish.":"Find "+remaining+" more, including "+star+".";
            return "Find "+remaining+(remaining==1?" more toy":" more toys")+" in "+Catalog.RoomsList[zone]+".";
        }
    }
}
