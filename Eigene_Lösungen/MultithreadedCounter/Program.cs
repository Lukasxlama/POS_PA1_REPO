using static MultithreadedCounter;

class Program
{
    static uint numberOfThreads = 0;

    public static void Main(string[] args)
    {
        try
        {
            numberOfThreads = 50; // Convert.ToUInt32(args[0]);
            MultithreadedCounter.IncrementsPerThread = 100000; // Convert.ToUInt32(args[1]);
        }

        catch (Exception e)
        {
            Console.WriteLine("Could not convert arguments: {0}", e.Message);
            throw;
        }

        for(uint i = 0; i < numberOfThreads; i++)
        {
            MultithreadedCounter multithreadedCounter = new();

            ThreadStart threadStart = new(multithreadedCounter.StartWritingForThread);
            new Thread(threadStart).Start();
        }
    }
}