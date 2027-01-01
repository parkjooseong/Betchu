// Run via Check.ps1. Exercise Play through its actual input/render API, with no GUI.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Betchu
{
    sealed class PlayCheck : Surface, IDisposable
    {
        static readonly string[] Names = { "Starlight", "Wave", "Sunset", "Forest" };
        static readonly string[] Ids = { "starlight", "wave", "sunset", "forest" };
        readonly DesktopSurface desktop;
        readonly string output, saveDir;
        readonly Bitmap canvas = new Bitmap(420, 800);
        readonly Graphics graphics;
        readonly List<string> labels = new List<string>();
        readonly List<Point> positions = new List<Point>();
        readonly HashSet<string> images = new HashSet<string>();
        Play play;
        string input;
        int checks, captures;
        bool drawing;
        float elapsed;

        PlayCheck(string root)
        {
            output = Directory.CreateDirectory(root).FullName;
            saveDir = Path.Combine(Path.GetTempPath(), "Betchu-Play-" + Guid.NewGuid().ToString("N"));
            desktop = new DesktopSurface(saveDir);
            graphics = Graphics.FromImage(canvas);
            play = new Play(this);
        }

        public override void Rect(int x,int y,int w,int h,int r,int c,int a)
        { if (drawing) desktop.Rect(x,y,w,h,r,c,a); }

        public override void Image(string id,int x,int y,int w,int h)
        {
            images.Add(id);
            if (drawing) desktop.Image(id,x,y,w,h);
        }

        public override void Text(string text,int x,int y,int w,int h,int size,int c,int align,bool bold)
        {
            labels.Add(text);
            positions.Add(new Point(x + w/2, y + h/2));
            if (drawing) desktop.Text(text,x,y,w,h,size,c,align,bold);
        }

        public override string Field(string text,int limit,int x,int y,int w,int h)
        {
            if (input != null) { text = input; input = null; }
            return drawing ? desktop.Field(text,limit,x,y,w,h) : text;
        }

        public override void Chime() {}
        public override void Exit() { throw new Exception("Unexpected game exit"); }
        public override Game Load(bool practice) { return desktop.Load(practice); }
        public override void Save(Game game) { desktop.Save(game); }

        void Render(string name = null)
        {
            drawing = name != null;
            labels.Clear();
            positions.Clear();
            images.Clear();
            if (drawing) { graphics.Clear(Color.White); desktop.Bind(graphics); }
            play.Frame(elapsed += 4);
            if (drawing)
            {
                canvas.Save(Path.Combine(output, name + ".png"), ImageFormat.Png);
                captures++;
            }
            drawing = false;
        }

        void Require(bool condition,string context)
        {
            checks++;
            if (!condition)
                throw new Exception(context + " (" + play.screen + ") " + String.Join(" / ",labels));
        }

        void Tap(int x, int y)
        {
            play.Frame(elapsed += .1f, x, y);
            Render(); // A click can change screen partway through a frame.
        }

        void Press(string text)
        {
            int index = labels.LastIndexOf(text);
            Require(index >= 0, "Missing button: " + text);
            Tap(positions[index].X,positions[index].Y);
        }

        void Back() { play.Back(); Render(); }

        void Gallery()
        {
            Render("title");
            Press("놀이 방법");
            Render("instructions");
            Press("확인");
            Press("성장 도감");
            string[] looks = { "_egg", "_baby_idle", "_intermediate_idle", "_final_idle", "_final_idle" };
            string[] rears = { "_egg_back", "_baby_back", "_intermediate_back", "_final_back", "_final_back" };
            string[] titles = { "별자리 수호자", "너울의 춤꾼", "노을빛 파수꾼", "새싹지기" };
            for (int species=0; species<4; species++)
            {
                Press(Names[species]);
                for (int stage=0; stage<5; stage++)
                {
                    Tap(61+stage*74,710);
                    Render("album-" + Ids[species] + "-" + stage);
                    Require(images.Contains(Ids[species]+looks[stage]),"Wrong growth portrait");
                    Require(images.Contains(Ids[species]+"_aura") == (stage==4),"Unexpected aura");
                    Require(!images.Contains("egg_idle") && !images.Contains("storm"),"Old character in album");
                    Press("뒷모습");
                    Render("album-" + Ids[species] + "-" + stage + "-back");
                    Require(images.Contains(Ids[species]+rears[stage]) && !images.Contains(Ids[species]+looks[stage]),
                            "Wrong rear portrait");
                    Require(images.Contains(Ids[species]+"_aura") == (stage==4) &&
                            images.Contains(Ids[species]+"_badge") == (stage==4) &&
                            labels.Contains(titles[species]) == (stage==4),"Rear mastery details");
                    Press("앞모습");
                    Require(images.Contains(Ids[species]+looks[stage]) && !images.Contains(Ids[species]+rears[stage]),
                            "Could not turn forward");
                }
            }
            Tap(210,325);
            Require(images.Contains("forest_final_back"),"Tap portrait to turn");
            Press("Wave");
            Tap(61,710);
            Require(images.Contains("wave_egg_back"),"Lost side when changing species or stage");
            Back();
            Require(images.Contains("wave_final_idle") && !labels.Contains("뒷모습"),"Rear view leaked outside album");
            Press("성장 도감");
            Require(images.Contains("starlight_baby_idle"),"Album did not reopen facing forward");
            Back();
        }

        void Choose(bool practice)
        {
            Press(practice ? "연습 모드 시작" : "일상 모드 시작");
            int a=practice ? 0 : 2, b=a+1;
            Tap(66+94*a,522);
            Render(practice ? "select" : "select-daily");
            Press("이름 바꾸기");
            input=practice ? "샛별" : "저녁";
            Press("확인");
            Press("다음 사람에게 건네기");
            Tap(66+94*b,522);
            Press("우리의 첫 약속 시작");
            Require(play.screen=="home" && play.g.practice==practice,"Wrong mode");
            Require(play.g.players[0].species==a && play.g.players[1].species==b,"Wrong starters");
            Require(play.g.players[0].name==(practice?"샛별":"저녁"),"Name not retained");
            Require(images.Contains(Ids[a]+"_egg") && images.Contains(Ids[b]+"_egg"),"Missing pair of eggs");
            Render(practice ? "home" : "home-daily");
        }

        void Menu()
        {
            string[] pages={"quests","pet","bag","boss","home"};
            foreach(string page in pages)
            {
                Tap(Array.IndexOf(new[]{"home","quests","pet","bag","boss"},page)*84+42,752);
                Require(play.screen==page,"Footer navigation to "+page);
                Render("menu-"+page);
                Require(!images.Contains("storm"),"Fifth character in "+page);
            }
            Tap(382,42);
            Render("settings");
            Back();
            Press("플레이어 전환");
            Render("handoff");
            Press("내 차례 시작");
            Require(play.g.turn==1,"First handoff");
            Press("플레이어 전환");
            Press("내 차례 시작");
            Require(play.g.turn==0,"Second handoff");
        }

        void Tutorial()
        {
            Press("첫 약속 보내기");
            Render("tutorial");
            var p=play.g.players[0];
            var q=play.g.quests[0];
            Require(q.tutorial && q.phase==Phase.Pending && p.coins==1000,"Tutorial submission");
            Press("파트너에게 건네기");
            Press("내 차례 시작");
            Render("approve");
            Press("성공 예상 · 승인");
            Require(play.g.turn==1 && q.prediction && p.coins==900,"Tutorial approval");
            Render("active");
            Press("연습  ·  지금 마감하고 판정하기");
            Render("judge");
            Press("실패");
            Require(!q.result && !p.hatched && p.coins==900,"Premature settlement");
            Press("결과 바꾸기");
            Render("confirm");
            Require(q.result && !p.hatched && p.coins==900,"Result change");
            Press("최종 승인");
            Render("reward");
            Require(play.screen=="reward" && q.phase==Phase.Success && p.tutorialDone && p.hatched
                    && p.coins==1100 && p.xp==10 && p.successes==0,"Tutorial reward");
            Press("도전자에게 돌려주기");
            Press("내 차례 시작");
            Render("hatched");
            Require(play.g.turn==0 && images.Contains("starlight_baby_idle") &&
                    images.Contains("wave_egg"),"Wrong hatch");
        }

        void Growth()
        {
            var g=play.g;
            var p=g.players[0];
            Press("+  새 약속 만들기");
            Render("templates");
            Press("다음");
            Press(Rules.Templates[7].title);
            Press("300C");
            Render("editor");
            Press("초안 저장");
            Render("draft");
            Press("내용 수정 및 제출");
            Press("승인 요청 보내기");
            Require(g.quests.Count==2 && g.quests[1].phase==Phase.Pending,"Draft resubmission");
            Press("파트너에게 건네기");
            Press("내 차례 시작");
            Press("실패 예상 · 승인");
            Press("연습  ·  지금 마감하고 판정하기");
            Press("성공");
            Press("최종 승인");
            Render("first-success");
            Require(p.successes==1 && p.coins==1400 && g.chemistry==1,"Regular quest reward");
            Press("도전자에게 돌려주기");
            Press("내 차례 시작");
            Tap(210,752);

            // Repeat through the same rules, then inspect the actual profile at each milestone.
            for (int n=2;n<=80;n++)
            {
                if (Rules.Submit(g,7,300,1440)!=null) throw new Exception("Practice submission");
                var q=g.quests[g.quests.Count-1];
                g.turn=1;
                if (Rules.Approve(g,q,true)!=null || Rules.Finish(g,q)!=null ||
                    Rules.Result(g,q,true)!=null || Rules.Confirm(g,q)!=null)
                    throw new Exception("Practice settlement");
                g.turn=0;
                if (n%20!=0) continue;
                Render("profile-"+n);
                Require(p.successes==n && images.Contains(n==20?"starlight_intermediate_idle":"starlight_final_idle"),
                        "Wrong profile stage");
                Require(images.Contains("starlight_aura")== (n>=60) && p.owned[24]==(n>=60),"Mastery reward");
            }
            Press("장신구");
            Render("mastery");
            Press("숙련 장신구");
            Press("장착하기");
            Require(p.equipped[2]==24,"Mastery accessory");
        }

        void BossAndBag()
        {
            var g=play.g;
            var p=g.players[1];
            Tap(378,752);
            Render("boss-ready");
            Press("먼저 참여하기");
            Press("내 차례 시작");
            Require(g.bossFirst==0 && !g.bossDone && g.turn==1,"Waiting for partner");
            Press("함께 도전하기");
            Render("boss-confirm");
            Press("도전하기");
            Render("boss-win");
            Require(g.bossWon && p.tickets==1 && g.players[0].tickets==1,"Boss rewards");
            Press("다음 연습 주 시작");
            Press("다음 주");
            Require(!g.bossDone && g.chemistry==0 && g.players[0].successes==80,"Practice reset");
            Tap(294,752);
            Press("뽑기권 1장 사용 가능");
            Render("draw-ticket");
            Require(play.screen=="loot" && p.coins==1000 && p.tickets==0 && p.draws.Count==1,"Ticket draw");
            Press("장착하기");
            int id=p.draws[0];
            Require(p.equipped[Gear.Items[id].slot]==id,"Gear equip");
            Press("100 C  뽑기");
            Press("100 C 사용");
            Require(p.coins==900 && p.draws.Count==2,"Coin draw");
            Press("가방으로");
            Press("확률 · 기록");
            Render("draw-history");
            Require(images.Contains("gear"+id),"Draw history");
        }

        void Run()
        {
            Gallery();
            Choose(false);
            Back();
            Choose(true);
            Menu();
            Tutorial();
            play.Save();
            play=new Play(this);
            Render();
            Press("일상 모드 계속");
            Require(!play.g.practice && play.g.players[0].name=="저녁" &&
                    !play.g.players[0].hatched && play.g.quests.Count==0,"Daily save overwritten");
            Back();
            Press("연습 모드 계속");
            Require(play.g.practice && play.g.players[0].name=="샛별" &&
                    play.g.players[0].hatched && play.g.quests[0].phase==Phase.Success,"Practice save lost");
            Growth();
            BossAndBag();
            play.Save();
            var saved=Load(true);
            Require(saved.players[0].equipped[2]==24 && saved.players[1].draws.Count==2 &&
                    saved.players[0].successes==80 && saved.quests.Count==81,"Endgame save lost");
            Console.WriteLine("Play checks passed: {0} assertions; {1} offscreen renders",checks,captures);
        }

        public void Dispose()
        {
            graphics.Dispose();
            canvas.Dispose();
            desktop.Dispose();
            foreach(bool practice in new[]{false,true})
            {
                string path=Slot.PathFor(saveDir,practice);
                File.Delete(path);
                File.Delete(path+".bak");
                File.Delete(path+".tmp");
            }
            Directory.Delete(saveDir);
        }

        public static int Main(string[] args)
        {
            try
            {
                using (var check = new PlayCheck(args[0])) check.Run();
                return 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        }
    }
}
