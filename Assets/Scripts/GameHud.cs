using UnityEngine;
using UnityEngine.UI;
using System;
using static PlushPanic.ToyArt;

namespace PlushPanic
{
    public sealed partial class GameHud:CandyCanvas
    {
        Text tickets,coins,level,goalText,actionLabel,aimTitle,aimSub,bagTotal,collection,roomName,combo,status;
        Text popupText,bonusText,powerText;
        RectTransform aimBar,actionBar,meter,cursor,popup,chain,reward,notch,power,bagBadge,bonusBadge;
        CandyShape actionFill,titleBackground,alert;
        readonly CandyShape[] pips=new CandyShape[8];
        RawImage questIcon,rewardIcon,powerIcon;
        int lastTicket=-1,lastMoney=-1,lastLevel=-1,lastGrade=-1,lastTask=-5,
            lastCount=-1,lastBag=-1,lastCombo=-1,lastAlbum=-1,lastRoom=-1,lastSteps=-1,lastRush=-1;

        float rewardAge=10;
        Panel active;
        const TextAnchor Left=TextAnchor.MiddleLeft;
        const TextAnchor Right=TextAnchor.MiddleRight;
        int page=-1,inspected,dye;
        public GameHud(Arcade game):base(game)
        {
            SizeChanged();BuildHud();
        }
        public static string Money(int n)
        {
            if(n<100000)return n.ToString("N0",System.Globalization.CultureInfo.InvariantCulture);
            if(n<1000000)return (n/1000f).ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+"k";
            return (n/1000000f).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)+"m";
        }
        RectTransform Round(string image,float x,float y,float diameter,Action click,string fill=Pine)
        {
            var b=Button(board,null,x,y,diameter,diameter,fill,click,26,true);
            Icon(b,image,diameter*.174f,diameter*.184f,diameter*.65f);
            return b;
        }
        void ToPanel(Panel panel){game.ClickSound();game.Open(panel);}
        void BuildHud()
        {
            ClearBoard();
            lastTicket=lastMoney=lastLevel=lastGrade=lastCount=lastBag=lastCombo=lastAlbum=lastRoom=lastSteps=lastRush=-1;
            lastTask=-5;
            float x=L+22,y=T+19;
            bool narrow=R-L<1130;
            var token=Button(board,null,x,y,155,80,Pine,()=>ToPanel(Panel.Tokens),24,true);
            Icon(token,"ticket",12,6,68);
            tickets=Type(token,"",73,0,66,78,43,Milk,TextAnchor.MiddleCenter,true,true);
            var cash=Button(board,null,x+166,y,210,80,Pine,()=>ToPanel(Panel.Counter),24,true);
            Icon(cash,"coin",11,6,68);
            coins=Type(cash,"",76,1,115,76,39,Milk,TextAnchor.MiddleCenter,true,true);
            float wt=narrow?245:326;
            var claw=Button(board,null,R-113-wt,y,wt,80,Pine,()=>ToPanel(Panel.Counter),24,true);
            Icon(claw,"clasp",12,7,67);
            level=Type(claw,"",78,1,91,78,33,Milk,Left,true,true);
            float stepsX=163,stepsW=wt-stepsX-20;
            if(narrow){stepsX=159;stepsW=wt-174;}
            for(int j=0;j<pips.Length;j++)
                pips[j]=ShapeAt(claw,stepsX+j*(stepsW/8),27,stepsW/8-2,26,"114341",5,2);
            alert=ShapeAt(claw,wt-31,-1,30,30,Coral,15,2);
            Type(alert.rectTransform,"!",0,-2,30,29,23,Snow);
            Round("settings",R-101,y,79,()=>ToPanel(Panel.Settings));
            var quest=Button(board,null,x+2,y+92,307,53,"196459",()=>ToPanel(Panel.Help),18,false);
            questIcon=Icon(quest,"badge",8,3,47);
            goalText=Type(quest,"",61,0,228,52,22,Snow,Left);
            var room=Button(board,null,R-280,y+92,256,53,"196459",()=>ToPanel(Panel.Map));
            roomName=Type(room,"",13,-1,230,53,22,Snow);
            float baseY=B-133;
            var shop=Round("bag",L+23,baseY,109,()=>ToPanel(Panel.Counter));
            bagBadge=ShapeAt(shop,70,-5,48,36,Coral,19,2).rectTransform;
            bagTotal=Type(bagBadge,"",1,-1,45,36,22,Milk);
            var album=Round("book",L+146,baseY,109,()=>ToPanel(Panel.Album));
            collection=Type(ShapeAt(album,39,83,74,32,Teal,18,2).rectTransform,"",2,-1,70,32,18,Milk);
            Round("camera",L+268,baseY+23,79,game.ToggleCamera);
            actionBar=Button(board,null,R-314,baseY-7,292,116,Coral,game.Action,50,true);
            actionFill=actionBar.GetComponent<CandyShape>();
            actionLabel=Type(actionBar,"DROP",18,-1,256,114,64,Snow,TextAnchor.MiddleCenter,true,true);
            float failWidth=Mathf.Min(557,R-L-716);
            float infoY=B-111;
            if(narrow){failWidth=Mathf.Min(576,R-L-80);infoY=B-238;}
            aimBar=Box(board,"Target",C-failWidth/2,infoY,failWidth,89);
            titleBackground=ShapeAt(aimBar,0,0,failWidth,89,"163f41",35,2,.93f);
            aimTitle=Type(aimBar,"",15,3,failWidth-30,43,28,Milk);
            aimSub=Type(aimBar,"",15,42,failWidth-30,36,22,"b1eee1",TextAnchor.MiddleCenter,false);
            meter=Box(board,"Grip",C-failWidth/2,infoY-14,failWidth,98);
            ShapeAt(meter,0,0,failWidth,98,Pine,32,2);
            status=Type(meter,"",7,1,failWidth-14,49,25,Milk);
            ShapeAt(meter,28,55,failWidth-56,21,"0d373a",12);
            notch=ShapeAt(meter,30,54,114,23,Sunny,12).rectTransform;
            cursor=ShapeAt(meter,28,44,12,44,"fffdf6",7,2).rectTransform;
            chain=ShapeAt(board,R-235,baseY-74,198,47,"a34e36",24,2).rectTransform;
            combo=Type(chain,"",0,-1,198,48,25,Milk);
            power=ShapeAt(board,L+25,baseY-72,235,52,Pine,28,2).rectTransform;
            powerIcon=Icon(power,"magnet",6,3,45);
            powerText=Type(power,"",57,0,162,52,22,Snow,Left);
            bonusBadge=ShapeAt(board,C-132,T+28,264,62,"9e3f6c",31,1).rectTransform;
            bonusText=Type(bonusBadge,"",8,-2,248,62,26,Milk);
            float toastW=Mathf.Min(575f,R-L-96f);
            popup=ShapeAt(board,C-toastW/2,T+174,toastW,66,"134846",33,4,.99f).rectTransform;
            popupText=Type(popup,"",18,-1,toastW-36,66,28,Snow);
            reward=Box(board,"Win",0,0,91,91);
            rewardIcon=Icon(reward,"coin",0,0,91);
            reward.gameObject.SetActive(false);
            popup.gameObject.SetActive(false);meter.gameObject.SetActive(false);
        }
        public void Reward(int id,int variant,bool first)
        {
            rewardAge=0;SetIcon(rewardIcon,first?Catalog.Portrait(id,variant):Catalog.Icon("coin"));
        }
        void UpdateHud()
        {
            int money=state.coins,bag=state.BagCount,album=state.AlbumCount;
            if(lastTicket!=state.tickets){tickets.text=state.tickets.ToString();lastTicket=state.tickets;}
            if(lastMoney!=money){coins.text=Money(money);lastMoney=money;}
            if(lastBag!=bag){
                bagTotal.text=bag.ToString();bagBadge.gameObject.SetActive(bag>0);lastBag=bag;
            }
            if(lastAlbum!=album){collection.text=album+" / "+Catalog.Count;lastAlbum=album;}
            if(lastRoom!=state.room || lastLevel!=state.Level || lastGrade!=state.grade)
            {
                roomName.text=Catalog.RoomsList[state.room]+"  ·  "+(state.room+1)+"/6";
                level.text="LV "+state.Level;
                for(int i=0;i<8;i++)pips[i].color=Hex(state.grade>i?Lemon:"0e403d");
                lastLevel=state.Level;lastRoom=state.room;lastGrade=state.grade;
            }
            alert.gameObject.SetActive(state.CanGrow||state.NextReady);
            if(!state.steady && alert.gameObject.activeSelf)alert.transform.localScale=Vector3.one*(1+.10f*Mathf.Sin(game.Clock*5));
            if(lastTask!=state.taskId||lastSteps!=state.steps||lastCount!=state.taskCount)
            {
                SetIcon(questIcon,state.taskId<0?Catalog.Icon("badge"):state.taskId);
                goalText.text=state.TaskLabel+"   "+state.steps+"/"+state.taskCount;
                lastTask=state.taskId;lastSteps=state.steps;lastCount=state.taskCount;
            }
            if(lastCombo!=state.chain){
                chain.gameObject.SetActive(state.chain>=2);combo.text=state.chain+" in a row!";lastCombo=state.chain;
            }
            bool narrow=R-L<1130;
            if(lastRush!=state.rush){
                lastRush=state.rush;bonusBadge.gameObject.SetActive(lastRush>0);
                bonusText.text="STAR RUSH  x"+lastRush;
                if(narrow)Place(bonusBadge,C-132,T+180);
            }
            power.gameObject.SetActive(state.sticky+state.magnet>0);
            if(power.gameObject.activeSelf){
                SetIcon(powerIcon,Catalog.Icon(state.magnet>0?"magnet":"clasp"));
                powerText.text=state.magnet>0?"Buddy  x"+state.magnet+(state.sticky>0?"  + grip":""):"Sticky  x"+state.sticky;
            }
            bool lift=game.Phase==Motion.Lift;
            bool active=game.CanAim;
            var toy=game.Focus;
            bool blocked=active&&toy!=null&&!state.CanFit(toy.Id);
            meter.gameObject.SetActive(lift);aimBar.gameObject.SetActive(!lift);
            if(lift)
            {
                float w=meter.sizeDelta.x-56;
                notch.sizeDelta=new Vector2(w*game.Band*2,23);
                Place(notch,28+(game.Sweet-game.Band)*w,54);
                Place(cursor,22+game.Cursor*w,44);
                cursor.gameObject.SetActive(!game.Squeezed);
                status.text=game.Squeezed?(game.Perfect?"Perfect squeeze!  +45%":game.Wobbly?"Slipping!":"Holding on…"):
                    game.Wobbly?"Wobbling!  Squeeze on gold":"Squeeze on gold for a bonus";
                actionLabel.text=game.Squeezed?(game.Perfect?"NICE!":"OOPS"):"SQUEEZE";
                actionFill.color=Hex(game.Squeezed?(game.Perfect?Mint:Honey):"fc9c2e");
                actionLabel.fontSize=game.Squeezed?56:49;
            }
            else{
                string title,sub;
                if(!active){
                    title=game.Phase==Motion.Nudge?"Make some room!":game.Phase==Motion.Recover?(state.chain>0?"Prize delivered!":"Try another angle"):toy==null?"Reaching…":toy.Label;
                    sub=game.Phase==Motion.Descend||game.Phase==Motion.Clamp||game.Phase==Motion.Approach?
                        "Get ready to squeeze":"The claw returns automatically";
                }else if(state.tickets==0){
                    title="Out of tokens?";sub="Tap REFILL for 4 free plays";
                }else if(blocked){
                    title=toy.Label+"  •  LV "+Run.Required(toy.Id);
                    sub="Too big to lift  ·  Nudge it for free";
                }else if(game.HasHelp&&toy!=null&&toy.Id==0){
                    title="Grab the little duck!";
                    sub=Input.touchSupported?"Tap a toy, then tap DROP":"Click or use WASD  ·  Space to drop";
                }else if(state.NextReady){
                    title="Next cabinet ready!";sub="Open the map to move on";
                }else if(state.CanGrow&&!state.seenTrade){
                    title="Your first upgrade is ready";sub="Tap the bag to sell prizes and grow";
                }else if(toy==null){
                    title=game.RefillBusy?"Fresh prizes incoming!":"Aim over a prize";
                    sub=Input.touchSupported?"Tap a toy or drag to aim":"Click or drag  ·  WASD  ·  Space";
                }else{
                    title=toy.Label;
                    sub=toy.Capsule?"Bonus coins  +  3 tokens":game.Wobbly?"Loose grip  ·  Center the ring":
                        (toy.Variant==2?"Gilded":toy.Variant==1?"Sorbet":"Trade value")+"  ·  "+Money(Run.Value(toy.Id,toy.Variant))+" coins";
                }
                aimTitle.text=title;aimSub.text=sub;
                titleBackground.color=Hex(blocked?"803e36":"163f41",.94f);
                actionLabel.fontSize=active&&!blocked?64:52;
                actionLabel.text=!active?"•••":state.tickets==0?"REFILL":blocked?"NUDGE":"DROP";
                actionFill.color=Hex(!active?"ac8477":blocked?"d78762":Coral);
            }
        }
        public void Tick(float dt)
        {
            if(SizeChanged()){ClearPaper();BuildHud();Show(game.Menu);}
            ButtonTween(dt);
            rewardAge+=dt;
            if(game.InPlay){
                UpdateHud();
                bool show=game.MessageLife>0;
                popup.gameObject.SetActive(show);
                if(show){
                    popupText.text=game.Message;
                    if(game.MessageLife<.22f&&!state.steady)popup.localScale=Vector3.one*Mathf.SmoothStep(.16f,1,game.MessageLife/.22f);
                    else popup.localScale=Vector3.one;
                }
                reward.gameObject.SetActive(rewardAge<.91f&&!state.steady);
                if(reward.gameObject.activeSelf){
                    float u=rewardAge/.91f;
                    float h=Mathf.Lerp(B*.695f,T+58,u)-Mathf.Sin(u*Mathf.PI)*124;
                    Place(reward,L+W*.18f-46+(W*.184f-W*.18f)*u,h-47);
                    reward.localScale=Vector3.one*Mathf.Min(1,(1-u)*5);
                }
            }
        }
    }
}
