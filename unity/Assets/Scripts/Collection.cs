using System;

namespace Betchu
{
    public partial class Play
    {
        int bagPage, drawKind, gearId, drawPage;
        bool duplicate;
        static readonly string[] DrawNames = { "일반", "고급", "전설" };
        static readonly int[] TierColors = { 0xE7EEE8, 0xD5EFFF, 0xEBDFFF, 0xFFE2A8, 0xFFD8DF, 0xD3F8E1 };

        void Profile()
        {
            Player p=Me;
            int stage=Stage(p);
            Header("내 배츄",true);
            Card(16,88,388,204,Tint[p.species]);
            Pet(p.species,stage,14,94,182,true);
            L(p.name,199,107,186,34,22);
            L(Species[p.species]+"  ·  "+Stages[stage],200,145,181,23,15,Grey);
            if(stage==4) {
                Img(Keys[p.species]+"_badge",198,172,28);
                L(Titles[p.species],231,172,154,28,14);
            }
            int next=Rules.NeedXp(p);
            L("LV."+p.level,200,203,57,25,15);
            T(next==0?"최고 레벨":p.xp+" / "+next+" XP",258,203,125,25,13,Grey,1);
            Bar(200,232,181,9,next==0?1:p.xp,Math.Max(1,next),Green);
            L("HP  "+Rules.Hp(p)+"     ATK  "+Rules.Atk(p),200,251,181,23,14);

            Card(16,305,388,105);
            L("인정 성공  "+p.successes+"회",33,317,194,31,18);
            if(Soft("성장 도감",265,315,122,37))OpenAlbum();
            int goal=p.successes<20?20:p.successes<40?40:p.successes<60?60:80;
            string milestone=!p.hatched?"첫 성공으로 알을 깨워 보세요.":
                p.successes>=80?"80회 달성 기록을 남겼어요!":
                (goal==20?"중간 성장":goal==40?"최종 진화":goal==60?"오라 · 칭호 · 장신구":"80회 달성 기록")+"까지 "+(goal-p.successes)+"회";
            Bar(33,361,354,10,p.successes,goal);
            L(milestone,33,376,352,25,14,Grey,false);

            Card(16,423,388,126);
            string[] fields={"배츄","전투력","연승","주간 성장"};
            for(int i=0;i<4;i++)T(fields[i],28+i*92,434,88,23,13,Grey);
            for(int row=0;row<2;row++) {
                Player pet=row==0?p:Partner;
                int power=Rules.Power(pet),y=463+row*37;
                if(row==0)Box(25,y-1,370,34,Mint,12);
                T(pet.name,30,y,86,31,14);
                T(power.ToString("N0"),121,y,86,31,15,Green);
                T(pet.streak+"회",213,y,86,31,14);
                T((power-pet.weekPower).ToString("+0;-0;0"),305,y,86,31,14);
            }
            L("장착 장비",23,560,200,34,17);
            T("슬롯을 눌러 관리해요",185,560,211,34,13,Grey,1,false);
            for(int i=0;i<3;i++) {
                int id=p.equipped[i],x=16+i*132;
                Card(x,600,124,101,id<0?White:TierColors[Gear.Items[id].tier],17);
                T(Gear.Slots[i],x+4,604,116,22,12,Grey);
                if(id>=0)Img("gear"+id,x+39,627,46);
                else T("+",x+4,625,116,46,26,Green);
                T(id<0?"장비 고르기":Gear.Items[id].name,x+5,674,114,22,13);
                if(Hit(x,600,124,101)) {
                    if(id<0) {Go("bag");bagPage=i;}
                    else {gearId=id;Go("item");}
                }
            }
        }

