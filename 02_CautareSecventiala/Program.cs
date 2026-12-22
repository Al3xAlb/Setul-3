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

Console.Write("k = ");
int k = int.Parse(Console.ReadLine()!);

int position = -1;
for (int i = 0; i < n; i++)
{
    if (values[i] == k)
    {
        position = i;
        break;
    }
}

Console.WriteLine($"Pozitia = {position}");
