Console.Write("Gradul polinomului n = ");
int n = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("Gradul trebuie sa fie nenegativ.");
    return;
}

double[] coefficients = new double[n + 1];
for (int i = 0; i <= n; i++)
{
    Console.Write($"Coeficientul a{i} = ");
    coefficients[i] = double.Parse(Console.ReadLine()!);
}

Console.Write("x = ");
double x = double.Parse(Console.ReadLine()!);

double value = coefficients[n];
for (int i = n - 1; i >= 0; i--)
{
    value = value * x + coefficients[i];
}

Console.WriteLine($"Valoarea polinomului = {value}");
