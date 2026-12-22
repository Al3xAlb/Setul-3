Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

int[] e = new int[n];
int[] w = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"E[{i}] = ");
    e[i] = int.Parse(Console.ReadLine()!);
    Console.Write($"W[{i}] = ");
    w[i] = int.Parse(Console.ReadLine()!);
}

for (int i = 1; i < n; i++)
{
    int currentE = e[i];
    int currentW = w[i];
    int j = i - 1;
    while (j >= 0 && (e[j] > currentE || (e[j] == currentE && w[j] < currentW)))
    {
        e[j + 1] = e[j];
        w[j + 1] = w[j];
        j--;
    }
    e[j + 1] = currentE;
    w[j + 1] = currentW;
}

Console.WriteLine("Vectorii sortati:");
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"E[{i}] = {e[i]}, W[{i}] = {w[i]}");
}
