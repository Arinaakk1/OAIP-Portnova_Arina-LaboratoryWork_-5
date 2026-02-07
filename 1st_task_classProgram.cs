class Program
{
    static void Main()
    {
        Console.WriteLine("Точка 1");
        Point p1 = new Point();
        p1.Input();
        Console.WriteLine("\nТочка 2 ");
        Point p2 = new Point();
        p2.Input();
        Console.WriteLine("\nИсходные точки:");
        p1.Display();
        p2.Display();
        Console.Write("\nНа сколько переместить первую точку по X? ");
        double dx = double.Parse(Console.ReadLine());
        p1.MoveX(dx);
        Console.Write("На сколько переместить вторую точку по Y? ");
        double dy = double.Parse(Console.ReadLine());
        p2.MoveY(dy);
        Console.WriteLine("\nПосле перемещения:");
        p1.Display();
        p2.Display();
        Console.WriteLine($"\nРасстояние от p1 до начала координат: {p1.DistanceToOrigin()}");
        Console.WriteLine($"Расстояние от p2 до начала координат: {p2.DistanceToOrigin()}");
        Console.WriteLine($"Расстояние между p1 и p2: {p1.DistanceTo(p2)}");
    }
}

