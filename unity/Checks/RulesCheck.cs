// Build with Assets/Scripts/Rules.cs and Gear.cs as one console assembly.
using System;
using System.IO;
using System.Xml.Serialization;
using Betchu;

static class RulesCheck
{
    static long now;
    static int assertions;

    static void Check(bool pass, string message)
    {
        assertions++;
        if (!pass) throw new Exception(message);
    }

    static void Ok(string error) { Check(error == null, error); }
    static void Denied(string error) { Check(!String.IsNullOrEmpty(error), "Action should have been denied"); }
    static Quest Last(Game g) { return g.quests[g.quests.Count - 1]; }

    static Game New(bool practice)
    {
        // Saturday, January 3, 2026, 09:00 KST
        now = (new DateTime(2026, 1, 3) - new DateTime(1970, 1, 1)).Ticks / TimeSpan.TicksPerSecond;
        return Rules.New(practice, "나무", 3, "밤하늘", 0);
    }

    static Game RoundTrip(Game g)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(Game));
        using (MemoryStream stream = new MemoryStream())
        {
            serializer.Serialize(stream, g);
            stream.Position = 0;
            return (Game)serializer.Deserialize(stream);
        }
    }

    static Quest Start(Game g, int template, int stake, int minutes)
    {
        g.turn = 0;
        Ok(Rules.Submit(g, template, stake, minutes));
        Quest q = Last(g);
        g.turn = 1;
        Ok(Rules.Approve(g, q, false));
        return q;
    }

    static void Settle(Game g, Quest q, bool success)
    {
        g.turn = 1 - q.owner;
        if (g.practice) Ok(Rules.Finish(g, q));
        else now = q.resultAt;
        Ok(Rules.Result(g, q, success));
        Ok(Rules.Confirm(g, q));
    }

    static void TutorialAndGrowth()
    {
        Game g = New(true);
        Player p = g.players[0];
        Check(Rules.Templates.Length == 20 && Rules.Power(p) == 700 && Rules.Stage(p) == 0, "Initial state");
        Denied(Rules.Submit(g, 0, 0, 1));
        Ok(Rules.Tutorial(g));
        Denied(Rules.Tutorial(g));
        Quest q = Last(g);
        Denied(Rules.Approve(g, q, true));
        g.turn = 1;
        Ok(Rules.Approve(g, q, true));
        Check(q.prediction && p.coins == 900 && Rules.Locked(g, 0) == 100, "Reservation");
        Denied(Rules.Result(g, q, true));
        Ok(Rules.Finish(g, q));
        Ok(Rules.Result(g, q, false));
        Check(p.coins == 900 && !p.tutorialDone, "No provisional settlement");
        Ok(Rules.Result(g, q, true));
        Ok(Rules.Confirm(g, q));
        Ok(Rules.Confirm(g, q));
        Check(p.coins == 1100 && p.xp == 10 && p.tutorialDone && Rules.Stage(p) == 1 && p.successes == 0 && p.streak == 0 && g.chemistry == 0, "Tutorial paid once");
        Ok(Rules.Tutorial(g));
        g.turn = 0;
        Denied(Rules.Tutorial(g));
        q = Last(g);
        Ok(Rules.Approve(g, q, true));
        Settle(g, q, false);
        Player b = g.players[1];
        Check(b.coins == 1000 && b.tutorialDone && Rules.Stage(b) == 0, "Failed tutorial refunded");
        g.turn = 1;
        Ok(Rules.Submit(g, -1, 100, 2, "정리", "책 세 권 꽂기", 4));
        q = Last(g);
        g.turn = 0;
        Ok(Rules.Approve(g, q, false));
        Settle(g, q, true);
        Check(b.coins == 1050 && b.successes == 1 && Rules.Stage(b) == 1, "Free entry bonus and late hatch");

        for (int n = 1; n <= 80; n++)
        {
            q = Start(g, 7, 300, 1);
            Settle(g, q, true);
            Check(q.xp == (n < 3 ? 70 : n < 5 ? 77 : n < 10 ? 84 : 91), "Streak XP");
            Check(p.successes == n && Rules.Stage(p) == (n < 20 ? 1 : n < 40 ? 2 : 3), "Growth");
            Check(p.owned[27] == (n >= 60), "Mastery item");
            if (n == 1) Check(p.level == 2 && p.xp == 0, "First level");
        }
        Check(p.coins == 25100 && g.chemistry == 10, "Practice limits");
        Ok(Rules.JoinBoss(g));
        Denied(Rules.JoinBoss(g));
        g.turn = 0;
        Ok(Rules.JoinBoss(g));
        Denied(Rules.JoinBoss(g));
        Check(g.bossWon && g.bossDone && b.tickets == 1 && p.tickets == 1, "Two-person boss");
        Ok(Rules.ResetBoss(g));
        Check(!g.bossDone && g.chemistry == 0, "Practice reset");
        p.level = 49;
        p.xp = Rules.NeedXp(p) - 3;
        q = Start(g, 0, 0, 5);
        Settle(g, q, true);
        Check(p.level == 50 && p.xp == 0 && q.xp == 3 && Rules.NeedXp(p) == 0, "Level cap");
        Settle(g, Start(g, 0, 100, 5), false);
        Check(p.streak == 0 && p.coins == 25000 && p.successes == 81, "Regular failure");
    }

    static void VersionsAndTime()
    {
        Game g = New(false);
        Ok(Rules.Draft(g, 0, 100, 10));
        Quest q = Last(g);
        Denied(Rules.Submit(g, 0, 100, 10, edit:q));
        g.players[0].tutorialDone = true;
        Denied(Rules.Submit(g, 3, 200, 30, edit:q));
        Denied(Rules.Submit(g, -1, 200, 90, "퀘스트", "행동", 4, q));
        Ok(Rules.Submit(g, 3, 200, 31, edit:q));
        Ok(Rules.Recall(g, q));
        Denied(Rules.Submit(g, 3, 200, 31, edit:q));
        Ok(Rules.Submit(g, 3, 100, 31, edit:q));
        g.turn = 1;
        Ok(Rules.Change(g, q, "시간을 늘려 줘"));
        g.turn = 0;
        Ok(Rules.Submit(g, 3, 100, 60, edit:q, delay:5));
        Check(q.version == 3 && q.versions[0].stake == 200 && q.versions[1].minutes == 31, "Version history");
        g.turn = 1;
        Ok(Rules.Approve(g, q, false));
        Denied(Rules.Finish(g, q));
        Ok(Rules.Cancel(g, q));
        Denied(Rules.Cancel(g, q));
        g.turn = 0;
        Ok(Rules.DeclineCancel(g, q));
        g = RoundTrip(g);
        q = Last(g);
        Check(q.versions.Count == 3 && g.players[0].coins == 900 && g.players[0].equipped.Length == 3, "XML round trip");
        now = q.due;
        Denied(Rules.Cancel(g, q));
        g.turn = 1;
        Denied(Rules.Result(g, q, true));
        now = q.resultAt;
        Ok(Rules.Result(g, q, true));
        now = q.confirmBy;
        Denied(Rules.Confirm(g, q));
        Check(q.phase == Phase.Invalid && g.players[0].coins == 1000 && g.chemistry == 0, "Deadline refund");
        g.turn = 0;
        Ok(Rules.Submit(g, 4, 100, 61));
        q = Last(g);
        now = q.approveBy;
        Denied(Rules.Recall(g, q));
        Check(q.phase == Phase.Expired && Rules.Locked(g, 0) == 0, "Approval cutoff");
    }

    static void BudgetAndRescue()
    {
        Game g = New(false);
        Player p = g.players[0];
        p.tutorialDone = true;
        Quest q = Start(g, 1, 100, 60);
        Settle(g, q, true);
        q = Start(g, 1, 100, 60);
        Check(q.bonus == 25, "Low-tier daily cap");
        Ok(Rules.Cancel(g, q));
        g.turn = 0;
        Ok(Rules.Cancel(g, q));
        Check(p.coins == 1075 && p.streak == 1, "Cancellation refunded");
        Ok(Rules.Submit(g, 0, 100, 3));
        g.turn = 1;
        Denied(Rules.Approve(g, Last(g), false));
        for (int i = 0; i < 3; i++) Settle(g, Start(g, 0, 0, 1), true);
        g.turn = 0;
        Ok(Rules.Submit(g, 0, 0, 1));
        g.turn = 1;
        Denied(Rules.Approve(g, Last(g), false));
        now += 86400;
        q = Start(g, 7, 300, 181);
        Check(q.bonus == 300, "Budget renewed");
        q = Start(g, 7, 300, 182);
        Check(q.bonus == 0, "Daily total");
        p.coins = 0;
        g.turn = 0;
        Denied(Rules.Rescue(g));
        g = New(false);
        p = g.players[0];
        p.coins = 20;
        Ok(Rules.Rescue(g));
        Check(p.coins == 120 && p.xp == 0 && g.chemistry == 0, "Rescue reward");
        p.coins = 20;
        Denied(Rules.Rescue(g));
        now += 7 * 86400;
        Ok(Rules.Rescue(g));
        p.coins = 20;
        now += 7 * 86400;
        Denied(Rules.Rescue(g));
        now += 16 * 86400;
        Ok(Rules.Rescue(g));
    }

    static void SafeguardsAndWeek()
    {
        Game g = New(false);
        g.players[0].tutorialDone = true;
        for (int i = 0; i < 3; i++)
        {
            Quest q = Start(g, 0, 100, 1);
            now = q.resultAt;
            Ok(Rules.Reject(g, q));
        }
        Check(g.paused && g.players[0].coins == 1000, "Three invalidations");
        g.turn = 0;
        Ok(Rules.Submit(g, 0, 0, 1));
        Denied(Rules.Submit(g, 0, 100, 1));
        Ok(Rules.Review(g));
        Denied(Rules.Review(g));
        g.turn = 1;
        Ok(Rules.Review(g));
        Check(!g.paused && Rules.Weekend() && g.bossTarget == 1700, "Weekend");
        g.chemistry = 10;
        g.turn = 0;
        Ok(Rules.JoinBoss(g));
        g.players[0].owned[7] = true;
        g.players[0].equipped[0] = 7;
        g.turn = 1;
        Ok(Rules.JoinBoss(g));
        Check(g.bossPower == 2200 && g.bossWon, "Equipment sampled on second join");
        Denied(Rules.ResetBoss(g));
        now += 39 * 3600;
        Check(Rules.Tick(g) && !Rules.Weekend() && g.bossTarget == 1700 && g.players[0].weekPower == 1500, "Monday KST snapshot");
        g.chemistry = 10;
        Denied(Rules.JoinBoss(g));
        g = New(false);
        g.chemistry = 10;
        Ok(Rules.JoinBoss(g));
        g.turn = 1;
        Ok(Rules.JoinBoss(g));
        Check(!g.bossWon && g.bossDone && g.players[1].tickets == 0, "No loss or reward on failed fight");
    }

    public static int Main()
    {
        try
        {
            Rules.Clock = delegate { return now; };
            TutorialAndGrowth();
            VersionsAndTime();
            BudgetAndRescue();
            SafeguardsAndWeek();
            Console.WriteLine("Rules OK: {0} assertions", assertions);
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("Failure at assertion {0}", assertions);
            for (; e != null; e = e.InnerException)
                Console.Error.WriteLine("{0}: {1}", e.GetType().Name, e.Message);
            return 1;
        }
    }
}
