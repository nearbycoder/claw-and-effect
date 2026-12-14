using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed class CandyShape:MaskableGraphic
    {
        public float radius=32,style;
        public Color secondary=Color.white;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;
            float x=r.width*.5f,y=r.height*.5f;
            var data=new Vector4(x,y,Mathf.Min(radius,Mathf.Min(x,y)),style);
            float pad=style>0?13f:1.5f;
            var v=UIVertex.simpleVert;v.color=color;v.uv1=data;v.uv2=(Vector4)secondary;
            for(int i=0;i<4;i++)
            {
                float dx=(i==1||i==2?1:-1)*(x+pad),dy=(i>=2?1:-1)*(y+pad);
                v.position=new Vector3(r.center.x+dx,r.center.y+dy);
                v.uv0=new Vector4(dx,dy,0,0);vh.AddVert(v);
            }
            vh.AddTriangle(0,2,1);vh.AddTriangle(0,3,2);
        }
    }

    // A compact retained UI, in design units. The panel is fitted to the safe area
    // rather than stretching text, icons or hit boxes on ultrawide devices.
    public abstract partial class CandyCanvas:IDisposable
    {
        protected const string Ink="214944", Sub="5c7469", Pine="13514f", Milk="fff3ce",
            Snow="fff8df", Coral="fd6954",Berry="dc4a47",Lemon="ffcc4a", Foam="e7f6e6", Mint="2da89b",
            Teal="116962", Honey="cd722b",Sunny="ffdb69";
        protected readonly Arcade game;
        protected Run state=>game.State;
        readonly Material surface;
        readonly Font black,bold;
        readonly Texture2D icons;
        protected readonly RectTransform root;
        protected RectTransform board,paper;
        protected float W,H,L,T,R,B,C,Y;
        int sw,sh;
        Rect safe;
        protected Canvas canvas;
        struct Target
        {
            public RectTransform area;
            public Action action;
            public bool panel;
        }
        readonly List<Target> taps=new List<Target>();
        protected RectTransform selected;
        float press;
        protected bool building;
        protected CandyCanvas(Arcade game)
        {
            this.game=game;
            var go=new GameObject("Candy glass",typeof(RectTransform),typeof(Canvas));
            root=(RectTransform)go.transform;
            root.SetParent(game.transform,false);
            canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=game.Lens;canvas.planeDistance=.67f;canvas.sortingOrder=50;
            canvas.additionalShaderChannels=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.TexCoord2;
            black=Resources.Load<Font>("Fonts/NunitoBlack");bold=Resources.Load<Font>("Fonts/NunitoBold");
            icons=Resources.Load<Texture2D>("Icons/Charms");
            surface=new Material(Resources.Load<Shader>("Shaders/Candy"));
            LoadPins();
        }
        protected bool SizeChanged()
        {
            int width=Screen.width,height=Screen.height;
            Rect area=Screen.safeArea;
#if CLAW_QA
            if(game.Lens.targetTexture){width=game.Lens.targetTexture.width;height=game.Lens.targetTexture.height;area=new Rect(0,0,width,height);}
#endif
            if(sw==width&&sh==height&&safe==area)return false;
            sw=width;sh=height;safe=area;
            float scale=Mathf.Max(.1f,Mathf.Min(height/900f,width/1210f));
            if(width<height)scale=Mathf.Max(.1f,width/925f);
            canvas.scaleFactor=scale;
            W=width/scale;H=height/scale;
            L=area.xMin/scale;R=area.xMax/scale;T=(height-area.yMax)/scale;B=(height-area.yMin)/scale;
            if(R-L<500||B-T<300){L=0;T=0;R=W;B=H;}
            C=(L+R)*.5f;Y=(T+B)*.5f;
            return true;
        }
        protected void ClearBoard()
        {
            taps.Clear();
            if(board){board.gameObject.SetActive(false);UnityEngine.Object.Destroy(board.gameObject);}
            building=false;
            board=Box(root,"Play",0,0,W,H);
        }
        protected void ClearPaper()
        {
            taps.RemoveAll(t=>t.panel);
            if(paper){paper.gameObject.SetActive(false);UnityEngine.Object.Destroy(paper.gameObject);}
            ResetButtons();
        }
        protected RectTransform Box(RectTransform parent,string name,float x,float y,float width,float height)
        {
            var obj=new GameObject(name,typeof(RectTransform));var r=(RectTransform)obj.transform;
            r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);
            r.pivot=Vector2.one*.5f;r.sizeDelta=new Vector2(width,height);
            Place(r,x,y);return r;
        }
        protected static void Place(RectTransform r,float x,float y)
            =>r.anchoredPosition=new Vector2(x+r.sizeDelta.x*.5f,-y-r.sizeDelta.y*.5f);
        protected CandyShape ShapeAt(RectTransform parent,float x,float y,float w,float h,string hex,float radius=30,int style=0,float alpha=1)
        {
            var r=Box(parent,"Enamel",x,y,w,h);
            var g=r.gameObject.AddComponent<CandyShape>();g.radius=radius;g.style=style;
            g.material=surface;g.raycastTarget=false;g.color=Hex(hex,alpha);return g;
        }
        // Rasterize smaller labels at twice the display resolution. Keep the
        // center in design coordinates so rotation and the safe-area fit still agree.
        protected int TextScale=>canvas.scaleFactor<1.32f?2:1;
        protected Text Type(RectTransform parent,string copy,float x,float y,float w,float h,int size,string hex=Ink,
                            TextAnchor align=TextAnchor.MiddleCenter,bool heavy=true,bool raised=false)
        {
            var r=Box(parent,"Label",x,y,w,h);
            int density=TextScale;
            if(density>1){
                r.sizeDelta*=density;r.localScale=Vector3.one/density;
                size*=density;
            }
            var txt=r.gameObject.AddComponent<Text>();txt.raycastTarget=false;
            txt.font=heavy?black:bold;txt.fontSize=size;txt.supportRichText=false;
            txt.resizeTextForBestFit=true;txt.resizeTextMinSize=Mathf.Max(10,(int)(size*.59f));
            txt.resizeTextMaxSize=size;txt.lineSpacing=.98f;
            txt.alignment=align;txt.verticalOverflow=VerticalWrapMode.Truncate;
            txt.color=Hex(hex);txt.text=copy;
            if(raised){
                var shadow=r.gameObject.AddComponent<Shadow>();
                shadow.effectColor=Hex("44261c",.61f);shadow.effectDistance=new Vector2(0,-Mathf.Max(1.4f*density,size*.054f));
            }
            return txt;
        }
        protected RawImage Icon(RectTransform parent,int id,float x,float y,float size)
        {
            var r=Box(parent,"Charm",x,y,size,size);var g=r.gameObject.AddComponent<RawImage>();
            g.raycastTarget=false;g.texture=icons;SetIcon(g,id);return g;
        }
        protected RawImage Icon(RectTransform parent,string key,float x,float y,float size)=>Icon(parent,Catalog.Icon(key),x,y,size);
        protected static void SetIcon(RawImage target,int index)
        {
            float w=1f/Catalog.Columns,h=1f/Catalog.Rows;
            target.uvRect=new Rect(index%Catalog.Columns*w,1-(index/Catalog.Columns+1)*h,w,h);
        }
        protected void Tap(RectTransform where,Action a)=>taps.Add(new Target{area=where,action=a,panel=building});
        Target UnderPointer(Vector2 screen)
        {
            for(int i=taps.Count-1;i>=0;i--){
                var t=taps[i];
                if(t.panel==game.InPlay||!t.area||!t.area.gameObject.activeInHierarchy)continue;
                if(RectTransformUtility.RectangleContainsScreenPoint(t.area,screen,game.Lens))return t;
            }
            return default;
        }
        RectTransform hot;
        float warmth;
        Vector2 previousPoint;
        bool dirtyPointer=true;
        void ResetButtons()
        {
            if(selected)selected.localScale=Vector3.one;
            if(hot)hot.localScale=Vector3.one;
            selected=hot=null;
            press=warmth=0;dirtyPointer=true;
        }
        public bool Press(Vector2 screen)
        {
            var t=UnderPointer(screen);
            if(!t.area)return !game.InPlay;
            if(t.action==null)return true;
            ResetButtons();
            if(!state.steady){selected=t.area;press=.145f;}
            t.action();return true;
        }
        protected void ButtonTween(float dt)
        {
            if(selected){
                press=Mathf.Max(0,press-dt);
                selected.localScale=Vector3.one*(1-.074f*Mathf.Sin(press/.145f*Mathf.PI));
                if(press<=0){selected=null;dirtyPointer=true;}
                return;
            }
            if(!Input.mousePresent||Input.touchCount>0||state.steady||dt==0)return;
            Vector2 point=Input.mousePosition;
            if(dirtyPointer||point!=previousPoint){
                var t=UnderPointer(point);
                var next=t.action!=null&&t.area.sizeDelta.x<=1000?t.area:null;
                if(hot!=next){
                    if(hot)hot.localScale=Vector3.one;
                    hot=next;warmth=0;
                }
                previousPoint=point;dirtyPointer=false;
            }
            if(hot&&warmth<1){
                warmth=Mathf.Min(1,warmth+dt*10);
                float lift=Mathf.Min(.042f,9f/hot.sizeDelta.x);
                hot.localScale=Vector3.one*(1+lift*Mathf.SmoothStep(0,1,warmth));
            }
        }
        public void Dispose()
        {
            UnityEngine.Object.Destroy(surface);UnityEngine.Object.Destroy(trims);UnityEngine.Object.Destroy(transfer);
        }
    }
}
