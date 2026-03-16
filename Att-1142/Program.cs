using System;

class Program
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());
        int x = 1;

        for (int i = 0; i < N; i++)
        {
            Console.WriteLine($"{x} {x + 1} {x + 2} PUM");
            x += 4;
        }
    }
}