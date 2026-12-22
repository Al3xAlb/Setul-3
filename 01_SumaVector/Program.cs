Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

long sum = 0;
for (int i = 0; i < n; i++)
{
    Console.Write($"Elementul {i} = ");
    sum += int.Parse(Console.ReadLine()!);
}

Console.WriteLine($"Suma = {sum}");
