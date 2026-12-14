using System;

namespace PlushPanic
{
    // This class contains all the economy rules. It is also run without a scene by
    // the campaign simulation so the numbers exercised by the tests are the ones players get.
    [Serializable]
    public sealed class Run
    {
        public const int Grades=9, TicketsMax=18, LastRoom=Catalog.Rooms-1;
        public const float TicketPeriod=9f;
        public const int FeverCycle=18;
        public const int BellCost=7,InitialSeed=73352;
        [Serializable]
        public struct Slot {
            public int id,color; public float x,y,z,qx,qy,qz,qw;
        }
        [Serializable] public class Layout { public Slot[] slots; }
        public int savedRoom=-1;
        public Slot[] arrangement;
        public static readonly int[] Need={0,1,2,4,6,8};
        public static readonly float[] Size={.96f,1.11f,1.29f,1.53f,1.93f,2.53f};
        static readonly float[] Claw={1.07f,1.21f,1.38f,1.50f,1.7f,1.87f,2.09f,2.32f,2.72f};
        static readonly int[] Units={8,24,72,216,648,1944};
        static readonly int[] Values={10,13,16,22,29,39};
        // Early short-term wins, followed by the longer mid-cabinet arc.
        static readonly int[,] Prices={
            {2,7,14,24,35,44,53,62},
            {29,34,40,47,54,60,64,68},
            {39,47,52,58,65,70,75,81},
            {46,53,62,70,76,83,91,99},
            {57,66,72,79,86,93,99,107},
            {66,75,82,89,96,103,112,124}
        };
        static readonly int[] ModCost={16,13,19};
        public static readonly string[] ModNames={"Soft pads","Fast reel","Lucky thread"};
        public int format=2,coins,tickets=12,room,furthest,grade,totalCatches,drops,misses,perfects;
        public int chain,bestChain,contract,steps,taskId=-1,taskCount=3,ordersCompleted;
        public int magnet,sticky,rush,untilRush=FeverCycle,shuffles,layoutSeed=InitialSeed;
        public int[] counts=new int[Catalog.Count], discoveries=new int[Catalog.Count],
                    held=new int[Catalog.Count*3],mods=new int[3];
        public float timer,seconds;
        public int bells,sideCatches,nudges,wish=-1,offBeat,freeBuddies;
        public bool won,seenFinish,seenAlbum,muted,musicOff,steady,assist,highAngle,seenStarter,seenTrade;
        public int Grade=>room<furthest? Grades-1:grade;
        public int Level=>furthest*Grades+grade+1;
        public int Highest=>HighestFor(Grade);
        public static int HighestFor(int g)
        {
            for(int i=Need.Length-1;i>0;i--) if(g>=Need[i])return i;
            return 0;
        }
        public static int Required(int id)=>id==Catalog.Capsule?1:Catalog.Zone(id)*Grades+Need[Catalog.Rank(id)]+1;
        public bool CanFit(int id)=>id==Catalog.Capsule || Level>=Required(id);
        public float VisualSpan=>Claw[Grade];
        public float GripMargin=>.24f+.042f*mods[0]+.013f*Grade;
        public float Speed=>1+.048f*mods[1];
        public static int ReachCm(int zone,int g)=>(int)Math.Round(10*Math.Pow(2.8,zone)*Claw[g]);
        public static string Reach(int zone,int g)
        {
            int cm=ReachCm(zone,g);
            return cm<100?cm+" cm":(cm/100f).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+" m";
        }
        public static int Base(int zone,int slot)=>Units[zone]*Values[slot]/10;
        public int TopValue=>Base(room,Highest);
        public int MainValue=>Base(furthest,HighestFor(grade));
        public static int Value(int id,int variant)=>Base(Catalog.Zone(id),Catalog.Rank(id))*(variant==2?4:variant==1?2:1);
        public int UpgradeCost
        {
            get{
                if(grade>=Grades-1)return 0;
                int basis=MainValue*Prices[furthest,grade];
                return furthest==0 && grade<3?basis:(int)Math.Round(basis*1.155);
            }
        }
        public int ModPrice(int i)=>mods[i]>=6?0:Units[mods[i]]*ModCost[i];
        public bool ModAccess(int i)=>mods[i]<6 && mods[i]<=furthest;
        public int BagCount {get{int n=0;foreach(int c in held)n+=c;return n;}}
        public int BagPrice {get{int n=0;for(int i=0;i<held.Length;i++)n+=held[i]*Value(i/3,i%3);return n;}}
        public int RoomCount(int zone)
        {
            int n=0;for(int i=zone*Catalog.Slots;i<(zone+1)*Catalog.Slots;i++)if(counts[i]>0)n++;
            return n;
        }
        public int AlbumCount {get{int n=0;foreach(int c in counts)if(c>0)n++;return n;}}
        public bool FullAlbum=>AlbumCount==Catalog.Count;
        public int Variants {get{int n=0;foreach(int v in discoveries)for(int i=0;i<3;i++)n+=(v>>i)&1;return n;}}
        public const int Milestone=18;
        public bool HasStar(int zone)=>counts[Catalog.Star(zone)]>0;
        public bool RoomClear=>grade==Grades-1 && HasStar(furthest) && RoomCount(furthest)>=Math.Min(Catalog.Slots,Milestone);
        public bool NextReady=>!won && RoomClear && furthest<LastRoom;
        public bool CanGrow=>grade<Grades-1 && coins+BagPrice>=UpgradeCost;
        public int OrderReward=>TopValue*(taskId<0?2:3);
        public bool AtRisk(int id,float miss)
        {
            if(id==Catalog.Capsule||sticky>0)return false;
            float snug=Size[Catalog.Rank(id)]/VisualSpan;
            return miss>GripMargin+.52f*(1-snug);
        }

