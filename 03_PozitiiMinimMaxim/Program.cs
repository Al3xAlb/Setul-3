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

int minPosition = 0;
int maxPosition = 0;
for (int i = 1; i < n; i++)
{
    if (values[i] < values[minPosition])
    {
        minPosition = i;
    }

    if (values[i] > values[maxPosition])
    {
        maxPosition = i;
    }
}

Console.WriteLine($"Pozitia minimului = {minPosition}");
Console.WriteLine($"Pozitia maximului = {maxPosition}");
