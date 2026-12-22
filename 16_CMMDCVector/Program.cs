Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

long[] values = new long[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Elementul {i} = ");
    values[i] = long.Parse(Console.ReadLine()!);
    if (values[i] < 0)
    {
        Console.WriteLine("Elementele trebuie sa fie numere naturale.");
        return;
    }
}

long gcd = values[0];
for (int i = 1; i < n; i++)
{
    long a = gcd;
    long b = values[i];
    while (b != 0)
    {
        long remainder = a % b;
        a = b;
        b = remainder;
    }
    gcd = a;
}

Console.WriteLine($"CMMDC = {gcd}");
