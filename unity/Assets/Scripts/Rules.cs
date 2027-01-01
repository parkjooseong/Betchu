using System;
using System.Collections.Generic;
using System.Globalization;

namespace Betchu
{
    [Serializable]
    public class Game
    {
        public Player[] players;
        public int turn, chemistry, bossTarget, bossFirst = -1, bossPower;
        public bool practice, bossDone, bossWon;
        public long week;
        public List<Quest> quests = new List<Quest>();
        public bool paused;
        public int reviewedBy = -1, invalidCount, reviewedThrough;
    }

    [Serializable]
    public class Player
    {
        public string name;
        public int species, coins = 1000, tickets, highMiss, topMiss;
        public int level = 1, xp, streak, successes, weekPower;
        public bool tutorialDone, hatched;
        public bool[] owned = new bool[28];
        public int[] shards = new int[28], equipped = new int[] { -1, -1, -1 };
        public List<int> draws = new List<int>();
    }

    public enum Phase
    {
        Draft, Pending, Change, Active, Awaiting, Final,
        Success, Failure, Invalid, Rejected, Canceled, Expired, Discarded
    }

    [Serializable]
    public class QuestVersion
    {
        public int template, stars, stake, minutes, delay, minMinutes, version;
        public string title, category, condition;
        public long due, resultAt, approveBy, confirmBy;
    }

    [Serializable]
    public class Quest : QuestVersion
    {
        public int id, owner, bonus, xp, invalidId, cancelBy = -1;
        public bool tutorial, rescue, prediction, result;
        public Phase phase;
        public string reason = "";
        public long closed;
        public List<QuestVersion> versions = new List<QuestVersion>();
    }

    public class Template
    {
        public string title, category, condition;
        public int stars, minutes;
        public Template(string category, string title, string condition, int stars, int minutes)
        {
            this.category = category;
            this.title = title;
            this.condition = condition;
            this.stars = stars;
            this.minutes = minutes;
        }
    }

    // Local, pass-and-play rules. Only g.turn may act. A null response means success.
    public static class Rules
    {
        public static readonly Template[] Templates = {
            new Template("취침", "잠자리 준비", "잠들기 전에 휴대폰을 충전기에 두기", 1, 0),
            new Template("취침", "일찍 잠들기", "새벽 1시 전에 잠자리에 들기", 2, 30),
            new Template("운동", "가볍게 몸 풀기", "편한 동작으로 5분 스트레칭하기", 1, 5),
            new Template("운동", "산책 한 바퀴", "내 속도에 맞춰 30분 걷기", 3, 30),
            new Template("운동", "나만의 운동", "휴식을 포함해 1시간 동안 좋아하는 운동 즐기기", 3, 60),
            new Template("공부", "오늘의 복습", "배운 내용 세 줄 정리하기", 2, 10),
            new Template("공부", "집중 시간", "30분 동안 한 가지 주제 공부하기", 3, 30),
            new Template("공부", "공부하는 하루", "중간에 쉬면서 총 3시간 공부하기", 4, 180),
            new Template("연락", "작은 감사", "고마웠던 일 한 가지 전하기", 1, 0),
            new Template("연락", "우리의 추억", "함께 웃었던 순간 한 가지 이야기하기", 1, 0),
            new Template("게임", "깔끔한 마무리", "약속한 시각까지 플레이 중인 게임 종료하기", 2, 0),
            new Template("게임", "눈 쉬는 시간", "게임 도중 10분간 화면에서 눈 떼고 쉬기", 2, 10),
            new Template("소비", "소비 돌아보기", "오늘의 지출을 나만의 가계부에 적기", 1, 0),
            new Template("소비", "장바구니 정리", "구매 후보를 살피고 필요 없는 물건 하나 덜어내기", 2, 0),
            new Template("집안일", "정리의 시작", "주변 물건 다섯 개를 제자리에 놓기", 1, 0),
            new Template("집안일", "반짝이는 방", "30분 동안 방 정리하고 청소하기", 3, 30),
            new Template("식습관", "물 한 잔", "하루 중 물 한 잔 챙겨 마시기", 1, 0),
            new Template("식습관", "여유로운 식사", "식사 한 끼는 화면을 보지 않고 먹기", 2, 0),
            new Template("데이트", "다음에 갈 곳", "함께 가보고 싶은 곳 한 군데 찾아보기", 1, 0),
            new Template("데이트", "데이트 기획자", "둘이 함께 할 무료 데이트 코스 세 가지 정리하기", 3, 30)
        };

