using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Betchu
{
    // Logical pixels in a 420 x 800 portrait viewport. Both hosts use this screen tree.
    public abstract class Surface
    {
        public abstract void Rect(int x,int y,int w,int h,int radius,int rgb,int alpha);
        public abstract void Image(string id,int x,int y,int w,int h);
        public abstract void Text(string value,int x,int y,int w,int h,int size,int color,int align,bool bold);
        public abstract string Field(string text,int limit,int x,int y,int w,int h);
        public abstract Game Load(bool practice);
        public abstract void Save(Game game);
        public abstract void Chime();
        public abstract void Exit();
    }

    public static class Slot
    {
        public static string PathFor(string directory,bool practice) {
            Directory.CreateDirectory(directory);
            return Path.Combine(directory,practice ? "practice.save" : "couple.save");
        }
        public static void Write(string path,string value) {
            string temp=path+".tmp";
            File.WriteAllText(temp,value,new UTF8Encoding(false));
            if(File.Exists(path)) {
                File.Copy(path,path+".bak",true);
                File.Copy(temp,path,true);
                File.Delete(temp);
            } else File.Move(temp,path);
        }
        public static Game Read(string path,Func<string,Game> decode) {
            foreach(string file in new[]{path,path+".bak"}) {
                if(!File.Exists(file)) continue;
                try {
                    Game found=decode(File.ReadAllText(file,Encoding.UTF8));
                    if(found!=null && found.players!=null && found.players.Length==2 &&
                       found.turn>=0 && found.turn<2 && found.players[0]!=null && found.players[1]!=null &&
                       found.quests!=null) return found;
                } catch(Exception) { }
            }
            if(File.Exists(path)||File.Exists(path+".bak")) throw new IOException("Unreadable save");
            return null;
        }
    }

    public partial class Play
    {
        const int Ink=0x223D40, Green=0x126650, Mint=0xDDF4E9, Grey=0x546E70, White=0xFFFFFF,
            Sheet=0xFFFEF7, Cream=0xF4F5ED, Gold=0xFFDA65, Red=0xAA4046, Lilac=0xEBE7FF;
        internal static readonly string[] Species={"Starlight","Wave","Sunset","Forest"};
        static readonly string[] Keys={"starlight","wave","sunset","forest"};
        static readonly string[] Titles={"별자리 수호자","너울의 춤꾼","노을빛 파수꾼","새싹지기"};
        static readonly string[] Stages={"알","아기","중간 성장","최종 진화","숙련"};
        static readonly string[] Looks={"egg","baby","intermediate","final"};
        static readonly string[] Notes={"마음먹은 일이 생기면 별눈에 힘이 들어가요.","물방울을 모아 산호처럼 뿔을 키워요.","해 질 녘의 빛을 지느러미에 담아요.","숲 냄새를 맡으면 도토리 코가 씰룩여요."};
        static readonly int[] Tint={0xEBE5FF,0xD9F2FF,0xFFE3CD,0xE5F2BF};
        public string screen="title";
        public Game g;
        public Game[] slots=new Game[2];
        readonly bool[] broken=new bool[2];
        public bool quiet,still;
        public float time;
        readonly Surface ui;
        int mx,my;
        bool clicked;
        float nextTick, until, sparkAt=-25;
        string toast="",alert="",alertBody="",accept="",inputTitle="",editing="";
        Action onYes;
        Action<string> onText;
        int inputLimit;
        int pick,step,mode,showSpecies,showStage=1;
        readonly int[] choice={0,1};
        readonly string[] nickname={"",""};
        Player Me {get{return g.players[g.turn];}}
        Player Partner {get{return g.players[1-g.turn];}}
        public Play(Surface target) {
            ui=target;
            for(int i=0;i<2;i++) try { slots[i]=ui.Load(i==1); }
            catch { broken[i]=true; }
        }
        public void Save() {
            if(g==null)return;
            slots[g.practice?1:0]=g;
            try { ui.Save(g); } catch { Tell("저장 실패 · 저장 공간과 권한을 확인해 주세요."); }
        }
        void Box(int x,int y,int w,int h,int col=White,int r=18,int alpha=255) {ui.Rect(x,y,w,h,r,col,alpha);}
        void Card(int x,int y,int w,int h,int col=White,int r=22) {
            Box(x,y+4,w,h,0x304942,r,24);Box(x,y,w,h,col,r);
        }
        void Img(string id,int x,int y,int w,int h=0) {ui.Image(id,x,y,w,h==0?w:h);}
        void T(string s,int x,int y,int w,int h,int size=15,int col=Ink,int align=0,bool bold=true) {
            ui.Text(s??"",x,y,w,h,size,col,align,bold);
        }
        void L(string s,int x,int y,int w,int h,int size=15,int col=Ink,bool bold=true) {
            T(s,x,y,w,h,size,col,-1,bold);
        }
        void Info(string s,int y,int size=14,int col=Grey) {T(s,24,y,372,26,size,col,0,false);}
        void Badge(string s,int x,int y,int w,int bg=Mint,int ink=Green) {
            Box(x,y,w,28,bg,14); T(s,x+4,y,w-8,28,13,ink);
        }
        bool Hit(int x,int y,int w,int h) {
            if(!clicked || mx<x || mx>=x+w || my<y || my>=y+h)return false;
            clicked=false;return true;
        }
        bool Btn(string s,int x,int y,int w,int h=50,int bg=Green,int fg=White,int size=16) {
            Box(x,y+3,w,h,Ink,Math.Min(18,h/2),42);
            Box(x,y,w,h,bg,Math.Min(18,h/2));
            T(s,x+6,y,w-12,h,size,fg);
            return Hit(x,y,w,h);
        }
        bool Soft(string s,int x,int y,int w,int h=44) {return Btn(s,x,y,w,h,Mint,Green,14);}
        bool Tab(string s,int x,int y,int w,bool selected,int h=40) {
            Box(x,y,w,h,selected?Green:White,15);
            T(s,x+4,y,w-8,h,14,selected?White:Grey);
            return Hit(x,y,w,h);
        }
        void Bar(int x,int y,int w,int h,int value,int goal,int fill=0x53BA91) {
            Box(x,y,w,h,0xE3EAE4,h/2);
            int n=(int)Math.Round(w*Math.Min(1,(double)value/Math.Max(1,goal)));
            if(n>0)Box(x,y,Math.Max(h,n),h,fill,h/2);
        }
        int Bob(float shift=0,int height=4) {return still?0:(int)Math.Round(Math.Sin(time*2.5+shift)*height);}
        void Pet(int species,int stage,int x,int y,int size,bool bounce=false,bool rear=false) {
            string id=Keys[species];
            if(bounce) {
                int foot=stage==0?85:stage==1?82:stage==2?87:92;
                Img("shadow",x+size/5,y+size*foot/100-size/17,size*3/5,size/9);
                y+=Bob(species*1.7f);
            }
            if(stage==4)Img(id+"_aura",x,y,size);
            string suffix=rear?"_back":stage==0?"":"_idle";
            Img(id+"_"+Looks[Math.Min(3,stage)]+suffix,x,y,size);
        }
        int Stage(Player p) {return p.successes>=60?4:Rules.Stage(p);}
        void Sky(int offset=0) {Img("meadow",0,offset,420,800);}
        void Spark() {sparkAt=time;if(!quiet)ui.Chime();}
        void Tell(string s) {toast=s;until=time+3.1f;}
        bool Done(string err,string message="") {
            if(!String.IsNullOrEmpty(err)){Tell(err);return false;}
            Save();if(message.Length>0)Tell(message);return true;
        }
        void Go(string dest) {
            screen=dest;clicked=false;
            if(dest=="quests")listPage=0;
            if(dest=="bag")bagPage=0;
        }
        void Ask(string title,string body,string yes,Action action) {
            alert=title;alertBody=body;accept=yes;onYes=action;
        }
        void Edit(string label,string initial,int limit,Action<string> done) {
            inputTitle=label;editing=initial;inputLimit=limit;onText=done;
        }
        void CancelModal() {onYes=null;onText=null;alert="";inputTitle="";}
        void Dialog() {
            Box(0,0,420,800,Ink,0,155);
            Card(20,225,380,260,Sheet,28);
            bool input=onText!=null;
            T(input?inputTitle:alert,36,248,348,36,21);
            if(input) {
                Box(43,303,334,54,White,13);
                editing=ui.Field(editing,inputLimit,54,309,312,42);
                T(editing.Length+" / "+inputLimit,46,359,320,26,13,Grey,1);
            } else {
                string[] lines=alertBody.Split('\n');
                for(int i=0;i<lines.Length;i++)T(lines[i],38,294+i*27,344,27,15,Grey,0,false);
            }
            if(Soft("돌아가기",42,403,132,53))CancelModal();
            if(Btn(input?"확인":accept,185,403,193,53)) {
                if(input) {
                    var s=editing.Trim();
                    if(s.Length==0||s.IndexOfAny(new[]{'\n','\r','\t'})>=0){Tell("내용을 입력해 주세요.");return;}
                    var fn=onText;CancelModal();fn(s);
                } else {var fn=onYes;CancelModal();if(fn!=null)fn();}
            }
        }
        public void Back() {
            if(onText!=null || onYes!=null){CancelModal();return;}
            if(screen=="title") {Ask("게임을 종료할까요?","진행 기록은 이 기기에 저장돼요.","종료",ui.Exit);return;}
            if(screen=="choose"){if(step>0){step=0;pick=choice[0];}else Go("title");return;}
            if(screen=="help"){Go(g==null?"title":"settings");return;}
            if(screen=="album"){Go(g==null?"title":"pet");return;}
            if(screen=="home"){Save();g=null;Go("title");return;}
            if(screen=="quest"||screen=="templates")Go("quests");
            else if(screen=="editor")Go(editingQuest==null?"templates":"quest");
            else if(screen=="loot"||screen=="odds"||screen=="item")Go("bag");
            else Go("home");
        }
        public void Frame(float seconds,int x=-1,int y=-1) {
            time=seconds;mx=x;my=y;
            bool modal=onYes!=null||onText!=null;
            clicked=x>=0&&!modal;
            if(g!=null && time>=nextTick) {nextTick=time+1;if(Rules.Tick(g))Save();}
            string start=screen;
            if(start=="title")Title();
            else if(start=="choose")Choose();
            else if(start=="album")Album();
            else if(start=="help")Help();
            else if(g!=null) {
                Box(0,0,420,800,Cream,0);
                switch(start) {
                    case "home":Home();break;
                    case "quests":QuestList();break;
                    case "quest":Details();break;
                    case "templates":Templates();break;
                    case "editor":Editor();break;
                    case "pet":Profile();break;
                    case "boss":Boss();break;
                    case "bag":Bag();break;
                    case "item":Item();break;
                    case "odds":Odds();break;
                    case "loot":Loot();break;
                    case "settings":Settings();break;
                    case "reward":Reward();break;
                    case "handoff":Handoff();break;
                }
                if(start==screen && Array.IndexOf(Nav,start)>=0) Footer();
            }
            if(!still&&time-sparkAt<1.6f) {
                float k=(time-sparkAt)/1.6f;
                for(int i=0;i<22;i++) {
                    int px=(i*83+12)%415,py=(int)(260+Math.Sin(i*3.61)*100-150*k+220*k*k);
                    Img("glint",px,py,Math.Max(2,(int)((12+i%5*3)*(1-k))));
                }
            }
            if(modal) {clicked=x>=0;Dialog();}
            if(time<until) {
                Box(14,657,392,55,Ink,16,246);
                T(toast,24,659,372,51,14,White);
            }
        }
    }
}
