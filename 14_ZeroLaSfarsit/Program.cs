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

int nextNonZero = 0;
for (int i = 0; i < n; i++)
{
    if (values[i] != 0)
    {
        int temp = values[nextNonZero];
        values[nextNonZero] = values[i];
        values[i] = temp;
        nextNonZero++;
    }
}

Console.WriteLine("Vectorul cu zerourile la sfarsit:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}