        private static readonly string[] Labels = {
            "초안", "승인 대기", "수정 요청", "진행 중", "결과 대기", "최종 승인 대기",
            "성공", "실패", "무효", "거절", "합의 취소", "승인 만료", "폐기"
        };
        private static readonly int[] Xp = { 0, 10, 20, 40, 70 };
        private const long Day = 86400;
        private const long Kst = 9 * 3600;
        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        internal static Func<long> Clock = delegate { return (DateTime.UtcNow.Ticks - Epoch.Ticks) / TimeSpan.TicksPerSecond; };
        public static long Now() { return Clock(); }
        public static string Time(long seconds)
        {
            return Epoch.AddSeconds(seconds + Kst).ToString("MM/dd HH:mm", CultureInfo.InvariantCulture);
        }
        private static long Date(long seconds) { return (seconds + Kst) / Day; }
        // Unix epoch was Thursday. Offset by three days so week zero starts on Monday.
        private static long Week(long seconds) { return (Date(seconds) + 3) / 7; }
        public static bool Weekend() { return (Date(Now()) + 3) % 7 >= 5; }

        public static Game New(bool practice, string name0, int species0, string name1, int species1)
        {
            Game g = new Game {
                practice = practice, week = -1,
                players = new Player[] {
                    new Player { name = name0, species = species0 },
                    new Player { name = name1, species = species1 }
                }
            };
            Tick(g);
            return g;
        }

        public static int Stage(Player p) { return p.successes >= 40 ? 3 : p.successes >= 20 ? 2 : p.hatched ? 1 : 0; }
        public static int NeedXp(Player p) { return p.level >= 50 ? 0 : 80 + 20 * (p.level - 1); }
        public static int Hp(Player p) { return 100 + 8 * (p.level - 1) + Gear.Hp(p); }
        public static int Atk(Player p) { return 10 + 2 * (p.level - 1) + Gear.Atk(p); }
        public static int Power(Player p) { return Hp(p) * 5 + Atk(p) * 20; }
        public static string Label(Phase phase) { return Labels[(int)phase]; }
        public static bool Closed(Quest q) { return q.phase >= Phase.Success; }
        public static bool Active(Quest q) { return q.phase == Phase.Active || q.phase == Phase.Awaiting || q.phase == Phase.Final; }
        public static int Locked(Game g, int owner)
        {
            int total = 0;
            foreach (Quest q in g.quests) if (q.owner == owner && Active(q)) total += q.stake;
            return total;
        }

        private static void StartWeek(Game g, long week)
        {
            g.week = week;
            g.chemistry = g.bossPower = 0;
            g.bossFirst = -1;
            g.bossDone = g.bossWon = false;
            int sum = 0;
            foreach (Player p in g.players)
            {
                p.weekPower = Power(p);
                sum += 700 + 80 * (p.level - 1);
            }
            g.bossTarget = ((sum * 12 + 999) / 1000) * 100;
        }

