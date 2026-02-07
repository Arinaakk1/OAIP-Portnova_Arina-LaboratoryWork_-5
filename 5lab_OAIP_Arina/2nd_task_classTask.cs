using System;
class Time
{
    public int first;
    public int second;
    public void Read()
    {
        Console.Write("Введите часы: ");
        first = int.Parse(Console.ReadLine());

        Console.Write("Введите минуты: ");
        second = int.Parse(Console.ReadLine());
    }
    public void Display()
    {
        Console.WriteLine($"Время: {first}:{second}");
    }
    public int minutes()
    {
        return first * 60 + second;
    }
}