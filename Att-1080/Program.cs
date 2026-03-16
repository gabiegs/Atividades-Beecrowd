int maior = 0;
int posicao = 0;

for (int i = 1; i <= 100; i++)
{
    Console.Write("Digite um número inteiro: ");
    int num = int.Parse(Console.ReadLine());

    if (num > maior)
    {
        maior = num;
        posicao = i;
    }
}

Console.WriteLine(maior);
Console.WriteLine(posicao);