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

for (int left = 0, right = n - 1; left < right; left++, right--)
{
    int temp = values[left];
    values[left] = values[right];
    values[right] = temp;
}

Console.WriteLine("Vectorul inversat:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}
