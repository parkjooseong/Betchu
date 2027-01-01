using System;
using System.Collections.Generic;

namespace Betchu
{
    public partial class Play
    {
        bool history;
        int listPage, templatePage, tId, stake, duration, delay, stars, beforeStage;
        Quest editingQuest, selected;
        string qName="", condition="";
        static readonly int[] Durations={5,30,120,360,1440,2880};
        static readonly int[] Delays={0,30,120,720};
        static string Period(int m) {
            return m==0?"즉시":m>=1440?m/1440+"일":m>=60?m/60+"시간":m+"분";
        }
        void Open(Quest q) {selected=q;Go("quest");}
        void StartTutorial() {
            if(Done(Rules.Tutorial(g)))Open(g.quests[g.quests.Count-1]);
        }
        void NewQuest() {templatePage=0;Go("templates");}
        void Page(ref int page,int total,int y) {
            total=Math.Max(1,total);
            if(Soft("이전",30,y,103,41))page=(page+total-1)%total;
            T((page+1)+" / "+total,143,y,134,41,15,Grey);
            if(Soft("다음",287,y,103,41))page=(page+1)%total;
        }
        void QuestList() {
            Header("약속 노트",true);
            if(Tab("진행과 초안",17,88,188,!history)&&history){history=false;listPage=0;}
            if(Tab("지난 약속",215,88,188,history)&&!history){history=true;listPage=0;}
            List<Quest> list=new List<Quest>();
            for(int i=g.quests.Count-1;i>=0;i--){
                var q=g.quests[i];
                if(q.phase==Phase.Discarded||history!=Rules.Closed(q))continue;
                if((q.phase==Phase.Draft||q.rescue)&&q.owner!=g.turn)continue;
                list.Add(q);
            }
            int total=Math.Max(1,(list.Count+4)/5);
            listPage=Math.Min(total-1,listPage);
            if(list.Count==0){
                Pet(Me.species,Stage(Me),95,174,230,true);
                Info(history?"끝난 약속은 이곳에 모여요.":"첫 약속을 마치고 함께 계획을 세워 봐요.",443);
            }
            for(int i=0;i<5&&i+5*listPage<list.Count;i++){
                Quest q=list[i+5*listPage]; int y=141+i*88;
                var p=g.players[q.owner];
                Card(17,y,386,79,White,18);
                Pet(p.species,Stage(p),21,y+9,62);
                L(q.title.Length==0?"이름 없는 초안":q.title,91,y+7,197,32,16);
                L("P"+(q.owner+1)+"  "+p.name+"   ·   "+q.stake+"C",91,y+40,178,25,13,Grey);
                Badge(Rules.Label(q.phase),286,y+25,105,Needs(q)?Gold:Mint,Ink);
                if(Hit(17,y,386,79)){Open(q);return;}
            }
            if(total>1)Page(ref listPage,total,590);
            else if(!Me.tutorialDone&&g.quests.Find(q=>q.tutorial&&q.owner==g.turn&&!Rules.Closed(q))==null) {
                if(Soft("첫 약속 보내기   ·   물 한 잔",24,590,372,41))StartTutorial();
            }else Info("P"+(g.turn+1)+"  "+Me.name+"의 차례",600);
            if(Btn("+  새 약속",18,648,230,53))NewQuest();
            if(Soft("차례 바꾸기",258,648,144,53))Pass(null);
        }
        void Templates() {
            Header("어떤 약속을 할까요?");
            if(!Me.tutorialDone) {
                Quest tut=g.quests.Find(q=>q.tutorial&&q.owner==g.turn&&!Rules.Closed(q));
                if(Btn(tut==null?"첫 약속 보내기":"진행 중인 첫 약속 보기",20,89,380,50,Gold,Ink)){
                    if(tut==null)StartTutorial();else Open(tut);return;
                }
                Info("첫 약속을 마치기 전에는 초안만 저장할 수 있어요.",145,13);
            }else {
                Badge("P"+(g.turn+1)+"  "+Me.name,22,94,172);
                Badge("가진 코인  "+Me.coins+"C",210,94,188,0xFFF0BE,Ink);
                Info("서로 무리 없이 지킬 수 있는 일을 골라요.",142);
            }
            for(int i=0;i<5;i++) {
                int id=i+templatePage*5;
                Template t=Rules.Templates[id];
                int y=186+i*89;
                Card(17,y,386,80);
                Badge(t.category,29,y+12,75,Tint[i%4],Ink);
                L(t.title,115,y+9,192,34,17);
                T(new string('★',t.stars),302,y+11,85,29,15,0x9A6508,1);
                L(t.condition,32,y+44,350,26,14,Grey,false);
                if(Hit(17,y,386,80)){Configure(id,null);return;}
            }
            Page(ref templatePage,(Rules.Templates.Length+4)/5,643);
            if(Btn("직접 작성하기",20,714,380,59))Configure(-1,null);
        }
        void Configure(int id,Quest edit) {
            editingQuest=edit;tId=id;
            Template t=id<0?null:Rules.Templates[id];
            stars=edit!=null?edit.stars:t==null?1:t.stars;
            qName=edit!=null?edit.title:t==null?"":t.title;
            condition=edit!=null?edit.condition:t==null?"":t.condition;
            duration=edit!=null?edit.minutes:1440;
            delay=edit!=null?edit.delay:0;
            stake=edit!=null?edit.stake:Me.coins>=100?100:0;
            Go("editor");
        }
        void Editor() {
            Header(editingQuest!=null?"약속 수정":"약속 만들기",true);
            bool free=tId==-1;
            Card(15,91,390,173);
            L(free?"자유 입력   ·   눌러서 수정":Rules.Templates[tId].category+"   ·   추천 약속",32,103,356,25,14,Green);
            L(qName.Length==0?"제목 입력":qName,32,130,352,38,21);
            L(condition.Length==0?"성공 조건 입력":condition,32,169,352,31,15,Grey,false);
            if(free){
                if(Hit(20,114,373,50))Edit("약속 제목",qName,20,s=>qName=s);
                if(Hit(20,165,373,45))Edit("성공 조건",condition,32,s=>condition=s);
                for(int i=1;i<=4;i++) if(Tab(i+"단계",32+(i-1)*90,211,83,stars==i,39))stars=i;
            } else L(new string('★',stars)+"     최소 수행 "+Rules.Templates[tId].minutes+"분",32,209,349,36,15,0x97600C);
            L("걸 코인",22,278,106,29,16);
            T("성공 보너스  +"+Rules.Bonus(g,tId,stake,duration,delay)+"C",128,278,263,29,15,Green,1);
            int count=Rules.MaxStake(tId)/100+1;
            for(int i=0;i<count;i++){
                int w=384/count;
                if(Tab(i*100+"C",19+w*i,316,w-5,i*100==stake,43))stake=i*100;
            }
            L("지금부터 수행 마감까지",22,379,374,29,16);
            for(int i=0;i<Durations.Length;i++)
                if(Tab(Period(Durations[i]),20+64*i,416,59,duration==Durations[i],42))duration=Durations[i];
            L("마감 후 결과를 확인할 시간",22,477,370,29,16);
            for(int i=0;i<Delays.Length;i++)
                if(Tab(Period(Delays[i]),20+96*i,514,91,delay==Delays[i],42))delay=Delays[i];
            Card(17,579,386,97,White,17);
            long end=Rules.Now()+60L*duration;
            L("수행 마감   "+Rules.Time(end)+"    ·    판정  "+Rules.Time(end+delay*60),30,590,356,33,14);
            L(g.practice?"연습에서는 승인 후 마감을 당길 수 있어요.":"한국 시간 기준   ·   결과 확인부터 24시간 내 최종 승인",30,631,356,27,13,Grey,false);
            bool draft=Soft("초안 저장",21,711,127,59);
            if(draft||Btn("승인 요청 보내기",159,711,240,59)){
                string err=draft?Rules.Draft(g,tId,stake,duration,qName,condition,stars,editingQuest,delay):
                                  Rules.Submit(g,tId,stake,duration,qName,condition,stars,editingQuest,delay);
                if(Done(err)){history=false;Open(editingQuest??g.quests[g.quests.Count-1]);}
            }
        }
        string Owner(Quest q){return "P"+(q.owner+1)+"  "+g.players[q.owner].name;}
        void Details() {
            Quest q=selected;bool mine=q.owner==g.turn;
            bool closed=Rules.Closed(q);
            Header("약속 확인");
            Badge("P"+(g.turn+1)+" 차례",307,23,92,Gold,Ink);
            Card(16,91,388,339);
            Badge(Rules.Label(q.phase),34,107,128,Mint,Green);
            T(q.category+(q.version>0?"   ·   v"+q.version:""),176,107,211,27,13,Grey,1);
            L(q.title.Length==0?"제목 없는 약속":q.title,33,144,354,39,21);
            L(q.condition,33,189,354,29,16,Grey,false);
            L(Owner(q)+"   ·   "+new string('★',q.stars),33,229,354,30,15);
            Box(32,266,356,46,Cream,12);
            T("건 코인  "+q.stake+"C     성공 보너스  +"+q.bonus+"C",41,267,338,43,15,Green);
            if(q.phase==Phase.Draft) {
                L("마감까지 "+Period(q.minutes)+"   ·   마감 후 "+Period(q.delay)+" 확인",34,327,348,27,14);
            }else if(q.rescue) {
                L("완료  "+Rules.Time(q.closed),34,327,348,27,14);
            }else{
                L("마감  "+Rules.Time(q.due)+"    판정  "+Rules.Time(q.resultAt),34,321,350,28,14);
                L((q.phase==Phase.Pending?"시작 승인 기한  "+Rules.Time(q.approveBy):closed?"처리 시각  "+Rules.Time(q.closed):"최종 확인 기한  "+Rules.Time(q.confirmBy))+"   (한국)",34,352,346,28,13,Grey,false);
            }
            string detail=q.tutorial?"첫 약속은 실패해도 코인을 돌려받아요.":"최종 승인 전까지 보상은 확정되지 않아요.";
            if(q.reason!=null&&q.reason.Length>0)detail=q.reason;
            else if(Rules.Active(q))detail="파트너 예상    "+(q.prediction?"성공":"실패");
            L(detail,34,386,347,30,14,Green);
            if(closed){
                Info(q.phase==Phase.Success?"성공!    +"+q.bonus+"C     +"+q.xp+" XP":q.phase==Phase.Failure&&!q.tutorial?"다시 도전해 봐요.    −"+q.stake+"C":"지갑에 남은 잠금이 없어요.",470,17);
                if(Btn("약속 목록",23,564,374,57))Go("quests");
                if(Soft("마당으로",23,639,374,48))Go("home");
                return;
            }
            if(q.phase==Phase.Draft||q.phase==Phase.Change){
                if(!mine){if(Btn("도전자에게 건네기",23,520,374))Pass(q);return;}
                if(Btn("내용 수정 및 제출",22,494,376,55))Configure(q.template,q);
                if(Soft("이 약속 폐기",22,571,376))Ask("약속을 폐기할까요?","작성한 내용은 다시 제출할 수 없어요.","폐기",()=>{if(Done(Rules.Discard(g,q)))Go("quests");});
                return;
            }
            if(q.phase==Phase.Pending) {
                if(mine) {
                    Info("상대가 예상과 시작 여부를 선택할 차례예요.",461);
                    if(Btn("파트너에게 건네기",23,516,374,60))Pass(q);
                    if(Soft("승인 요청 회수",23,598,374,50)&&Done(Rules.Recall(g,q)))Go("quests");
                } else {
                    Info("결과를 예상해 시작을 승인해 주세요.",451,16);
                    Info("승인하면 도전자의 "+q.stake+"C가 잠겨요.",482);
                    if(Btn("성공 예상 · 승인",18,532,187,56))Done(Rules.Approve(g,q,true));
                    if(Btn("실패 예상 · 승인",215,532,187,56,Gold,Ink))Done(Rules.Approve(g,q,false));
                    if(!q.tutorial&&Soft("수정 요청",18,610,187,49))
                        Edit("어떤 점을 바꿀까요?","",26,s=>{if(Done(Rules.Change(g,q,s)))Pass(q);});
                    if(Btn("거절",q.tutorial?18:215,610,q.tutorial?384:187,49,White,Red))Done(Rules.Reject(g,q));
                }
            } else if(q.phase==Phase.Active) {
                long left=Math.Max(0,q.resultAt-Rules.Now());
                Info("판정까지   "+left/3600+"시간 "+left/60%60+"분 "+left%60+"초",449,17,Ink);
                if(q.cancelBy>=0) {
                    if(q.cancelBy!=g.turn){
                        Info("상대가 약속 취소를 요청했어요.",493);
                        if(Btn("취소 동의",18,535,187,51))Done(Rules.Cancel(g,q));
                        if(Soft("계속 진행",215,535,187,51))Done(Rules.DeclineCancel(g,q));
                    }else if(Btn("취소 동의를 위해 건네기",23,522,374,55))Pass(q);
                }else {
                    if(g.practice&&Btn("연습  ·  지금 마감하고 판정하기",23,507,374,57,Gold,Ink))Done(Rules.Finish(g,q));
                    if(!g.practice&&Btn("마당으로",23,507,374,57))Go("home");
                    if(Soft("차례 바꾸기",23,589,184,50))Pass(q);
                    if(Rules.Now()<q.due&&Soft("취소 요청",216,589,181,50))Done(Rules.Cancel(g,q));
                }
            } else if(mine) {
                Info("실제 결과는 파트너가 최종 확인해요.",469);
                if(Btn("파트너에게 건네기",23,530,374,56))Pass(q);
            } else if(q.phase==Phase.Awaiting) {
                Info("약속을 지켰나요? 실제 결과를 선택해 주세요.",469,16);
                if(Btn("성공",19,519,186,59))Done(Rules.Result(g,q,true));
                if(Btn("실패",215,519,186,59,Gold,Ink))Done(Rules.Result(g,q,false));
                if(Soft("판정하기 어려워요",19,601,382,49))Invalidate(q);
            } else if(q.phase==Phase.Final) {
                Info(q.result?"성공으로 정산할까요?":"실패로 정산할까요?",454,20,Ink);
                Info(q.result?"원금 반환과 보너스 "+q.bonus+"C":q.tutorial?"원금만 반환돼요.":"건 코인 "+q.stake+"C를 잃고 연승이 초기화돼요.",493);
                if(Btn("최종 승인",22,538,376,58)){
                    beforeStage=Stage(g.players[q.owner]);
                    if(Done(Rules.Confirm(g,q))){Go("reward");if(q.result)Spark();}
                }
                if(Soft("결과 바꾸기",22,617,181,48))Done(Rules.Result(g,q,!q.result));
                if(Soft("승인 거절",215,617,183,48))Invalidate(q);
            }
            if(Soft("마당으로",22,717,376,48))Go("home");
        }
        void Invalidate(Quest q){
            Ask("무효로 처리할까요?","잠긴 원금만 돌려주고 성장과 케미는\\n그대로 유지돼요.","무효 처리",()=>Done(Rules.Reject(g,q)));
        }
        void Reward() {
            var q=selected;Player p=g.players[q.owner];
            bool grew=Stage(p)>beforeStage;
            Sky(-85);
            string s=grew?beforeStage==0?"알에서 깨어났어요!":Stage(p)==4?"숙련 달성!":"배츄가 자랐어요!":
                q.phase==Phase.Success?"약속을 지켰어요!":"다음에 다시 도전해요";
            Card(39,49,342,62);
            T(s,45,50,330,60,22);
            Pet(p.species,Stage(p),84,120,252,true);
            Card(16,402,388,370,Sheet,27);
            T(Owner(q)+"  ·  "+Stages[Stage(p)],32,427,356,39,20);
            T(q.result?"+"+q.bonus+" C      +"+q.xp+" XP":q.tutorial?"원금을 돌려받았어요.":"−"+q.stake+" C",35,488,350,50,28,q.result?Green:Grey);
            Info("인정 성공 "+p.successes+"회    ·    연승 "+p.streak+"회    ·    케미 "+g.chemistry+" / 10",555);
            if(Btn("도전자에게 돌려주기",38,612,344,54))Pass(null);
            if(Soft("내 마당으로",38,687,344,51))Go("home");
        }
    }
}
