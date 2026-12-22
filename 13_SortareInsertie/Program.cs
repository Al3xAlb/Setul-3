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

for (int i = 1; i < n; i++)
{
    int current = values[i];
    int j = i - 1;
    while (j >= 0 && values[j] > current)
    {
        values[j + 1] = values[j];
        j--;
    }
    values[j + 1] = current;
}

Console.WriteLine("Vector sortat:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}
