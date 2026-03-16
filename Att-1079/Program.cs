Console.Write("Digite as três notas: ");
string[] valores = Console.ReadLine().Split(' ');

double a = double.Parse(valores[0]);
double b = double.Parse(valores[1]);
double c = double.Parse(valores[2]);

double media = (a * 2 + b * 3 + c * 5) / 10;

Console.WriteLine("Média ponderada: " + media.ToString("F1"));