        void Boss()
        {
            bool won=g.bossDone&&g.bossWon;
            bool weekend=g.practice||Rules.Weekend();
            int total=g.bossDone?g.bossPower:Rules.Power(Me)+Rules.Power(Partner);
            Sky(-36);
            if(!won) {
                Box(0,69,420,370,0x425479,0,85);
                Img("cloud",138,87+Bob(0,6),144);
                if(!still)for(int i=0;i<14;i++) {
                    int y=196+(int)((time*95+i*37)%143);
                    Box(17+i*29,y,3,12,White,1,146);
                }
            } else {
                for(int i=0;i<6;i++)Img("glint",32+i*66,119+(i%3)*21+Bob(i,5),22);
                Img("heart",177,150+Bob(),66);
            }
            Header("먹구름 걷어 내기");
            Badge(g.practice?"연습":"주말 협동",304,22,98,Gold,Ink);
            for(int i=0;i<2;i++) {
                Player p=g.players[i];
                Pet(p.species,Stage(p),21+i*190,204,184,true);
                bool joined=g.bossFirst==i||g.bossDone;
                Badge(p.name+(joined?"  ·  참여":"  ·  대기"),31+i*190,385,168,joined?Mint:Sheet,joined?Green:Ink);
            }
            Card(14,427,392,273,Sheet,26);
            L(g.bossDone?(won?"맑은 하늘을 되찾았어요!":"구름이 조금 남았어요"):"이번 주 케미",34,440,250,34,19);
            Badge(g.chemistry+" / 10",290,444,96,0xFFE1E3,0x994554);
            for(int i=0;i<10;i++)Box(35+i*35,489,32,12,i<g.chemistry?0xED8192:0xE9E5DF,6);
            string strength=g.bossDone?"도전 전투력":"합산 전투력";
            L(strength,34,515,164,24,14,Grey);
            T("필요 전투력",228,515,158,24,14,Grey,1);
            L(total.ToString("N0"),34,539,164,36,23,total>=g.bossTarget?Green:Ink);
            T(g.bossTarget.ToString("N0"),228,539,158,36,23,Ink,1);
            string tip=g.bossDone?(won?"두 사람 모두 일반 뽑기권을 1장씩 받았어요.":"잃은 코인은 없어요. 장비를 갖추고 다시 만나요!"):
                g.chemistry<10?"일반 약속을 "+(10-g.chemistry)+"번 더 정산하면 케미가 가득 차요.":
                !weekend?"토요일과 일요일에만 도전할 수 있어요. 한국 시간 기준이에요.":
                "두 번째 참여 시 전투력을 합쳐요. 성공하면 각자 뽑기권 1장!";
            Info(tip,587,14);
            if(g.bossDone) {
                if(g.practice) {
                    if(Btn("다음 연습 주 시작",33,630,354,51))
                        Ask("새로운 주를 시작할까요?","배츄의 성장과 장비는 유지돼요.\n이번 주 케미는 0부터 다시 모아요.","다음 주",()=>Done(Rules.ResetBoss(g)));
                } else if(Btn("이번 주 도전 완료  ·  마당으로",33,630,354,51))Go("home");
            } else if(g.chemistry<10) {
                if(Btn("약속 보러 가기",33,630,354,51)){history=false;Go("quests");}
            } else if(!weekend) {
                if(Btn("주말을 준비하며 장비 고르기",33,630,354,51))Go("bag");
            } else if(g.bossFirst==g.turn) {
                if(Btn("상대에게 건네기",33,630,354,51))Pass(null,true);
            } else if(Btn(g.bossFirst<0?"먼저 참여하기":"함께 도전하기",33,630,354,51)) {
                if(g.bossFirst<0) {if(Done(Rules.JoinBoss(g)))Pass(null,true);}
                else Ask("두 배츄의 힘을 합칠까요?","합산 "+total+"  /  목표 "+g.bossTarget+"\n이번 주에 한 번만 도전할 수 있어요.\n목표에 못 미쳐도 잃는 것은 없어요.","도전하기",()=>{
                    if(Done(Rules.JoinBoss(g))&&g.bossWon)Spark();
                });
            }
        }

