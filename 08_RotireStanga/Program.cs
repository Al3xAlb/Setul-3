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

int first = values[0];
for (int i = 0; i < n - 1; i++)
{
    values[i] = values[i + 1];
}
values[n - 1] = first;

Console.WriteLine("Vectorul rotit:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}