        // Also called before commands, so reopening a save cannot bypass a deadline.
        public static bool Tick(Game g)
        {
            long now = Now();
            bool changed = false;
            if (g.week < 0 || (!g.practice && Week(now) > g.week))
            {
                StartWeek(g, Week(now));
                changed = true;
            }
            foreach (Quest q in g.quests)
            {
                if (q.phase == Phase.Pending && now >= q.approveBy)
                {
                    Close(g, q, Phase.Expired, now);
                    changed = true;
                }
                if (q.phase == Phase.Active && q.cancelBy >= 0 && now >= q.due)
                {
                    q.cancelBy = -1;
                    changed = true;
                }
                if (q.phase == Phase.Active && now >= q.resultAt)
                {
                    q.phase = Phase.Awaiting;
                    changed = true;
                }
                if ((q.phase == Phase.Awaiting || q.phase == Phase.Final) && now >= q.confirmBy)
                {
                    q.reason = "최종 승인 기한 만료";
                    Close(g, q, Phase.Invalid, now);
                    changed = true;
                }
            }
            return changed;
        }

        public static int MaxStake(int template)
        {
            if (template < 0 || template >= Templates.Length) return 100;
            return Math.Max(1, Templates[template].stars - 1) * 100;
        }

        private static bool Low(int template) { return template < 0 || Templates[template].stars <= 2; }

        // Previously approved quests are the budget ledger. Cancellations and losses
        // free the reward reservation but only invalidation returns a consumed slot.
        private static int Quote(Game g, int owner, long resultAt, int template, int stake, out bool available)
        {
            int live = 0, paid = 0, slots = 0, total = 0, low = 0;
            available = true;
            if (template == -2) return 100;
            int raw = stake * (template < 0 || Templates[template].stars == 1 ? 50 : Low(template) ? 75 : 100) / 100;
            if (g.practice) return raw;
            foreach (Quest q in g.quests)
            {
                if (q.owner != owner || q.tutorial || q.rescue) continue;
                if (Active(q)) live++;
                if (Date(q.resultAt) != Date(resultAt)) continue;
                if (Active(q) || q.phase == Phase.Success)
                {
                    total += q.bonus;
                    if (Low(q.template)) low += q.bonus;
                }
                else if (q.phase != Phase.Failure && q.phase != Phase.Canceled) continue;
                slots++;
                if (q.stake > 0) paid++;
            }
            available = live < 5 && slots < 5 && (stake == 0 || paid < 2);
            return Math.Max(0, Math.Min(raw, Math.Min(300 - total, Low(template) ? 100 - low : 300)));
        }

        public static int Bonus(Game g, int template, int stake, int minutes, int delay = 0)
        {
            bool available;
            return Quote(g, g.turn, Now() + 60L * (minutes + (long)delay), template, stake, out available);
        }

        private static Quest Add(Game g)
        {
            Quest q = new Quest { id = g.quests.Count + 1, owner = g.turn };
            g.quests.Add(q);
            return q;
        }

        private static void Copy(QuestVersion target, QuestVersion source)
        {
            target.version = source.version;
            target.title = source.title;
            target.category = source.category;
            target.condition = source.condition;
            target.template = source.template;
            target.stars = source.stars;
            target.stake = source.stake;
            target.minutes = source.minutes;
            target.delay = source.delay;
            target.minMinutes = source.minMinutes;
            target.due = source.due;
            target.resultAt = source.resultAt;
            target.approveBy = source.approveBy;
            target.confirmBy = source.confirmBy;
        }

        public static string Tutorial(Game g)
        {
            Tick(g);
            if (g.players[g.turn].tutorialDone) return "첫 퀘스트를 이미 완료했어요.";
            foreach (Quest q in g.quests)
                if (q.tutorial && q.owner == g.turn && !Closed(q)) return "진행 중인 첫 퀘스트가 있어요.";
            return Write(g, -2, 100, 1440, "첫 퀘스트", "오늘 자기 전에 물 한 잔 더 마시기", 1, null, 0, 0, true);
        }

        public static string Draft(Game g, int template, int stake, int minutes, string title = "", string condition = "",
                                   int stars = 1, Quest edit = null, int delay = 0, int minMinutes = 0)
        {
            if (template < -1) return "특별 퀘스트는 따로 시작해 주세요.";
            return Write(g, template, stake, minutes, title, condition, stars, edit, delay, minMinutes, false);
        }