        public void AdvanceTime(float dt)
        {
            if(!won)seconds+=dt;
            if(tickets>=TicketsMax){timer=0;return;}
            timer+=dt;
            while(timer>=TicketPeriod&&tickets<TicketsMax){timer-=TicketPeriod;tickets++;}
        }
        public void GiveTickets(int n)=>tickets=Math.Min(TicketsMax,tickets+n);
        public bool Begin()
        {
            if(tickets<1)return false;
            tickets--;drops++;seenStarter=true;
            return true;
        }

        public void EndPull()
        {
            if(sticky>0)sticky--;
            if(magnet>0)magnet--;
            // The third consecutive off-beat pull earns a single two-prize grab.
            if(offBeat>=3){magnet++;freeBuddies++;offBeat=0;}
            if(rush>0)rush--;
            if(--untilRush<=0){
                rush=3;untilRush=FeverCycle;
            }
            layoutSeed=unchecked(layoutSeed*1664525+1013904223);
        }
        public int Miss()
        {
            // Spare change comes from the return tray, even on an empty drop.
            chain=0;misses++;offBeat++;
            int change=Math.Max(1,TopValue/2);
            coins+=change;
            EndPull();
            if(misses%2==0){sticky+=3;GiveTickets(1);}
            return change;
        }

        public struct Reward
        {
            public int pay,tickets,orderPay,sale,id,variant;
            public bool first,firstColor,order,cleared,finale,capsule,set,album;
        }

