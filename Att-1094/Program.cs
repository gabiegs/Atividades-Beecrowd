int N = int.Parse(Console.ReadLine());

int total = 0;
int coelhos = 0;
int ratos = 0;
int sapos = 0;

for (int i = 0; i < N; i++)
{
    string[] entrada = Console.ReadLine().Split(' ');

    int quantidade = int.Parse(entrada[0]);
    char tipo = char.Parse(entrada[1]);

    total += quantidade;

    if (tipo == 'C')
    {
        coelhos += quantidade;
    }
    else if (tipo == 'R')
    {
        ratos += quantidade;
    }
    else if (tipo == 'S')
    {
        sapos += quantidade;
    }
}

double pCoelhos = (double)coelhos / total * 100;
double pRatos = (double)ratos / total * 100;
double pSapos = (double)sapos / total * 100;

Console.WriteLine("Total: " + total + " cobaias");
Console.WriteLine("Total de coelhos: " + coelhos);
Console.WriteLine("Total de ratos: " + ratos);
Console.WriteLine("Total de sapos: " + sapos);

Console.WriteLine("Percentual de coelhos: " + pCoelhos.ToString("F2") + " %");
Console.WriteLine("Percentual de ratos: " + pRatos.ToString("F2") + " %");
Console.WriteLine("Percentual de sapos: " + pSapos.ToString("F2") + " %");