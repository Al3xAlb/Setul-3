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

int candidate = 0;
int votes = 0;
for (int i = 0; i < n; i++)
{
    if (votes == 0)
    {
        candidate = values[i];
        votes = 1;
    }
    else if (values[i] == candidate)
    {
        votes++;
    }
    else
    {
        votes--;
    }
}

int count = 0;
for (int i = 0; i < n; i++)
{
    if (values[i] == candidate)
    {
        count++;
    }
}

if (count > n / 2)
{
    Console.WriteLine($"Elementul majoritate = {candidate}");
}
else
{
    Console.WriteLine("nu exista");
}