        public Reward Land(int id,int variant,bool perfect,bool bonus=false)
        {
            var r=new Reward{id=id,variant=variant};
            int price;
            bool wasClear=RoomClear;
            if(id==Catalog.Capsule){
                r.capsule=true;price=TopValue;r.tickets+=3;
            }else{
                r.first=counts[id]==0;r.firstColor=(discoveries[id]&(1<<variant))==0;
                counts[id]++;discoveries[id]|=1<<variant;
                r.set=r.first&&RoomCount(Catalog.Zone(id))==Catalog.Slots;
                r.album=r.set&&FullAlbum;
                if(wish==id)wish=-1;
                held[id*3+variant]++;
                price=Value(id,variant);
                r.sale=price;
            }
            if(!bonus){
                chain++;bestChain=Math.Max(chain,bestChain);
                if(perfect){perfects++;offBeat=0;}else offBeat++;
                if(chain%5==0)r.tickets++;
            }
            totalCatches++;
            int percent=25+Math.Min(chain-1,5)*4+(perfect?45:0);
            if(r.capsule)percent+=165;
            if(r.firstColor)percent+=50;
            if(rush>0)percent+=100;
            r.pay=Math.Max(1,price*percent/100);
            if(taskId==-1 || (taskId==-2 && perfect && !bonus) || taskId==id){
                if(++steps>=taskCount){
                    r.order=true;r.orderPay=OrderReward;
                    r.pay+=r.orderPay;r.tickets+=2;ordersCompleted++;
                    contract++;
                    NextOrder();
                }
            }
            coins+=r.pay;
            GiveTickets(r.tickets);
            r.cleared=!wasClear&&RoomClear;
            if(!won&&furthest==LastRoom&&RoomClear){won=true;r.finale=true;}
            if(r.album)r.finale=true;
            return r;
        }
        public void NextOrder()
        {
            steps=0;
            int kind=contract%5;
            if(kind==0){taskId=-1;taskCount=contract==0?3:6;}
            else if(kind==3){taskId=-2;taskCount=3;}
            else{
                int rank=kind==1?Highest:(contract*41+room*13)%(Highest+1);
                int start=(contract*17+room*13)%Catalog.Slots;
                for(int j=0;j<Catalog.Slots;j++){
                    int candidate=room*Catalog.Slots+(start+j)%Catalog.Slots;
                    if(Catalog.Rank(candidate)==rank){taskId=candidate;break;}
                }
                taskCount=kind==4?3:2;
            }
        }
        public string TaskLabel=>taskId==-1?"Catch any":taskId==-2?"Perfect squeezes":Catalog.Names[taskId];
        public void Visit(int zone)
        {
            if(zone<0||zone>furthest||room==zone)return;
            room=zone;wish=-1;arrangement=null;savedRoom=-1;layoutSeed=unchecked(layoutSeed+739);NextOrder();
        }
        public bool OpenNext()
        {
            if(!NextReady)return false;
            grade=0;furthest++;GiveTickets(8);Visit(furthest);return true;
        }
        public bool Grow()
        {
            if(grade>=Grades-1||coins<UpgradeCost)return false;
            coins-=UpgradeCost;grade++;seenTrade=true;return true;
        }
        public bool Improve(int i)
        {
            if(!ModAccess(i)||coins<ModPrice(i))return false;
            coins-=ModPrice(i);mods[i]++;return true;
        }
        public int SellBag()
        {
            int amount=BagPrice;
            Array.Clear(held,0,held.Length);
            coins+=amount;
            if(amount>0)seenTrade=true;
            return amount;
        }

        // The album records finds forever. Barter spends the cheapest loose prizes
        // first, even when they have come from different rooms or colorways.
        public int CostOf(int wanted,bool spend=false)
        {
            if(wanted<1||wanted>BagCount)return -1;
            int sum=0;
            var slots=spend?held:(int[])held.Clone();
            while(wanted>0){
                int best=-1,v=int.MaxValue;
                for(int i=0;i<slots.Length;i++)
                    if(slots[i]>0 && Value(i/3,i%3)<v){best=i;v=Value(i/3,i%3);}
                int take=Math.Min(wanted,slots[best]);
                sum+=take*v;slots[best]-=take;wanted-=take;
            }
            return sum;
        }
        public int PowerCost(int index)=>index==0?3:index==1?2:1;
        public bool Power(int index)
        {
            int cost=PowerCost(index);
            if(index<0||index>2||BagCount<cost)return false;
            CostOf(cost,true);
            if(index==0)magnet+=4;
            if(index==1)sticky+=6;
            if(index==2){arrangement=null;shuffles++;layoutSeed=unchecked(layoutSeed+12989);}
            return true;
        }
        public int RollColor(Random rng)
        {
            int r=rng.Next(1000);
            return r<18+mods[2]*5+(rush>0?83:0)?2:r<131+mods[2]*22+(rush>0?250:0)?1:0;
        }
        public string Duration=>TimeSpan.FromSeconds((int)seconds).ToString(seconds>=3600?@"h\:mm\:ss":@"m\:ss");
        public bool Valid()
        {
            return format==2 && tickets>=0 && tickets<=TicketsMax && grade>=0 && grade<Grades &&
                   room>=0 && room<=furthest && furthest<Catalog.Rooms && coins>=0 &&
                   counts?.Length==Catalog.Count&&discoveries?.Length==Catalog.Count&&held?.Length==Catalog.Count*3 &&
                   mods?.Length==3&&Array.TrueForAll(mods,v=>v>=0&&v<=Catalog.Rooms) &&
                   wish>=-1 && wish<Catalog.Count && taskId>=-2 && taskId<Catalog.Count && steps>=0 && steps<taskCount;
        }
    }
}
