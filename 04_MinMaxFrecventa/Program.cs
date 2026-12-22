Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

Console.Write("Elementul 0 = ");
int first = int.Parse(Console.ReadLine()!);
int min = first;
int max = first;
int minCount = 1;
int maxCount = 1;

for (int i = 1; i < n; i++)
{
    Console.Write($"Elementul {i} = ");
    int value = int.Parse(Console.ReadLine()!);

    if (value < min)
    {
        min = value;
        minCount = 1;
    }
    else if (value == min)
    {
        minCount++;
    }

    if (value > max)
    {
        max = value;
        maxCount = 1;
    }
    else if (value == max)
    {
        maxCount++;
    }
}

Console.WriteLine($"Minim = {min}, apare de {minCount} ori");
Console.WriteLine($"Maxim = {max}, apare de {maxCount} ori");