        public static string Submit(Game g, int template, int stake, int minutes, string title = "", string condition = "",
                                    int stars = 1, Quest edit = null, int delay = 0, int minMinutes = 0)
        {
            if (template < -1) return "특별 퀘스트는 따로 시작해 주세요.";
            return Write(g, template, stake, minutes, title, condition, stars, edit, delay, minMinutes, true);
        }

        private static string Write(Game g, int template, int stake, int minutes, string title, string condition,
                                    int stars, Quest edit, int delay, int minMinutes, bool submit)
        {
            Tick(g);
            if (edit != null && (!Owns(g, edit) || edit.tutorial || (edit.phase != Phase.Change && edit.phase != Phase.Draft)))
                return "본인의 수정 요청 또는 초안만 고칠 수 있어요.";
            if (template >= Templates.Length) return "퀘스트를 골라 주세요.";
            if (submit && template != -2 && !g.players[g.turn].tutorialDone) return "첫 퀘스트를 먼저 완료해 주세요.";
            if (stake < 0 || stake % 100 != 0 || stake > MaxStake(template)) return "걸 수 있는 코인 범위를 확인해 주세요.";
            if (submit && stake > 0 && template != -2 && g.paused) return "두 사람이 정산 규칙을 다시 확인해 주세요.";
            Template fixedQuest = template >= 0 ? Templates[template] : null;
            if (fixedQuest != null)
            {
                title = fixedQuest.title;
                condition = fixedQuest.condition;
                stars = fixedQuest.stars;
                minMinutes = fixedQuest.minutes;
            }
            title = (title ?? "").Trim();
            condition = (condition ?? "").Trim();
            if (submit && (title.Length == 0 || condition.Length == 0)) return "제목과 성공 조건을 적어 주세요.";
            if (stars < 1 || stars > 4) return "난이도는 별 1개부터 4개까지예요.";
            if (minMinutes < 0 || delay < 0 || minutes < 0) return "시간을 확인해 주세요.";
            if (submit && !g.practice && minutes <= minMinutes) return "수행 마감은 최소 수행 시간보다 길게 잡아 주세요.";
            long due = Now() + Math.Max(1, minutes) * 60L;
            long resultAt = due + delay * 60L;
            if (submit && edit != null && edit.versions.Count > 0)
            {
                QuestVersion last = edit.versions[edit.versions.Count - 1];
                if (last.template == template && last.title == title && last.condition == condition && last.stars == stars &&
                    last.stake == stake && last.minutes == minutes && last.delay == delay && last.minMinutes == minMinutes)
                    return "기존 제안에서 한 가지 이상 바꿔 주세요.";
            }
            Quest q = edit ?? Add(g);
            q.template = template;
            q.tutorial = template == -2;
            q.category = fixedQuest == null ? (q.tutorial ? "식습관" : "자유 입력") : fixedQuest.category;
            q.stars = stars;
            q.title = title;
            q.condition = condition;
            q.stake = stake;
            q.minutes = minutes;
            q.delay = delay;
            q.minMinutes = minMinutes;
            q.due = due;
            q.resultAt = resultAt;
            q.confirmBy = resultAt + Day;
            q.approveBy = due - (g.practice ? 0L : minMinutes * 60L);
            bool available;
            q.bonus = Quote(g, q.owner, resultAt, template, stake, out available);
            q.phase = submit ? Phase.Pending : Phase.Draft;
            if (submit)
            {
                q.version++;
                q.reason = "";
                QuestVersion snapshot = new QuestVersion();
                Copy(snapshot, q);
                q.versions.Add(snapshot);
            }
            return null;
        }

        private static bool Owns(Game g, Quest q) { return g.quests.Contains(q) && q.owner == g.turn; }
        private static bool Partner(Game g, Quest q) { return g.quests.Contains(q) && q.owner != g.turn; }
        private const string Wrong = "담당자나 퀘스트 상태를 확인해 주세요.";

