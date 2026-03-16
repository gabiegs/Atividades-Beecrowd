using System;

class Program
{
    static void Main(string[] args)
    {
        double S = 0;
        double numerador = 1;

        for (double i = 1; i <= 39; i += 2)
        {
            S += i / numerador;
            numerador *= 2;
        }

        Console.WriteLine(S.ToString("F2"));
    }
}