        void DrawGear(bool ticket)
        {
            Player p=Me;
            int id=Gear.Draw(p,drawKind,ticket);
            if(id<0){Tell(ticket?"사용 가능한 뽑기권이 없어요.":"츄코인이 부족해요.");return;}
            gearId=id;
            duplicate=p.shards[id]>0;
            Save();Go("loot");Spark();
        }

        void Bag()
        {
            Header("배츄 가방",true);
            Card(16,87,388,242,Sheet);
            L("장비 뽑기",32,99,149,38,20);
            if(Soft("확률 · 기록",264,99,121,38)) {drawPage=0;Go("odds");}
            for(int i=0;i<3;i++)
                if(Tab(DrawNames[i],31+i*121,148,115,drawKind==i))drawKind=i;
            Info(Gear.Rates[drawKind],194,15,Ink);
            Info(Gear.Pity(Me,drawKind)+"   ·   "+Gear.Version,220,13);
            bool ticket=drawKind==0&&Me.tickets>0;
            if(ticket) {
                if(Soft("뽑기권 "+Me.tickets+"장 사용 가능",32,258,162,52))DrawGear(true);
            } else T("일반권 "+Me.tickets+"장",32,258,150,52,15,Grey);
            if(Btn(Gear.Prices[drawKind].ToString("N0")+" C  뽑기",202,258,185,52,Gold,Ink))
                Ask(DrawNames[drawKind]+" 뽑기",Gear.Rates[drawKind]+"\n"+Gear.Pity(Me,drawKind)+"\n같은 장비가 나오면 조각으로 바뀌어요.",Gear.Prices[drawKind]+" C 사용",()=>DrawGear(false));
            for(int i=0;i<3;i++)if(Tab(Gear.Slots[i],16+132*i,346,124,bagPage==i,43))bagPage=i;
            for(int i=0;i<8;i++) {
                int id=bagPage*8+i,x=16+(i%4)*99,y=401+(i/4)*102;
                Gear.Item item=Gear.Items[id];
                bool owned=Me.owned[id],wear=Me.equipped[bagPage]==id;
                if(wear)Box(x-2,y-2,96,98,Green,18);
                Box(x,y,92,94,owned?TierColors[item.tier]:White,16);
                Img("gear"+id,x+21,y+3,50);
                if(!owned)Box(x+10,y+2,72,51,White,14,148);
                T(item.name,x+4,y+52,84,21,12,owned?Ink:Grey);
                T(wear?"장착 중":owned?Gear.Tiers[item.tier]:"미보유",x+3,y+72,86,19,11,wear?Green:Grey);
                if(Hit(x,y,92,94)){gearId=id;Go("item");}
            }
            int special=24+Me.species;
            if(bagPage==2) {
                Box(16,608,388,45,Lilac,14);
                Img("gear"+special,29,612,36);
                L(Gear.Items[special].name,76,611,170,37,14);
                T(Me.equipped[2]==special?"장착 중":Me.owned[special]?"숙련 장신구":"60회 성공 시 획득",241,610,151,40,13,Green);
                if(Hit(16,608,388,45)){gearId=special;Go("item");}
            } else Info("장비를 누르면 능력치와 조각을 볼 수 있어요.",616,13);

            if(g.paused) {
                if(g.reviewedBy==g.turn) {
                    if(Soft("상대도 정산 규칙 확인하기",16,661,388,43))Pass(null);
                } else if(Soft("정산 규칙 다시 확인",16,661,388,43))
                    Ask("무효가 반복되어 쉬는 중이에요","기한 안에 판정과 최종 승인을 마쳐 주세요.\n두 사람이 규칙을 확인하면\n다시 코인을 걸 수 있어요.","확인했어요",()=>Done(Rules.Review(g)));
            } else if(Rules.CanRescue(g)) {
                if(Soft("구조 약속  ·  100 C 받기",16,661,388,43))
                    Ask("오늘 물 3잔을 마셨나요?","이미 해낸 경우에만 확인해 주세요.\n100 C를 받고 경험치와 케미는 그대로예요.","완료했어요",()=>Done(Rules.Rescue(g),"100 C를 받았어요."));
            } else Info("중복 장비는 아이템별 조각으로 쌓여요.",665,13);
        }