        public static string Recall(Game g, Quest q)
        {
            Tick(g);
            if (!Owns(g, q) || q.phase != Phase.Pending) return Wrong;
            Close(g, q, q.tutorial ? Phase.Discarded : Phase.Draft, Now());
            return null;
        }

        public static string Change(Game g, Quest q, string reason = "")
        {
            Tick(g);
            if (!Partner(g, q) || q.phase != Phase.Pending || q.tutorial) return Wrong;
            q.phase = Phase.Change;
            q.reason = reason ?? "";
            return null;
        }

        public static string Discard(Game g, Quest q)
        {
            Tick(g);
            if (!Owns(g, q) || (q.phase != Phase.Change && q.phase != Phase.Draft)) return Wrong;
            Close(g, q, Phase.Discarded, Now());
            return null;
        }

        public static string Approve(Game g, Quest q, bool predictSuccess)
        {
            Tick(g);
            if (!Partner(g, q) || q.phase != Phase.Pending) return Wrong;
            Player p = g.players[q.owner];
            if (q.tutorial == p.tutorialDone) return "첫 퀘스트 상태를 확인해 주세요.";
            if (!q.tutorial && q.stake > 0 && g.paused) return "두 사람이 정산 규칙을 다시 확인해 주세요.";
            bool available;
            int bonus = Quote(g, q.owner, q.resultAt, q.template, q.stake, out available);
            if (p.coins < q.stake || !available) return "승인할 수 없어요. 도전자에게 잔액과 일일 한도 확인을 요청해 주세요.";
            if (q.bonus != bonus)
            {
                q.bonus = bonus;
                return "예상 보너스가 바뀌었어요. 금액을 확인한 후 다시 승인해 주세요.";
            }
            p.coins -= q.stake;
            q.prediction = predictSuccess;
            q.phase = Phase.Active;
            return null;
        }

        public static string Finish(Game g, Quest q)
        {
            Tick(g);
            if (!g.practice || !g.quests.Contains(q) || q.phase != Phase.Active) return Wrong;
            q.cancelBy = -1;
            q.due = q.resultAt = Now();
            q.confirmBy = q.resultAt + Day;
            q.phase = Phase.Awaiting;
            return null;
        }

        public static string Cancel(Game g, Quest q)
        {
            Tick(g);
            if (!g.quests.Contains(q) || q.phase != Phase.Active || Now() >= q.due || q.cancelBy == g.turn) return Wrong;
            if (q.cancelBy < 0) q.cancelBy = g.turn;
            else Close(g, q, Phase.Canceled, Now());
            return null;
        }

        public static string DeclineCancel(Game g, Quest q)
        {
            Tick(g);
            if (!g.quests.Contains(q) || q.phase != Phase.Active || q.cancelBy != 1 - g.turn) return Wrong;
            q.cancelBy = -1;
            return null;
        }

        public static string Reject(Game g, Quest q)
        {
            Tick(g);
            if (!Partner(g, q)) return Wrong;
            if (q.phase == Phase.Pending) Close(g, q, Phase.Rejected, Now());
            else if (q.phase == Phase.Awaiting || q.phase == Phase.Final)
            {
                q.reason = q.phase == Phase.Final ? "최종 승인 거절" : "판정 거절";
                Close(g, q, Phase.Invalid, Now());
            }
            else return Wrong;
            return null;
        }

        public static string Result(Game g, Quest q, bool success)
        {
            Tick(g);
            if (!Partner(g, q) || (q.phase != Phase.Awaiting && q.phase != Phase.Final)) return Wrong;
            q.result = success;
            q.phase = Phase.Final;
            return null;
        }

        public static string Confirm(Game g, Quest q)
        {
            Tick(g);
            if (!Partner(g, q)) return Wrong;
            if (q.phase == Phase.Success || q.phase == Phase.Failure) return null;
            if (q.phase != Phase.Final) return Wrong;
            Close(g, q, q.result ? Phase.Success : Phase.Failure, Now());
            return null;
        }

