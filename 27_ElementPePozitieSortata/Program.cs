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

Console.Write("Indexul (de la 0) = ");
int index = int.Parse(Console.ReadLine()!);
if (index < 0 || index >= n)
{
    Console.WriteLine("Indexul nu exista in vector.");
    return;
}

for (int i = 0; i < n - 1; i++)
{
    int minPosition = i;
    for (int j = i + 1; j < n; j++)
    {
        if (values[j] < values[minPosition])
        {
            minPosition = j;
        }
    }

    int temp = values[i];
    values[i] = values[minPosition];
    values[minPosition] = temp;
}

Console.WriteLine($"Valoarea de pe pozitia {index} dupa sortare = {values[index]}");
