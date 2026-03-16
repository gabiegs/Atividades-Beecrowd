Console.Write("Digite um número inteiro: ");
int x = int.Parse(Console.ReadLine());
Console.Write("Digite outro número inteiro: ");
int y = int.Parse(Console.ReadLine());


int somattl = 0;

int inicio = Math.Min(x, y);
int fim = Math.Max(x, y);

for (int i = inicio + 1; i < fim; i++)
{
    if (i % 2 != 0)
    {
        somattl = somattl + i;
    }
}

Console.Write("A soma dos números ímpares entre eles é :" + somattl);
