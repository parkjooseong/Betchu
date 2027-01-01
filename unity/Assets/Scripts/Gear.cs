using System;
using System.Collections.Generic;

namespace Betchu
{
    // IDs are stable save keys and match Resources/Art/gear{ID}.png.
    public static class Gear
    {
        public const string Version = "v1";
        public static readonly string[] Slots = { "무기", "방어구", "장신구" };
        public static readonly string[] Tiers = { "일반", "희귀", "영웅", "전설", "신화", "숙련" };
        public static readonly int[] Prices = { 100, 500, 1000 };
        public static readonly int[] Shards = { 5, 15, 40, 100, 250, 0 };
        public static readonly string[] Rates =
        {
            "일반 75% · 희귀 20% · 영웅 5%",
            "희귀 50% · 영웅 40% · 전설 10%",
            "영웅 50% · 전설 40% · 신화 10%"
        };

        public sealed class Item
        {
            public readonly string name, stats;
            public readonly int hp, atk, tier, slot, power;

            internal Item(string name, int slot, int tier, int hp, int atk)
            {
                this.name = name;
                this.slot = slot;
                this.tier = tier;
                this.hp = hp;
                this.atk = atk;
                power = hp * 5 + atk * 20;
                stats = power == 0 ? "꾸미기 전용" :
                    (hp > 0 ? "HP +" + hp : "") + (hp > 0 && atk > 0 ? " · " : "") +
                    (atk > 0 ? "ATK +" + atk : "");
            }
        }

        public static readonly Item[] Items =
        {
            new Item("새싹 나무검",    0, 0, 0, 3),
            new Item("방울 지팡이",   0, 0, 0, 5),
            new Item("불꽃검",       0, 1, 0, 8),
            new Item("별빛검",       0, 1, 0, 12),
            new Item("해일 삼지창",   0, 2, 0, 17),
            new Item("보름달 도끼",   0, 2, 0, 22),
            new Item("불사조의 깃펜", 0, 3, 0, 33),
            new Item("별을 삼킨 검",  0, 4, 0, 40),

            new Item("잎사귀 방패",   1, 0, 12, 0),
            new Item("도토리 투구",   1, 0, 18, 0),
            new Item("산호 방패",    1, 1, 30, 0),
            new Item("달토끼 망토",   1, 1, 44, 0),
            new Item("구름 갑옷",    1, 2, 70, 0),
            new Item("얼음 갑옷",    1, 2, 94, 0),
            new Item("해오름 방패",   1, 3, 134, 0),
            new Item("용비늘 투구",   1, 4, 192, 0),

            new Item("단추 반지",    2, 0, 6, 1),
            new Item("이슬 목걸이",   2, 0, 10, 2),
            new Item("사랑의 반지",   2, 1, 20, 4),
            new Item("행운의 리본",   2, 1, 22, 6),
            new Item("달빛 목걸이",   2, 2, 44, 8),
            new Item("천사 날개",    2, 2, 50, 12),
            new Item("커플왕의 왕관", 2, 3, 80, 15),
            new Item("영원의 모래시계", 2, 4, 92, 25),

            // Mastery accessories are awarded by progression, never randomly drawn.
            new Item("별고양이 귀걸이", 2, 5, 0, 0),
            new Item("물결 뿔장식",    2, 5, 0, 0),
            new Item("산호빛 지느러미", 2, 5, 0, 0),
            new Item("숲사슴 브로치",  2, 5, 0, 0)
        };

        static readonly Random RandomSource = new Random();
        static readonly List<int>[] ByTier = BuildPools();

        static List<int>[] BuildPools()
        {
            var pools = new List<int>[5];
            for (int i = 0; i < pools.Length; i++) pools[i] = new List<int>();
            for (int id = 0; id < Items.Length; id++)
            {
                int tier = Items[id].tier;
                if (tier < pools.Length) pools[tier].Add(id);
            }
            return pools;
        }

        public static string Pity(Player p, int kind)
        {
            switch (kind)
            {
                case 1: return "전설 확정까지 최대 " + (10 - p.highMiss) + "회";
                case 2: return "신화 확정까지 최대 " + (20 - p.topMiss) + "회";
                default: return "등급 확정 없음";
            }
        }

        // In this offline build the only active table is v1. Picks within a tier are uniform.
        public static int Draw(Player p, int kind, bool ticket = false, Random random = null)
        {
            if (kind < 0 || kind >= Prices.Length) return -1;
            if (ticket ? (kind != 0 || p.tickets < 1) : p.coins < Prices[kind]) return -1;

            random = random ?? RandomSource;
            int roll = random.Next(100);
            int tier = kind == 0 ? (roll < 75 ? 0 : roll < 95 ? 1 : 2)
                                : kind + (roll < 50 ? 0 : roll < 90 ? 1 : 2);
            if (kind == 1 && p.highMiss >= 9) tier = 3;
            if (kind == 2 && p.topMiss >= 19) tier = 4;
            List<int> pool = ByTier[tier];
            int id = pool[random.Next(pool.Count)];

            if (ticket) p.tickets--;
            else p.coins -= Prices[kind];
            if (kind == 1) p.highMiss = tier == 3 ? 0 : p.highMiss + 1;
            if (kind == 2) p.topMiss = tier == 4 ? 0 : p.topMiss + 1;
            if (p.owned[id]) p.shards[id] += Shards[tier];
            else p.owned[id] = true;
            p.draws.Insert(0, id);
            if (p.draws.Count > 30) p.draws.RemoveAt(30);
            return id;
        }

        static bool CanWear(Player p, int id)
        {
            return id >= 0 && id < Items.Length && p.owned[id] && (id < 24 || id == 24 + p.species);
        }

        public static bool Equip(Player p, int id)
        {
            if (!CanWear(p, id)) return false;
            p.equipped[Items[id].slot] = id;
            return true;
        }

        public static bool Unequip(Player p, int slot)
        {
            if (slot < 0 || slot >= Slots.Length || p.equipped[slot] < 0) return false;
            p.equipped[slot] = -1;
            return true;
        }

        public static bool Toggle(Player p, int id)
        {
            if (!CanWear(p, id)) return false;
            int slot = Items[id].slot;
            return p.equipped[slot] == id ? Unequip(p, slot) : Equip(p, id);
        }

        static int Bonus(Player p, bool health)
        {
            int sum = 0;
            for (int slot = 0; slot < Slots.Length; slot++)
            {
                int id = p.equipped[slot];
                if (CanWear(p, id) && Items[id].slot == slot)
                    sum += health ? Items[id].hp : Items[id].atk;
            }
            return sum;
        }

        public static int Hp(Player p) { return Bonus(p, true); }
        public static int Atk(Player p) { return Bonus(p, false); }
    }
}
