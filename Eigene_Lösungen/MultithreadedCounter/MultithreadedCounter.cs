using System.Diagnostics.Metrics;

class MultithreadedCounter
{
    private static uint currentThreadId = 2;
    private uint ThreadId;

    public static uint IncrementsPerThread { get; set; }

    public MultithreadedCounter()
    {
        ThreadId = currentThreadId;
        currentThreadId++;
    }

    public void StartWritingForThread()
    {
        for(uint i = 0; i < IncrementsPerThread; i++)
        {
            if (i % ThreadId == 0)
            {
                Console.WriteLine("ID: {0,3} Counter: {1,8} Modulo: {2}", ThreadId, i, i % ThreadId);
            }
        }
    }
}