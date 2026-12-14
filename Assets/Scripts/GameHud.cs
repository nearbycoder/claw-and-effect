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
        RectTransform secondPower;
        int lastSticky=-1,lastMagnet=-1;
        RectTransform aimBar,actionBar,meter,cursor,popup,chain,reward,notch,power,bagBadge,bonusBadge;
        CandyShape actionFill,titleBackground,alert;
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

        Text goalCount,roomCount,stickyLeft;
        RectTransform bellPin,costTag,arrows,focusFrame,perfect,roomPlate;
        RawImage focusIcon;
        CandyShape plaque;
        readonly RectTransform[] lights=new RectTransform[8];
        RectTransform moneyRoot,ticketRoot,orderStrip;
        float moneyFlash=1,ticketFlash=1;
        int lastTarget=-2;
        bool slim,portrait;

        void ToPanel(Panel panel){game.ClickSound();game.Open(panel);}
        void BuildHud()
        {
            ClearBoard();
            lastTicket=lastMoney=lastLevel=lastGrade=lastCount=lastBag=lastCombo=lastAlbum=lastRoom=lastSteps=lastRush=-1;
            lastTask=-5;lastTarget=-2;
            lastSticky=lastMagnet=-1;
            slim=R-L<1170;portrait=slim&&B-T>1410;
            if(portrait)PortraitBooth();
            Scoreboard();
            Dock();
            TargetTag();
            Notices();
        }
        void PortraitBooth()
        {
            // In a tall browser the cabinet occupies the middle of the glass.
            float top=Mathf.Min(Y-424,T+314),h=B-(Y+432);
            if(top>T+229){
                var brand=Trim(board,Finish.Ribbon,C-296,top-36,592,102,Cherry,"ffba75",0,1,2);
                Big(brand,"Claw & Effect",58,1,476,92,63,Snow,TextAnchor.MiddleCenter,Merlot);
                Pin(brand,"badge",3,3,76,true,13);Pin(brand,"badge",515,0,76,true,-14);
                Stars(board,L+57,top-16,35);Stars(board,R-121,top+4,38);
            }
            float deck=Mathf.Max(312,h);
            Trim(board,Finish.Dots,-9,H-deck, W+18,deck+16,"0d484c","268876",38);
            Trim(board,Finish.Tape,-5,H-deck+7,W+10,17,"60bfa7","359b8f",2);
            if(deck>448){
                for(int side=0;side<2;side++)
                    for(int n=0;n<4;n++)
                        Trim(board,Finish.Inset,C+(side==1?184:-341),B-386+n*13,157,9,"35967f","135c58",5);
                Pin(board,"clasp",C-55,B-410,110,false);
            }
        }
        RectTransform Dial(string name,float x,float y,float w,float h,string face,Action open)
        {
            var r=Box(board,name,x,y,w,h);
            ShapeAt(r,1,3,w,h+2,"7d432b",h*.5f,2);
            ShapeAt(r,0,0,w,h,face,h*.5f,1);
            Tap(r,open);return r;
        }
        void Scoreboard()
        {
            float x=L+25,y=T+19,scale=slim? .9f:1;
            var cashPanel=Box(board,"Till",x,y,0,0);
            cashPanel.localScale=Vector3.one*scale;
            for(int i=0;i<2;i++)
                Trim(cashPanel,Finish.Plunger,55+234*i,66,15,54,"f6bf54",Caramel,7);
            ticketRoot=Dial("Tokens",0,0,179,78,Pine,()=>ToPanel(Panel.Tokens));
            ticketRoot.SetParent(cashPanel,false);
            Pin(ticketRoot,"ticket",-15,-5,91,true,3);
            tickets=Big(ticketRoot,"",66,-2,70,76,44,Snow,TextAnchor.MiddleCenter,Navy);
            bellPin=Pin(ticketRoot,"ui_bell",127,18,59,true,-7).rectTransform;
            moneyRoot=Dial("Coins",201,0,202,78,Pine,()=>ToPanel(Panel.Counter));
            moneyRoot.SetParent(cashPanel,false);
            Pin(moneyRoot,"coin",-9,-5,88,false);
            coins=Big(moneyRoot,"",76,-2,109,76,42,Snow,TextAnchor.MiddleCenter,Navy);

            orderStrip=Trim(cashPanel,Finish.Ticket,0,95,336,65,Paper,"ecbe75",15,1,-1);
            Tap(orderStrip,()=>ToPanel(Panel.Help));
            questIcon=Icon(orderStrip,"badge",1,-3,72);
            goalText=Big(orderStrip,"",71,0,174,61,25,Ink,Left);
            var tag=ShapeAt(orderStrip,244,10,72,43,Sea,22,2).rectTransform;
            goalCount=Big(tag,"",1,-1,70,42,23,Snow);

            float width=slim?287:346;
            var rig=Box(board,"Claw rack",R-23-scale*(width+104),y,0,0);
            rig.localScale=Vector3.one*scale;
            var claw=Dial("Upgrade",0,0,width,78,Pine,()=>ToPanel(Panel.Counter));
            claw.SetParent(rig,false);
            Pin(claw,"clasp",-11,-8,101,true,4);
            level=Big(claw,"",83,-2,92,76,34,Snow,Left,Navy);
            float stepsX=173,stepsW=width-stepsX-20;
            Trim(claw,Finish.Inset,stepsX-3,20,stepsW+6,38,"166461","062f33",16);
            for(int j=0;j<8;j++){
                float segment=stepsW/8;
                Trim(claw,Finish.Plunger,stepsX+j*segment,25,segment-2,28,"217269","0f4843",6);
                lights[j]=Trim(claw,Finish.Plunger,stepsX+j*segment,24,segment-1,30,"ffd440","c4731e",6);
            }
            alert=Art(claw,Finish.Seal,width-36,-11,49,49,Cherry,Lemon,25);
            Big(alert.rectTransform,"!",0,-4,48,50,30,Snow,TextAnchor.MiddleCenter,Merlot);
            var settings=Dial("Pause",width+21,-1,82,82,Sea,()=>ToPanel(Panel.Settings));
            settings.SetParent(rig,false);
            Pin(settings,"settings",5,3,74,false);
            roomPlate=Box(rig,"Tour",width-210,93,311,67);
            Tap(roomPlate,()=>ToPanel(Panel.Map));
            plaque=Art(roomPlate,Finish.Cloth,0,0,311,67,Sea,"8fdbcc",26);
            Pin(roomPlate,"ui_map",-13,-9,84,true,5);
            roomName=Big(roomPlate,"",63,1,185,61,25,Snow,TextAnchor.MiddleCenter,Navy);
            roomCount=Big(roomPlate,"",251,2,45,60,22,Sunny);
        }
        RectTransform Club(string icon,string label,float x,float y,string fill,Action open)
        {
            var key=Dial(label,x,y,117,117,fill,open);
            Pin(key,icon,2,-15,114,true,icon=="book"?-3:4);
            var ribbon=Trim(key,Finish.Ribbon,-6,80,129,40,icon=="book"?Plum:"ad433c",Paper,1,1,3);
            Big(ribbon,label,12,-2,104,41,23,Snow,TextAnchor.MiddleCenter,"542e3d");
            return key;
        }
        void Dock()
        {
            float baseY=B-159;
            var shop=Club("bag","SHOP",L+25,baseY,Sea,()=>ToPanel(Panel.Counter));
            bagBadge=ShapeAt(shop,77,-6,49,39,Cherry,20,4).rectTransform;
            bagTotal=Big(bagBadge,"",3,-1,43,39,23,Milk);
            var album=Club("book","ALBUM",L+161,baseY,"407683",()=>ToPanel(Panel.Album));
            var stamps=Trim(album,Finish.Ticket,9,115,99,32,"ffeab7","efc684",8);
            collection=Big(stamps,"",4,-1,91,32,18,Ink);
            var camera=Dial("View",L+297,baseY+20,87,87,Sea,game.ToggleCamera);
            Pin(camera,"camera",0,-3,87,true,-5);
            float w=slim?352:316;
            actionBar=Box(board,"Grab",R-27-w,baseY+2,w,125);
            Tap(actionBar,game.Action);
            ShapeAt(actionBar,-2,4,w+4,125,Cocoa,62,2);
            ShapeAt(actionBar,0,0,w,126,"ffb963",63,1);
            actionFill=Art(actionBar,Finish.Plunger,9,8,w-18,107,Cherry,"b9303b",54);
            ShapeAt(actionBar,w*.24f,15,w*.52f,4,Snow,2,0,.37f);
            arrows=Box(actionBar,"Down",32,37,46,47);
            Trim(arrows,Finish.Chevron,0,-1,46,24,"ffddb0",Paper,0);
            Trim(arrows,Finish.Chevron,0,20,46,24,Snow,Paper,0);
            actionLabel=Big(actionBar,"DROP",75,1,w-100,108,74,Snow,TextAnchor.MiddleCenter,Merlot);
            costTag=Trim(actionBar,Finish.Ticket,w-101,-14,90,42,"ffe189","edaf45",10,1,-6);
            Pin(costTag,"ticket",4,-3,49,false);
            Big(costTag,"1",47,0,28,41,28,Cocoa);
        }
        void TargetTag()
        {
            float w=slim?Mathf.Min(720,R-L-104):Mathf.Min(581,R-L-778);
            float x=C-w*.5f+(slim?0:24),y=B-(slim?304:134);
            aimBar=Box(board,"Target",x,y,w,106);
            titleBackground=Art(aimBar,Finish.Cloth,0,0,w,106,"133f46","7ec6b9",32,.99f);
            focusFrame=ShapeAt(aimBar,-10,0,107,107,"ffe289",54,1).rectTransform;
            focusIcon=Icon(focusFrame,0,6,4,95);
            aimTitle=Big(aimBar,"",103,9,w-125,50,33,Milk,TextAnchor.MiddleCenter,Navy);
            aimSub=Type(aimBar,"",107,55,w-136,37,23,"baf3e6");
            meter=Box(board,"Grip",x,y-11,w,118);
            Trim(meter,Finish.Cloth,0,0,w,118,"123e4b","7dc6c3",34);
            status=Big(meter,"",16,8,w-32,49,29,Milk,TextAnchor.MiddleCenter,Navy);
            Trim(meter,Finish.Inset,25,60,w-50,37,"216775","0b2832",19);
            for(int i=1;i<20;i++)ShapeAt(meter,32+(w-64)*i*.05f,72,2,11,"54948d",2);
            notch=Trim(meter,Finish.Plunger,32,63,104,31,"ffcf3c","c37316",14);
            cursor=ShapeAt(meter,24,53,19,50,Snow,9,4).rectTransform;
            ShapeAt(cursor,6,9,7,30,Cherry,4);
            perfect=Box(meter,"Perfect",0,0,60,60);
            Pin(perfect,"badge",0,0,60,true,-5);
        }
        void Notices()
        {
            float bottom=B-(slim?391:233);
            chain=Trim(board,Finish.Ribbon,R-290,bottom,250,54,"b84042",Sunny,0,1,3);
            combo=Big(chain,"",20,-1,210,54,26,Milk,TextAnchor.MiddleCenter,Merlot);
            power=Trim(board,Finish.Cloth,L+25,bottom,244,60,Plum,"e0baff",25);
            powerIcon=Pin(power,"double",-12,-15,87);
            powerText=Big(power,"",71,0,161,58,25,Snow,Left);
            secondPower=Box(power,"Sticky",124,0,111,60);
            Pin(secondPower,"cushion",0,-5,68);
            stickyLeft=Big(secondPower,"",60,0,52,58,25,Snow,Left);
            float width=slim?288:Mathf.Clamp(R-L-955,213,288);
            float offset=slim?0:Mathf.Clamp((1350-R+L)*.36f,0,31);
            bonusBadge=Trim(board,Finish.Ribbon,C-width*.5f-offset,T+(slim?196:27),width,67,"b83d6e",Sunny,0);
            bonusText=Big(bonusBadge,"",27,-1,width-54,68,28,Milk,TextAnchor.MiddleCenter,"771945");
            float w=Mathf.Min(600f,R-L-96f);
            popup=Trim(board,Finish.Ticket,C-w*.5f,T+(slim?274:192),w,73,Paper,"f8c55e",20);
            Pin(popup,"badge",-13,-7,79,true,6);
            popupText=Big(popup,"",59,-1,w-91,73,28,Cocoa);
            reward=Box(board,"Win",0,0,92,92);
            rewardIcon=Icon(reward,"coin",0,0,92);
            Stars(reward,61,0,22);
            reward.gameObject.SetActive(false);
            popup.gameObject.SetActive(false);meter.gameObject.SetActive(false);
        }
        public void Reward(int id,int variant,bool first)
        {
            rewardAge=0;SetIcon(rewardIcon,first?Catalog.Portrait(id,variant):Catalog.Icon("coin"));
        }

        void SetAction(string label,string face,int size,bool chevrons=false,bool showCost=false)
        {
            size*=TextScale;
            if(actionLabel.text!=label||actionLabel.fontSize!=size||arrows.gameObject.activeSelf!=chevrons){
                actionLabel.text=label;
                actionLabel.fontSize=actionLabel.resizeTextMaxSize=size;
                var area=actionLabel.rectTransform;
                float width=actionBar.sizeDelta.x-(chevrons?100:35);
                area.sizeDelta=new Vector2(width,108)*TextScale;
                area.anchoredPosition=new Vector2((chevrons?75:17)+width*.5f,-55);
                arrows.gameObject.SetActive(chevrons);
                var shadow=actionLabel.GetComponent<Shadow>();
                shadow.effectColor=Hex(Lip(face));
            }
            actionFill.color=Hex(face);actionFill.secondary=Hex(Lip(face));
            costTag.gameObject.SetActive(showCost);
        }
        void CountPulse(RectTransform counter,ref float clock,float dt)
        {
            if(clock>.28f)return;
            clock+=dt;
            float n=clock>.28f||state.steady?0:Mathf.Sin(Mathf.PI*clock/.28f);
            counter.localScale=Vector3.one*(1+.09f*n);
        }
        void UpdateHud(float dt)
        {
            int money=state.coins,bag=state.BagCount,album=state.AlbumCount;
            if(lastTicket!=state.tickets){
                tickets.text=state.tickets.ToString();
                if(lastTicket>=0)ticketFlash=0;
                lastTicket=state.tickets;
                bellPin.GetComponent<RawImage>().color=state.tickets>Run.BellCost?Color.white:Hex("bbbdbe");
            }
            if(lastMoney!=money){
                coins.text=Money(money);
                if(lastMoney>=0)moneyFlash=0;
                lastMoney=money;
            }
            CountPulse(moneyRoot,ref moneyFlash,dt);CountPulse(ticketRoot,ref ticketFlash,dt);
            float jingle=!state.steady&&state.tickets==Run.TicketsMax?10*Mathf.Sin(game.Clock*5):0;
            Tilt(bellPin,-7+jingle);
            if(lastBag!=bag){
                bagTotal.text=bag.ToString();bagBadge.gameObject.SetActive(bag>0);lastBag=bag;
            }
            if(lastAlbum!=album){collection.text=album+" / "+Catalog.Count;lastAlbum=album;}
            if(lastRoom!=state.room || lastLevel!=state.Level || lastGrade!=state.grade)
            {
                int room=state.room;
                roomName.text=Catalog.RoomsList[room];roomCount.text=(room+1)+"/6";
                plaque.secondary=Hex(Tide[room]);plaque.color=Hex(Inked[room]);
                plaque.SetVerticesDirty();
                level.text="LV "+state.Level;
                for(int i=0;i<8;i++)lights[i].gameObject.SetActive(state.grade>i);
                lastLevel=state.Level;lastRoom=room;lastGrade=state.grade;
            }
            alert.gameObject.SetActive(state.CanGrow||state.NextReady);
            if(alert.gameObject.activeSelf)alert.transform.localScale=Vector3.one*(state.steady?1:1+.1f*Mathf.Sin(game.Clock*5));
            if(lastTask!=state.taskId||lastSteps!=state.steps||lastCount!=state.taskCount)
            {
                SetIcon(questIcon,state.taskId<0?Catalog.Icon("badge"):state.taskId);
                goalText.text=state.TaskLabel;
                goalCount.text=state.steps+"/"+state.taskCount;
                lastTask=state.taskId;lastSteps=state.steps;lastCount=state.taskCount;
            }
            if(lastCombo!=state.chain){
                chain.gameObject.SetActive(state.chain>=2);combo.text=state.chain+" in a row!";lastCombo=state.chain;
            }
            if(lastRush!=state.rush){
                lastRush=state.rush;bonusBadge.gameObject.SetActive(lastRush>0);
                bonusText.text="STAR RUSH  ×"+lastRush;
            }
            power.gameObject.SetActive(state.sticky+state.magnet>0);
            if(power.gameObject.activeSelf&&(lastSticky!=state.sticky||lastMagnet!=state.magnet)){
                lastSticky=state.sticky;lastMagnet=state.magnet;
                bool both=state.sticky>0&&state.magnet>0;
                secondPower.gameObject.SetActive(both);
                SetPin(powerIcon,state.magnet>0?"double":"cushion");
                powerText.text=both?"×"+state.magnet:state.magnet>0?"Buddy  ×"+state.magnet:"Sticky  ×"+state.sticky;
                if(both)stickyLeft.text="×"+state.sticky;
            }
            bool lift=game.Phase==Motion.Lift;
            bool active=game.CanAim;
            var toy=game.Focus;
            bool blocked=active&&toy!=null&&!state.CanFit(toy.Id);
            meter.gameObject.SetActive(lift);aimBar.gameObject.SetActive(!lift);
            if(lift)
            {
                float w=meter.sizeDelta.x-64;
                notch.sizeDelta=new Vector2(w*game.Band*2,31);
                Place(notch,32+(game.Sweet-game.Band)*w,63);
                Place(cursor,22.5f+game.Cursor*w,53);
                cursor.gameObject.SetActive(!game.Squeezed);
                perfect.gameObject.SetActive(game.Perfect&&game.Squeezed);
                Place(perfect,2+game.Sweet*w,48);
                status.text=game.Squeezed?(game.Perfect?"Perfect squeeze!   +45%":game.Wobbly?"Slipping!":"Holding on…"):
                    game.Wobbly?"Wobbling!   Squeeze on gold":"Squeeze on gold for a bonus";
                if(game.Squeezed)SetAction(game.Perfect?"NICE!":"OOPS",game.Perfect?Mint:Honey,56);
                else SetAction("SQUEEZE","f79530",56);
            }
            else{
                int key=toy==null?Catalog.Icon("clasp"):Catalog.Portrait(toy.Id,toy.Variant);
                if(lastTarget!=key){SetIcon(focusIcon,key);lastTarget=key;}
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
                    sub=Input.touchSupported?"Tap a toy, then tap DROP":"Click or WASD  ·  Space to drop";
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
                titleBackground.color=Hex(blocked?"863e36":"133f46");
                if(!active)SetAction("•••","b08576",54);
                else if(state.tickets==0)SetAction("REFILL",Sea,57);
                else if(blocked)SetAction("NUDGE","e58440",59);
                else SetAction("DROP",Cherry,74,true,true);
            }
        }
        public void Tick(float dt)
        {
            if(SizeChanged()){
                game.FitCamera();ClearPaper();BuildHud();Show(game.Menu);
            }
            ButtonTween(dt);AnimateSheet(dt);
            rewardAge+=dt;
            if(game.InPlay){
                UpdateHud(dt);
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
