namespace Bolok;

// 새 알의 종 고르기 (YELL 2026-12-03: 「한번도 안나왔던 알이 우선순위가 높고, 한번이라도 나왔던 알은 많이 낮춰줘」)
// 안 나온 종이 남아 있으면: RepeatChance(5%) 로만 이미 나온 종(도감 met) 가운데 하나, 나머지는 안 나온 종 가운데 고르게.
// 도감이 얼마나 찼든 다시 나올 몫은 늘 5% — 무게로 나누면 도감이 거의 찼을 때 다시 나오는 몫이 커진다(46종 나온 뒤 58%).
// 다 나왔으면 모두 고르게
public static class EggPick
{
    public const double RepeatChance = .05;

    public static string Pick(IReadOnlyList<string> all, IReadOnlySet<string> met, Random rng)
    {
        int fresh = 0, seen = 0;
        foreach (var s in all) if (met.Contains(s)) seen++; else fresh++;
        if (fresh == 0 || seen == 0) return all[rng.Next(all.Count)];
        bool again = rng.NextDouble() < RepeatChance;
        int k = rng.Next(again ? seen : fresh);
        foreach (var s in all)
            if (met.Contains(s) == again && k-- == 0) return s;
        return all[^1];
    }

    public static string Check()
    {
        var all = Enumerable.Range(0, 47).Select(i => "s" + i).ToList();
        void Expect(bool ok, string what) { if (!ok) throw new Exception("알 고르기 검사 실패: " + what); }
        var rng = new Random(7);
        var cnt = new Dictionary<string, int>();
        void Even(IReadOnlySet<string> met, string what)
        {
            cnt.Clear();
            for (int i = 0; i < 47000; i++) { var p = Pick(all, met, rng); cnt[p] = cnt.GetValueOrDefault(p) + 1; }
            Expect(cnt.Count == 47 && cnt.Values.Min() > 800 && cnt.Values.Max() < 1200, what);
        }
        Even(new HashSet<string>(), "처음엔 47종이 고르게");
        const int n = 100000;
        double Again(int metCount)
        {
            var met = all.Take(metCount).ToHashSet();
            int again = 0;
            for (int i = 0; i < n; i++) if (met.Contains(Pick(all, met, rng))) again++;
            return again / (double)n;
        }
        double a1 = Again(1), a10 = Again(10), a46 = Again(46);
        foreach (var (a, m) in new[] { (a1, 1), (a10, 10), (a46, 46) })
            Expect(Math.Abs(a - RepeatChance) < .004, $"{m}종 나온 뒤 다시 나오는 몫 {a:P2} (기대 {RepeatChance:P0})");
        // 안 나온 종끼리는 고르게
        var ten = all.Take(10).ToHashSet(); cnt.Clear();
        for (int i = 0; i < 37000; i++) { var p = Pick(all, ten, rng); if (!ten.Contains(p)) cnt[p] = cnt.GetValueOrDefault(p) + 1; }
        Expect(cnt.Count == 37 && cnt.Values.Min() > 750 && cnt.Values.Max() < 1150, "안 나온 종끼리는 고르게");
        Even(all.ToHashSet(), "다 나왔으면 다시 고르게");
        return $"알 고르기: 처음 고르게 · 다시 나옴 1종 뒤 {a1:P1} · 10종 뒤 {a10:P1} · 46종 뒤 {a46:P1} · 다 나오면 고르게";
    }
}
