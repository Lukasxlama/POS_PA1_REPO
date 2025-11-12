using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Diagnostics;

record class PrimeCalculator(int ThreadId)
{
    public readonly int ThreadId = ThreadId;
    public static int NumberOfThreads = 1;
    public static int Limit = 16_000;

    public static int maxPrim, number, tests = 0;
    public static List<int> prims = [2, 3];
    
    public void CalcPrimes()
    {
        int i = 5 + ThreadId * NumberOfThreads;
        tests = 0;
        while (i < Limit)
        {
            int maxTeiler = (int)Math.Sqrt(i) + 1;
            int j = 0;
            while (true)
            {
                int n = prims[j];
                int rest = (i % n);
                ++tests;
                if (rest == 0)
                    break;
                if (n >= maxTeiler)
                {
                    prims.Add(i);
                    break;
                }
                ++j;
            }
            i += NumberOfThreads;
        }
        number = prims.Count;
        maxPrim = prims[number - 1];
    }
}
