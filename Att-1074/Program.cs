Console.Write("Digite a quantidade de números que serão testados:");
int N = int.Parse(Console.ReadLine());

for (int i = 0; i < N; i++)
{
    int X = int.Parse(Console.ReadLine());

    if (X == 0)
    {
        Console.WriteLine("NULO");
    }
    else
    {
        string paridade;
        string sinal;

        if (X % 2 == 0)
            paridade = "PAR";
        else
            paridade = "IMPAR";

        if (X > 0)
            sinal = "POSITIVO";
        else
            sinal = "NEGATIVO";
        Console.WriteLine( paridade + " " + sinal);
    }
}