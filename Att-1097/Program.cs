using System;

class Program
{
    static void Main(string[] args)
    {
        int I = 1;
        int J = 7;

        while (I <= 9)
        {
            for (int k = 0; k < 3; k++)
            {
                Console.WriteLine($"I={I} J={J - k}");
            }

            I += 2;
            J += 2;
        }
    }
}
