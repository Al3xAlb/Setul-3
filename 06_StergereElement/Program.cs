Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

int[] values = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Elementul {i} = ");
    values[i] = int.Parse(Console.ReadLine()!);
}

Console.Write("Pozitia k = ");
int k = int.Parse(Console.ReadLine()!);
if (k < 0 || k >= n)
{
    Console.WriteLine("Pozitia nu exista in vector.");
    return;
}

for (int i = k; i < n - 1; i++)
{
    values[i] = values[i + 1];
}

Console.WriteLine("Vectorul dupa stergere:");
for (int i = 0; i < n - 1; i++)
{
    Console.Write($"{values[i]} ");
}
