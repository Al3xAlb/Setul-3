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

int length = n;
for (int i = 0; i < length; i++)
{
    int j = i + 1;
    while (j < length)
    {
        if (values[j] == values[i])
        {
            for (int k = j; k < length - 1; k++)
            {
                values[k] = values[k + 1];
            }
            length--;
        }
        else
        {
            j++;
        }
    }
}

Console.WriteLine("Vector fara duplicate:");
for (int i = 0; i < length; i++)
{
    Console.Write($"{values[i]} ");
}
