using System.Diagnostics;
using static PrimeCalculator;

class Program
{
    public static void Main()
    {
        PrimeCalculator.NumberOfThreads = 100;
        PrimeCalculator.Limit = 16_000_000;

        Stopwatch watch = new();
        watch.Start();

        List<Thread> threads = [];
        for(int i = 0; i < PrimeCalculator.NumberOfThreads; i++)
        {
            PrimeCalculator primeCalculator = new(i);
            ThreadStart threadStart = new(primeCalculator.CalcPrimes);
            Thread t = new(threadStart);
            t.Start();
            threads.Add(t);
        }

        foreach (Thread t in threads)
        {
            t.Join();
        }

        watch.Stop();
        Console.WriteLine("Es wurden {0} Primzahlen gefunden", PrimeCalculator.number);
        Console.WriteLine("Die höchste gefundene Primzahl ist {0}", PrimeCalculator.maxPrim);
        Console.WriteLine("Die Laufzeit betrug {0:F0} Millisekungen", watch.ElapsedMilliseconds);
        Console.WriteLine("Es wurden {0} Vergleiche durchgeführt", PrimeCalculator.tests);
    }
}