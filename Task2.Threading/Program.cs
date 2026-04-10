namespace Task2.Threading;

public static class Program
{
    public static void Main()
    {
        Task[] readers = new Task[5];
        for (int i = 0; i < 5; i++)
        {
            int id = i;
            readers[i] = Task.Run(() =>
            {
                for (int j = 0; j < 3; j++)
                {
                    int val = Server.GetCount();
                    Console.WriteLine($"Читатель {id} прочитал: {val}");
                    Thread.Sleep(50); //test delay
                }
            });
        }

        Task[] writers = new Task[2];
        for (int i = 0; i < 2; i++)
        {
            int id = i;
            writers[i] = Task.Run(() =>
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"Писатель {id} начал запись...");
                    Server.AddToCount(10);
                    Console.WriteLine($"Писатель {id} закончил запись.");
                    Thread.Sleep(100); //test delay
                }
            });
        }

        Task.WaitAll(readers);
        Task.WaitAll(writers);

        Console.WriteLine($"Итоговое значение: {Server.GetCount()}");
    }
}