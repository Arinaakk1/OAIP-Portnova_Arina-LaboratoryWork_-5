class Program
{
    static void Main()
    {
        Time t = new Time();
        t.Read();
        t.Display();
        Console.WriteLine("Всего минут: " + t.minutes());
    }
}