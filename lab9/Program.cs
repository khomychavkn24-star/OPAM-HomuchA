using System;

public static class Program
{
    public static readonly Func<int, int, int> Cmp = (x, y) => x.CompareTo(y);
    public static readonly string[] Names = { "Вставки", "Рекурсивне злиття", "Шелл" };
    public static readonly SortAlgorithm<int>[] Algorithms = { Sorts.Insertion, Sorts.MergeRecursive, Sorts.Shell };
    public static void Main()
    {
        var r = new Report(); r.Line("# Результати лабораторної 9"); r.Line("Анастасія Хомич. N = 28, K = 1, a = 1, b = 0, c = 3"); r.EnvironmentInfo();
        Trace(r); Edges(r); Counters(r); Stability.Run(r); Measurements.Run(r); r.Save("Results.md");
    }
    public static int[] Input(int n, int kind)
    {
        var a = Data.Numbers(n, 28, 0, 20);
        if (kind > 0) Array.Sort(a); // Підготовка входу поза власними сортуваннями.
        if (kind == 2)
            for (int i = 0; i < a.Length / 2; i++) { int t = a[i]; a[i] = a[a.Length - 1 - i]; a[a.Length - 1 - i] = t; }
        if (kind == 3 && a.Length > 0)
        {
            var rng = new Random(28);
            for (int i = 0; i < 1; i++) { int x = rng.Next(n), y = rng.Next(n); int t = a[x]; a[x] = a[y]; a[y] = t; }
        }
        return a;
    }
    private static void Trace(Report r)
    {
        r.Line("## 1. Трасування 7 елементів, перевірене проходами");
        var a = Data.Numbers(7, 28, 0, 20); r.Line("| Прохід | Стан | Порівняння за прохід | Записи за прохід |"); r.Line("|---|---|---:|---:|");
        r.Line($"| Вхід | {string.Join(", ", a)} | — | — |");
        for (int pass = 1; pass < a.Length; pass++)
        {
            int value = a[pass], j = pass, checks = 0, moves = 0;
            while (j > 0)
            {
                checks++;
                if (a[j - 1] <= value) break;
                a[j] = a[j - 1];
                j--;
                moves++;
            }
            if (j != pass)
            {
                a[j] = value;
                moves++;
            }
            r.Line($"| {pass} | {string.Join(", ", a)} | {checks} | {moves} |");
        }
        r.Line();
    }

    private static void Counters(Report r)
    {
        r.Line("## 4. Порівняння / записи елементів у масиви");
        r.Line("Рахуються записи як в основний масив, так і в буфер T[]. Присвоєння локальній змінній та службові частоти не враховуються. Лічильники long, бо на n=100000 int переповнюється.");
        for (int alg = 0; alg < Algorithms.Length; alg++)
        {
            r.Line(); r.Line("### " + Names[alg]); r.Line("| n | Випадковий | Відсортований | Навпаки | Майже |"); r.Line("|---:|---|---|---|---|");
            foreach (int n in new[] { 100, 1000, 10000 })
            {
                string row = $"| {n}";
                for (int kind = 0; kind < 4; kind++)
                {
                    var original = Input(n, kind); var a = (int[])original.Clone(); Algorithms[alg](a, Cmp, out long c, out long m); Checks.Verify(original, a, Cmp);
                    if (alg == 0 && kind == 1) Bench.Check(c == n - 1 && m == 0, "Вставки на впорядкованому");
                    row += $" | {c} / {m}";
                }
                r.Line(row + " |");
            }
        }
        var randomInput = Input(10000, 0); var b = (int[])randomInput.Clone(); var merge = (int[])randomInput.Clone();
        Sorts.Insertion(b, Cmp, out long bc, out _); Sorts.MergeRecursive(merge, Cmp, out long mc, out _);
        r.Line(); r.Line($"Відношення порівнянь вставок до злиття на випадкових n=10000: {Bench.F((double)bc / mc)} (лекційне 376 — інша модель і вхід)."); r.Line();
    }
    private static void Edges(Report r)
    {
        r.Line("## Крайові випадки"); r.Line("| Вхід | Очікувано | Отримано |"); r.Line("|---|---|---|");
        int[][] inputs = { Array.Empty<int>(), new[] { 5 }, new[] { 1, 2 }, new[] { 2, 1 }, new[] { 7, 7, 7, 7 }, new[] { 2, 2, 2, 1, 1, 1 } };
        foreach (var input in inputs)
        {
            foreach (var sort in Algorithms)
            { var a = (int[])input.Clone(); sort(a, Cmp, out _, out _); Checks.Verify(input, a, Cmp); }
            r.Line($"| [{string.Join(",", input)}] | IsSorted і IsPermutationOf = true | усі три алгоритми: true / true, OK |");
        }
        // Додаткові розміри перевіряють неповні хвости злиття.
        for (int n = 0; n <= 257; n++)
        {
            var original = Input(n, 0);
            foreach (var sort in Algorithms) { var a = (int[])original.Clone(); sort(a, Cmp, out _, out _); Checks.Verify(original, a, Cmp); }
        }
        var equal = new int[10000];
        Sorts.MergeRecursive(equal, Cmp, out long c, out long m);
        r.Line($"10000 рівних елементів: {c} порівнянь, {m} записів. За рівності під час злиття першим береться лівий елемент.");
        r.Line("Додатково перевірено масиви всіх довжин 0–257."); r.Line();
    }
}
