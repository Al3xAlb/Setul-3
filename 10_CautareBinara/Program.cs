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

int left = 0;
int right = n - 1;
int position = -1;
while (left <= right)
{
    int middle = left + (right - left) / 2;
    if (values[middle] == k)
    {
        position = middle;
        break;
    }

    if (values[middle] < k)
    {
        left = middle + 1;
    }
    else
    {
        right = middle - 1;
    }
}

Console.WriteLine($"Pozitia = {position}");
