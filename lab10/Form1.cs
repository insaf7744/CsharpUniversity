using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab10;

public partial class Form1 : Form
{
    private const int LIMIT = 10_000_000;

    public Form1()
    {
        InitializeComponent();
        gridResults.Columns.Add("Threads", "Потоков");
        gridResults.Columns.Add("Time", "Время (мс)");
        gridResults.Columns.Add("Speedup", "Ускорение");
        gridResults.Columns.Add("Efficiency", "Эффективность");
    }

    private void buttonRun_Click(object sender, EventArgs e)
    {
        buttonRun.Enabled = false;
        gridResults.Rows.Clear();
        labelStatus.Text = "Замер последовательного выполнения...";

        Task.Run(() =>
        {
            Stopwatch sw = Stopwatch.StartNew();
            long serialCount = SerialCount();
            sw.Stop();
            long serialTime = sw.ElapsedMilliseconds;

            Invoke(new MethodInvoker(() =>
            {
                labelResult.Text = $"Найдено: {serialCount}";
                labelStatus.Text = $"Последовательно: {serialTime} мс. Замер параллельный...";
            }));

            int[] limits = { 1, 2, 4, 8, 12, 16 };
            foreach (int n in limits)
            {
                long elapsed = MeasureParallel(n);
                double speedup = (double)serialTime / elapsed;
                double eff = speedup / n;
                Invoke(new MethodInvoker(() =>
                    gridResults.Rows.Add(n, elapsed, $"{speedup:F2}", $"{eff:F2}")));
            }

            Invoke(new MethodInvoker(() =>
            {
                labelStatus.Text = "Готово";
                buttonRun.Enabled = true;
            }));
        });
    }

    private long SerialCount()
    {
        long count = 0;
        for (int i = 1; i <= LIMIT; i++)
            if (TestNumber(i)) count++;
        return count;
    }

    private long MeasureParallel(int maxThreads)
    {
        long total = 0;
        var opts = new ParallelOptions { MaxDegreeOfParallelism = maxThreads };

        Stopwatch sw = Stopwatch.StartNew();
        Parallel.For(1, LIMIT + 1, opts,
            () => 0L,
            (i, state, local) =>
            {
                if (TestNumber(i)) local++;
                return local;
            },
            local => Interlocked.Add(ref total, local));
        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    private bool TestNumber(int n)
    {
        if (!IsPalindrome(n)) return false;
        long sq = (long)n * n;
        return IsPalindrome(sq);
    }

    private bool IsPalindrome(long n)
    {
        string s = n.ToString();
        int i = 0, j = s.Length - 1;
        while (i < j) { if (s[i] != s[j]) return false; i++; j--; }
        return true;
    }
}
