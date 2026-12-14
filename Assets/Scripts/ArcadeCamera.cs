using UnityEngine;
using V = UnityEngine.Vector3;
namespace PlushPanic
{
    public sealed class ArcadeCamera
    {
        public Camera Lens {get;private set;}
        public float Orbit;
        public bool High;
        public bool Reduced;
        public float Shake;
        float tilt,turn;
        V anchor;
        float distance;
        public ArcadeCamera(Transform parent)
        {
            Lens=ToyArt.Group(parent,"Prize cam",V.zero).gameObject.AddComponent<Camera>();
            Lens.tag="MainCamera";Lens.gameObject.AddComponent<AudioListener>();
            Lens.clearFlags=CameraClearFlags.SolidColor;
            Lens.backgroundColor=ToyArt.Hex("79cec9");
            Lens.nearClipPlane=.08f;Lens.farClipPlane=55;
            Lens.allowHDR=false;Lens.allowMSAA=true;
            Position(0,V.zero,0,true);
        }
        public void Position(float dt,V focus,float close,bool snap=false)
        {
            float ratio=Lens.aspect;
            float narrow=Mathf.Clamp01((1.55f-ratio)/.68f);
            if(Reduced){close=0;Shake=0;}
            var target=V.Lerp(new V(0,1.99f,.00f),focus+V.up*.39f,close*.76f);
            float far=13.19f;
            var wantTilt=(High?50:29)+narrow*6;
            float fov=2*Mathf.Atan(Mathf.Max(.294f, .492f/ratio))*Mathf.Rad2Deg;
            // A little extra vertical clearance keeps the front lip and the hanging claw in view.
            fov=Mathf.Min(fov,78);
            Lens.fieldOfView=fov;
            if(High)far*=1.11f;
            if(ratio<.7f)far*=.7f/ratio;
            float zoom=far*(1-.25f*close);
            float ease=snap?1:1-Mathf.Exp(-dt*7.8f);
            tilt=Mathf.Lerp(tilt,wantTilt,ease);turn=Mathf.Lerp(turn,Orbit,ease);
            distance=Mathf.Lerp(distance,zoom,ease);anchor=V.Lerp(anchor,target,ease);
            var rotation=Quaternion.Euler(tilt,turn,0);
            Lens.cullingMask=High || tilt>36f || close>.15f ? ~(1<<Cabinet.CanopyLayer) : ~0;
            var shake=new V(Mathf.Sin(Time.unscaledTime*96),Mathf.Cos(Time.unscaledTime*77),0)*Shake;
            Lens.transform.SetPositionAndRotation(anchor-rotation*V.forward*distance+shake,rotation);
            Shake=Mathf.Max(0,Shake-dt*.6f);
        }
        public V AimAt(Vector2 screen,float height=0)
        {
            var r=Lens.ScreenPointToRay(screen);
            return r.GetPoint((height-r.origin.y)/Mathf.Min(-.01f,r.direction.y));
        }
    }
}
