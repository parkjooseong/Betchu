using System;

namespace Betchu
{
    public partial class Play
    {
        static readonly string[] Nav={"home","quests","pet","bag","boss"};
        static readonly string[] NavNames={"마당","약속","배츄","가방","협동"};
        Quest focus;
        bool toBoss;
        void Header(string s,bool account=false) {
            Box(0,0,420,74,Sheet,0);
            Box(16,14,46,46,Mint,20);Img("back",27,25,24);
            L(s,76,12,account?191:316,49,22);
            if(account&&g!=null) {Box(276,17,126,40,0xFFF0BE,18);Img("coin",282,22,30);T(Me.coins.ToString("N0")+" C",315,18,80,38,16);}
            if(Hit(10,7,58,59))Back();
        }
        void Footer() {
            Box(0,718,420,82,Sheet,0); Box(0,718,420,1,0xD9E4DC,0);
            for(int i=0;i<5;i++) {
                int x=i*84;
                bool active=screen==Nav[i];
                if(active) Box(x+10,725,64,65,Mint,20);
                Img(i==4?"cloud":Nav[i],x+25,729,34);
                T(NavNames[i],x,764,84,22,13,active?Green:Grey);
                if(Hit(x,718,84,82)){if(i==1)history=false;Go(Nav[i]);}
            }
        }
        void Title() {
            Sky();
            T("BETCHU",12,34+Bob(0,3),396,118,111,Green);
            Box(88,155,244,36,Sheet,18,230);
            T("둘이서 키우는 약속 몬스터",91,155,238,36,16,Green);
            Pet(1,3,-6,240,157,true);Pet(3,3,269,243,151,true);
            Pet(0,3,52,250,191,true);Pet(2,3,192,270,169,true);
            for(int i=0;i<7;i++)Img("glint",24+i*59,228+(i%3)*26+Bob(i,8),i%2==0?16:10);
            Card(18,476,384,302,Sheet,30);
            T("두 사람이 한 기기로 함께해요",35,494,350,32,17);
            for(int i=0;i<2;i++) {
                Game save=slots[i];
                int y=538+i*82;
                string label=i==0?"일상 모드":"연습 모드";
                string sub=save==null?(i==0?"실제 마감 시간과 주말 협동전":"기다림 없이 바로 부화와 성장 체험"):save.players[0].name+"  &  "+save.players[1].name;
                if(broken[i])sub="저장 기록을 불러올 수 없어요";
                Box(36,y+4,348,71,Ink,20,40);
                Box(36,y,348,71,i==0?Green:Gold,20);
                int c=i==0?White:Ink;
                L(label+(save==null?" 시작":" 계속"),56,y+6,240,32,19,c);
                L(sub,56,y+36,277,25,13,i==0?0xD8F3E6:0x5C501E,false);
                T("›",337,y+7,33,50,30,c);
                if(Hit(36,y,348,72)){
                    if(broken[i]){Tell("읽을 수 없는 저장 기록을 보존했어요.");return;}
                    mode=i;
                    if(save!=null){g=save;if(Rules.Tick(g))Save();Go("home");}
                    else {step=0;pick=0;nickname[0]=nickname[1]="";choice[0]=0;choice[1]=1;Go("choose");}
                }
            }
            if(Soft("성장 도감",36,711,166))OpenAlbum();
            if(Soft("놀이 방법",216,711,168))Go("help");
        }
        void Choose() {
            Sky(-67);Header("배츄 고르기");
            Badge((step+1)+" / 2",319,24,78,Gold,Ink);
            Box(94,92,232,36,Sheet,18,230);
            T((step==0?"첫":"두")+" 번째 플레이어의 배츄",100,92,220,36,16);
            Pet(pick,3,87,135,246,true);
            Pet(pick,0,266,257,117,true);
            Card(12,390,396,398,Sheet,27);
            T(Species[pick],28,404,364,34,23);
            Info(Notes[pick],440,14);
            for(int i=0;i<4;i++) {
                int x=26+94*i;
                if(i==pick)Box(x-3,475,89,99,Green,20);
                Box(x,478,83,93,Tint[i],17);
                Pet(i,1,x+8,478,67);
                T(Species[i],x,541,83,23,14);
                if(Hit(x,476,84,100))pick=i;
            }
            string selected=nickname[step];
            Box(30,593,360,49,0xEDF1E9,15);
            L(selected.Length==0?Species[pick]:selected,45,594,225,46,17);
            T("이름 바꾸기",274,593,107,48,14,Green);
            if(Hit(30,593,360,49))Edit("배츄 이름",selected.Length>0?selected:Species[pick],10,s=>nickname[step]=s);
            Info("고른 배츄의 무늬를 품은 알에서 시작해요.",651,13);
            if(Btn(step==0?"다음 사람에게 건네기":"우리의 첫 약속 시작",30,699,360,62)){
                choice[step]=pick;
                if(step==0) {step=1;pick=choice[1];}
                else {
                    g=Rules.New(mode==1,nickname[0].Length>0?nickname[0]:Species[choice[0]],choice[0],
                        nickname[1].Length>0?nickname[1]:Species[choice[1]],choice[1]);
                    Save();Go("home");Spark();
                }
            }
        }
        bool albumRear;
        void OpenAlbum() {showSpecies=g==null?0:Me.species;showStage=1;albumRear=false;Go("album");}
        void Album() {
            Box(0,0,420,800,Tint[showSpecies],0);Header("성장 도감");
            if(Hit(234,13,85,48))albumRear=false;
            if(Hit(319,13,85,48))albumRear=true;
            if(Hit(57,172,306,306))albumRear=!albumRear;
            Box(234,13,170,48,Mint,24);
            Box(albumRear?319:238,17,81,40,Green,20);
            T("앞모습",238,17,81,40,15,albumRear?Green:White);
            T("뒷모습",319,17,81,40,15,albumRear?White:Green);
            for(int i=0;i<4;i++)if(Tab(Species[i],16+i*99,99,91,i==showSpecies,48))showSpecies=i;
            Pet(showSpecies,showStage,57,172,306,true,albumRear);
            T(Species[showSpecies]+"  ·  "+Stages[showStage],20,490,380,41,24);
            if(showStage==4){Img(Keys[showSpecies]+"_badge",120,540,40);T(Titles[showSpecies],161,540,152,40,16);}
            else Info(showStage==0?"첫 약속을 기다리는 작은 알이에요.":Notes[showSpecies],545,15);
            Card(15,607,390,163,White,24);T("인정 성공 횟수에 따라 자라요",30,621,360,34,16);
            string[] labels={"선택","부화","20회","40회","60회"};
            for(int i=0;i<5;i++) {
                int x=27+i*74;
                Box(x,671,69,74,i==showStage?Green:Cream,16);
                T(Stages[i],x+3,679,63,27,14,i==showStage?White:Ink);
                T(labels[i],x+3,708,63,25,13,i==showStage?White:Grey);
                if(Hit(x,671,69,74))showStage=i;
            }
        }
        void Help() {
            Box(0,0,420,800,Cream,0);Header("놀이 방법");
            string[] names={"우리만의 약속","예상하고 승인하기","결과를 한 번 더 확인해요","배츄를 키워요","주말에 함께 먹구름 걷어 내기"};
            string[] a={"각자 배츄를 골라 첫 약속을 보내세요.","기기를 넘겨 상대가 성공 또는 실패를 예상해요.","마감이 지나면 상대가 실제 결과를 선택해요.","첫 성공으로 부화하고 일반 약속 성공을 모아요.","일반 약속 성공과 실패를 합쳐 주 10회면 열려요."};
            string[] b={"첫 약속은 100C를 걸고 실패해도 돌려받아요.","시작을 승인한 뒤에만 코인이 잠겨요.","최종 승인 후 정산하고 무효일 땐 원금을 돌려줘요.","20회에 성장, 40회에 진화, 60회에 오라를 얻어요.","둘 다 참여하면 합산 전투력으로 자동 판정해요."};
            for(int i=0;i<5;i++){
                int y=92+i*112;
                Card(16,y,388,102);
                Img(i==4?"cloud":Nav[i],29,y+12,29);
                L(names[i],67,y+11,318,28,17);
                L(a[i],33,y+44,354,22,14,Grey,false);L(b[i],33,y+68,354,22,14,Grey,false);
            }
            Info("일상과 연습 기록은 이 기기에 따로 저장돼요.",660);
            Info("연습에서는 마감을 건너뛰고 평일에도 도전할 수 있어요.",688,13);
            if(Btn("확인",20,727,380,53))Back();
        }
        bool Needs(Quest q) {
            return (q.owner!=g.turn&&(q.phase==Phase.Pending||q.phase==Phase.Final||q.phase==Phase.Awaiting))||
                (q.cancelBy>=0 && q.cancelBy!=g.turn && q.phase==Phase.Active)||
                (q.owner==g.turn && q.phase==Phase.Change);
        }
        void Home() {
            Sky(-46);
            Box(14,17,173,50,Sheet,25);
            Pet(Me.species,Stage(Me),16,18,47);
            L("P"+(g.turn+1)+"  "+Me.name,66,18,109,29,15);
            L(g.practice?"연습 모드":"일상 모드",66,44,111,17,11,Green);
            Box(205,19,143,46,Sheet,24); Img("coin",212,25,34);T(Me.coins.ToString("N0")+" C",250,19,86,46,16);
            Box(356,19,49,46,Sheet,23);Img("nut",365,26,31);
            if(Hit(356,16,50,51))Go("settings");
            if(Hit(14,17,173,50))Go("pet");
            if(Hit(205,19,143,46))Go("bag");
            Badge("LV."+Me.level+"   "+Me.name,31,129,153);
            Badge("LV."+Partner.level+"   "+Partner.name,236,129,153,Lilac,Ink);
            Pet(Me.species,Stage(Me),-2,164,221,true);
            Pet(Partner.species,Stage(Partner),212,186,194,true);
            Img("heart",191,186+Bob(1),38);
            if(Hit(2,150,206,227)){Go("pet");return;}
            if(Hit(221,150,197,227)){Pass(null);return;}
            if(Btn("플레이어 전환",128,375,164,42,Sheet,Green,15))Pass(null);
            int pending=0,active=0,result=0;
            Quest next=null,other=null,first=null;
            foreach(Quest q in g.quests){
                if(Rules.Closed(q))continue;
                if(q.phase==Phase.Pending)pending++;
                if(q.phase==Phase.Active)active++;
                if(q.phase==Phase.Awaiting||q.phase==Phase.Final)result++;
                if(q.tutorial&&q.owner==g.turn)first=q;
                if(Needs(q)&&next==null)next=q;
                if(q.phase!=Phase.Draft || q.owner==g.turn)other=q;
            }
            Card(12,437,396,267,Sheet,28);
            L("우리의 약속",34,450,187,35,20);
            Badge("케미  "+g.chemistry+" / 10",273,455,111,0xFFE1E3,0x994554);
            if(Hit(271,450,119,38))Go("boss");
            string[] counts={"승인 대기  "+pending,"진행 중  "+active,"결과 대기  "+result};
            for(int i=0;i<3;i++)Badge(counts[i],34+i*120,494,112,Cream,Grey);
            if(Hit(30,494,360,32)){history=false;Go("quests");}
            bool tutorial=next==null&&!Me.tutorialDone&&first==null;
            Quest target=next??first??other;
            string line=tutorial?"알을 깨울 첫 약속을 보내세요":target!=null?Rules.Label(target.phase)+"  ·  "+target.title:"함께 지킬 작은 약속을 정해 봐요.";
            L(line,34,534,355,34,16);
            if(Btn(tutorial?"첫 약속 보내기":target!=null?"약속 확인하기":"+  새 약속 만들기",32,576,356,54)){
                if(tutorial)StartTutorial();else if(target!=null)Open(target);else NewQuest();
            }
            if(Soft("약속 목록",32,644,170,42)){history=false;Go("quests");}
            if(Soft("+  새 약속",214,644,174,42))NewQuest();
        }
        void Pass(Quest q,bool boss=false) {focus=q;toBoss=boss;Go("handoff");}
        void Handoff() {
            Sky();Card(23,184,374,434,Sheet,30);
            Pet(Partner.species,Stage(Partner),126,200,168,true);
            T("P"+(2-g.turn)+"  "+Partner.name,55,376,310,39,24);
            Info("상대에게 기기를 건네주세요.",424,16);
            if(Btn("내 차례 시작",48,482,324,54)){
                g.turn=1-g.turn; Save();history=false;listPage=0;bagPage=0;
                if(focus!=null)Open(focus);else Go(toBoss?"boss":"home");
            }
            if(Soft("돌아가기",48,551,324,42))Go("home");
        }
        void Settings() {
            Header("설정과 기록");
            Card(18,95,384,211);
            L(g.practice?"연습 모드":"일상 모드",38,116,340,33,21);
            L("기기에 자동 저장   ·   두 사람 번갈아 플레이",38,156,343,25,14,Grey);
            T("사용 가능 "+Me.coins+"C     잠김 "+Rules.Locked(g,g.turn)+"C",38,204,344,29,17);
            T("일반 뽑기권 "+Me.tickets+"장     인정 성공 "+Me.successes+"회",38,242,344,29,15,Grey);
            if(Soft("이름 바꾸기",22,331,376,53))Edit("배츄 이름",Me.name,10,s=>{Me.name=s;Save();});
            if(Soft(still?"움직임 켜기":"움직임 줄이기",22,398,376,53))still=!still;
            if(Soft("놀이 방법",22,465,376,53))Go("help");
            if(Soft("성장 도감",22,532,376,53))OpenAlbum();
            if(Btn("저장하고 첫 화면으로",22,608,376,54)){Save();g=null;Go("title");}
            if(Btn("현재 모드 새로 시작",22,710,376,48,White,Red,14))Ask("새로 시작할까요?","현재 두 사람의 기록이 교체됩니다.\n다른 모드의 기록은 유지돼요.\n다음 두 배츄를 확정할 때까지 취소할 수 있어요.","다시 고르기",()=>{
                mode=g.practice?1:0;g=null;step=0;pick=0;choice[0]=0;choice[1]=1;nickname[0]=nickname[1]="";Go("choose");
            });
        }
    }
}