        void Item() { GearDetails(false); }
        void Loot() { GearDetails(true); }

        void GearDetails(bool result)
        {
            Gear.Item item=Gear.Items[gearId];
            Player p=Me;
            int current=p.equipped[item.slot];
            bool worn=current==gearId;
            Header(result?(duplicate?"조각 획득":"장비 획득"):"장비 정보",true);
            Card(17,95,386,383,TierColors[item.tier]);
            Badge(Gear.Tiers[item.tier]+"  ·  "+Gear.Slots[item.slot],136,115,148,White,Ink);
            Img("gear"+gearId,98,155+Bob(),224);
            T(item.name,29,384,362,40,24);
            T(item.stats,28,430,364,27,17,Green);
            Card(17,494,386,121);
            T("전투력 +"+item.power+"     보유 조각 "+p.shards[gearId]+"개",27,507,366,33,17);
            int delta=item.power-(current<0?0:Gear.Items[current].power);
            string note=worn?"지금 장착하고 있어요.":!p.owned[gearId]?(gearId>=24?"일반 약속을 60번 성공하면 받아요.":"장비 뽑기에서 얻을 수 있어요."):
                "교체 후 전투력  "+(Rules.Power(p)+delta)+"  ("+delta.ToString("+0;-0;0")+")";
            T(note,28,542,364,28,15,Grey);
            T(result&&duplicate?"중복 장비 자동 변환  ·  조각 +"+Gear.Shards[item.tier]:
                current<0?"빈 슬롯":"현재 장비  ·  "+Gear.Items[current].name,26,575,368,25,14,Green);
            if(p.owned[gearId] && Btn(worn?"장착 해제":"장착하기",21,634,378,54)) {
                if(Gear.Toggle(p,gearId)){Save();Go("bag");bagPage=item.slot;Tell(worn?"장비를 해제했어요.":"장비를 장착했어요.");}
            }
            if(Soft("가방으로",21,708,378,53)){Go("bag");bagPage=item.slot;}
        }

        void Odds()
        {
            Header("확률과 획득 기록",true);
            for(int i=0;i<3;i++) {
                int y=90+100*i;
                Card(16,y,388,90);
                L(DrawNames[i]+"   "+Gear.Prices[i].ToString("N0")+" C",32,y+12,159,28,17);
                T(Gear.Pity(Me,i),184,y+12,202,28,13,Green,1);
                L(Gear.Rates[i],32,y+47,352,28,15,Grey);
            }
            Info("확률표 "+Gear.Version+"   ·   같은 등급의 장비는 같은 확률로 나와요.",393,13);
            L("최근 뽑기",22,433,188,32,19);
            T("최신순  ·  최대 30개",220,433,176,32,13,Grey,1);
            int count=Me.draws.Count;
            if(count==0)Info("첫 뽑기 결과가 여기에 기록돼요.",554,15);
            for(int i=0;i<5&&drawPage*5+i<count;i++) {
                int id=Me.draws[drawPage*5+i],y=479+i*47;
                Gear.Item item=Gear.Items[id];
                Box(18,y,384,43,White,12);
                Img("gear"+id,29,y+3,37);
                L(item.name,77,y+1,204,40,15);
                Badge(Gear.Tiers[item.tier],300,y+7,86,TierColors[item.tier],Ink);
            }
            if(drawPage>0&&Soft("이전",17,726,114,48))drawPage--;
            if(drawPage*5+5<count&&Soft("다음",289,726,114,48))drawPage++;
            T((drawPage+1)+" / "+Math.Max(1,(count+4)/5),137,728,146,44,14,Grey);
        }
    }
}