        private static void Close(Game g, Quest q, Phase phase, long now)
        {
            bool started = Active(q);
            q.phase = phase;
            q.closed = Closed(q) ? now : 0;
            q.cancelBy = -1;
            if (!started) return;
            Player p = g.players[q.owner];
            if (phase != Phase.Failure || q.tutorial) p.coins += q.stake;
            if (phase == Phase.Canceled) return;
            if (q.tutorial) p.tutorialDone = true;
            if (phase == Phase.Invalid)
            {
                if (!g.practice && !q.tutorial && q.stake > 0)
                {
                    q.invalidId = ++g.invalidCount;
                    int recent = 0;
                    foreach (Quest past in g.quests)
                        if (past.invalidId > g.reviewedThrough && past.closed > now - 7 * Day) recent++;
                    if (recent >= 3) g.paused = true;
                }
                return;
            }
            if (!q.tutorial)
            {
                g.chemistry = Math.Min(10, g.chemistry + 1);
                p.streak = phase == Phase.Success ? p.streak + 1 : 0;
            }
            if (phase != Phase.Success) return;
            p.coins += q.bonus;
            p.hatched = true;
            if (!q.tutorial && ++p.successes == 60) p.owned[24 + p.species] = true;
            int boost = p.streak >= 10 ? 30 : p.streak >= 5 ? 20 : p.streak >= 3 ? 10 : 0;
            int gain = q.tutorial ? 10 : Xp[q.stars] * (100 + boost) / 100;
            while (p.level < 50 && gain > 0)
            {
                int amount = Math.Min(gain, NeedXp(p) - p.xp);
                p.xp += amount;
                q.xp += amount;
                gain -= amount;
                if (p.xp == NeedXp(p)) { p.level++; p.xp = 0; }
            }
        }

        public static string Review(Game g)
        {
            if (!g.paused || g.reviewedBy == g.turn) return Wrong;
            if (g.reviewedBy < 0) g.reviewedBy = g.turn;
            else
            {
                g.reviewedBy = -1;
                g.reviewedThrough = g.invalidCount;
                g.paused = false;
            }
            return null;
        }

        public static bool CanRescue(Game g)
        {
            if (g.players[g.turn].coins >= 100 || Locked(g, g.turn) > 0) return false;
            if (g.practice) return true;
            int recent = 0;
            long now = Now();
            foreach (Quest q in g.quests)
                if (q.owner == g.turn && q.rescue && q.closed > now - 30 * Day)
                {
                    if (q.closed > now - 7 * Day || ++recent >= 2) return false;
                }
            return true;
        }

        public static string Rescue(Game g)
        {
            Tick(g);
            if (!CanRescue(g)) return "잔액과 최근 구조 기록을 확인해 주세요.";
            Quest q = Add(g);
            q.template = -3;
            q.rescue = true;
            q.phase = Phase.Success;
            q.result = true;
            q.closed = q.resultAt = q.due = Now();
            q.category = "식습관";
            q.title = "구조 퀘스트";
            q.condition = "오늘 물 3잔 마시기";
            q.bonus = 100;
            g.players[g.turn].coins += q.bonus;
            return null;
        }

        public static string JoinBoss(Game g)
        {
            Tick(g);
            if (g.bossDone) return "이미 마친 협동전이에요.";
            if (g.chemistry < 10) return "케미를 10칸 채워 주세요.";
            if (!g.practice && !Weekend()) return "주말에 참여할 수 있어요.";
            if (g.bossFirst == g.turn) return "파트너의 참여를 기다리고 있어요.";
            if (g.bossFirst < 0) g.bossFirst = g.turn;
            else
            {
                g.bossPower = Power(g.players[0]) + Power(g.players[1]);
                g.bossDone = true;
                g.bossWon = g.bossPower >= g.bossTarget;
                if (g.bossWon) foreach (Player p in g.players) p.tickets++;
            }
            return null;
        }

        public static string ResetBoss(Game g)
        {
            if (!g.practice || !g.bossDone) return Wrong;
            StartWeek(g, Week(Now()));
            return null;
        }
    }
}
