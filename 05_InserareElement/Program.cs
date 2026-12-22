Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

int[] values = new int[n + 1];
for (int i = 0; i < n; i++)
{
    Console.Write($"Elementul {i} = ");
    values[i] = int.Parse(Console.ReadLine()!);
}

Console.Write("Valoarea e = ");
int e = int.Parse(Console.ReadLine()!);
Console.Write("Pozitia k = ");
int k = int.Parse(Console.ReadLine()!);
if (k < 0 || k > n)
{
    Console.WriteLine("Pozitia trebuie sa fie intre 0 si n.");
    return;
}

for (int i = n; i > k; i--)
{
    values[i] = values[i - 1];
}

values[k] = e;
Console.WriteLine("Vectorul dupa inserare:");
for (int i = 0; i <= n; i++)
{
    Console.Write($"{values[i]} ");
}
