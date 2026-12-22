Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("n trebuie sa fie nenegativ.");
    return;
}

bool[] isPrime = new bool[n + 1];
for (int i = 2; i <= n; i++)
{
    isPrime[i] = true;
}

for (int i = 2; i <= n / i; i++)
{
    if (isPrime[i])
    {
        for (int multiple = i * i; multiple <= n; multiple += i)
        {
            isPrime[multiple] = false;
        }
    }
}

Console.WriteLine($"Numere prime <= {n}:");
for (int i = 2; i <= n; i++)
{
    if (isPrime[i])
    {
        Console.Write($"{i} ");
    }
}
