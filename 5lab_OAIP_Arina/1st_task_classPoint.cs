using System;
class Point
{
    public double x;
    public double y;
    public void Input()
    {
        Console.Write("Введите X: ");
        x = double.Parse(Console.ReadLine());

        Console.Write("Введите Y: ");
        y = double.Parse(Console.ReadLine());
    }
    public void MoveX(double dx)
    {
        x += dx;
    }
    public void MoveY(double dy)
    {
        y += dy;
    }
    public double DistanceToOrigin()
    {
        return Math.Sqrt(x * x + y * y);
    }
    public double DistanceTo(Point other)
    {
        double dx = this.x - other.x;
        double dy = this.y - other.y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
    public void Display()
    {
        Console.WriteLine($"Точка: ({x}, {y})");
    }
}