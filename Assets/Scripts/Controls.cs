using UnityEngine;
using V=UnityEngine.Vector3;

namespace PlushPanic
{
    public partial class Arcade
    {
        int owner=-7;
        Vector2 analogStart;
        V previous;
        void CancelPointers(){owner=-7;}
        void ReadControls(float dt)
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)){
                if(InPlay)Open(Panel.Settings);
                else hud.Back();
                return;
            }
            if(Input.GetKeyDown(KeyCode.B))Open(Menu==Panel.Counter?Panel.None:Panel.Counter);
            if(Input.GetKeyDown(KeyCode.Tab))Open(Menu==Panel.Album?Panel.None:Panel.Album);
            if(Input.GetKeyDown(KeyCode.M))Open(Menu==Panel.Map?Panel.None:Panel.Map);
            if(Input.GetKeyDown(KeyCode.H))Open(Menu==Panel.Help?Panel.None:Panel.Help);

            if(Input.touchCount>0)
            {
                for(int i=0;i<Input.touchCount;i++){
                    var touch=Input.GetTouch(i);
                    if(touch.phase==TouchPhase.Began)Press(touch.fingerId,touch.position);
                    else if(touch.phase==TouchPhase.Moved)Drag(touch.fingerId,touch.position);
                    else if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled)
                        Release(touch.fingerId);
                }
            }
            else {
                Vector2 pos=Input.mousePosition;
                if(Input.GetMouseButtonDown(0))Press(-1,pos);
                else if(Input.GetMouseButton(0))Drag(-1,pos);
                else if(Input.GetMouseButtonUp(0))Release(-1);
            }
            if(!InPlay)return;
            if(Input.GetKeyDown(KeyCode.C))ToggleCamera();
            if(CanAim){
                float x=(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)-
                    (Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0);
                float z=(Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W)?1:0)-
                    (Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S)?1:0);
                float speed=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?1.8f:5.1f;
                if(x!=0||z!=0)goal=PrizeBed.Limit(goal+Quaternion.Euler(0,cam.Orbit,0)*new V(x,0,z).normalized*(speed*dt),.15f);
                int orbit=(Input.GetKey(KeyCode.E)?1:0)-(Input.GetKey(KeyCode.Q)?1:0);
                if(Input.GetMouseButton(1))cam.Orbit+=Input.GetAxisRaw("Mouse X")*.81f;
                cam.Orbit=Mathf.Clamp(cam.Orbit+dt*orbit*34,-13f,13f);
            }
            if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return))Action();
        }
        void Release(int pointer){if(owner==pointer)owner=-7;}
        void Press(int pointer,Vector2 screen)
        {
            if(hud.ModelHit(screen)){owner=pointer;analogStart=screen;return;}
            if(hud.Press(screen))return;
            if(!CanAim||!InPlay)return;
            owner=pointer;analogStart=screen;
            float best=1.04f;
            Prize found=bed.At(cam.Lens.ScreenPointToRay(screen));
            if(found==null)foreach(var item in bed.Toys)
            {
                if(!item.Available)continue;
                var center=Project(item.P);
                var extent=(Project(item.P+cam.Lens.transform.right*item.Radius)-center).magnitude;
                var delta=center-screen;
                float d=delta.magnitude/Mathf.Max(17,extent*1.15f);
                if(d<best){found=item;best=d;}
            }
            if(found!=null){
                var point=cam.AimAt(screen,found.P.y);
                // A direct tap on the toy feels precise, but grazing its edge still wobbles.
                goal=V.Lerp(found.P,point,State.assist?.09f:.37f);
            }
            else goal=cam.AimAt(screen);
            goal.y=0;goal=PrizeBed.Limit(goal,.15f);
            previous=goal;
        }
        void Drag(int pointer,Vector2 point)
        {
            if(owner!=pointer)return;
            if(Menu==Panel.Inspect){
                var delta=(point-analogStart)*(313f/Screen.height);
                yaw-=delta.x;pitch=Mathf.Clamp(pitch+delta.y,-88,88);
                analogStart=point;
                return;
            }
            if(!CanAim||!InPlay)return;
            Vector2 dif=point-analogStart;
            if(dif.sqrMagnitude<4)return;
            float ratio=Mathf.Max(.7f,1.69f/cam.Lens.aspect);
            var movement=new V(dif.x,0,dif.y*(cam.High?1.25f:1.9f))*ratio*(6.31f/Screen.height);
            goal=PrizeBed.Limit(previous+Quaternion.Euler(0,cam.Orbit,0)*movement,.15f);
        }
    }
}
