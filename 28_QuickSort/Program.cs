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

QuickSort(values, 0, n - 1);

Console.WriteLine("Vector sortat:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}

static void QuickSort(int[] values, int left, int right)
{
    int i = left;
    int j = right;
    int pivot = values[left + (right - left) / 2];

    while (i <= j)
    {
        while (values[i] < pivot)
        {
            i++;
        }
        while (values[j] > pivot)
        {
            j--;
        }

        if (i <= j)
        {
            int temp = values[i];
            values[i] = values[j];
            values[j] = temp;
            i++;
            j--;
        }
    }

    if (left < j)
    {
        QuickSort(values, left, j);
    }
    if (i < right)
    {
        QuickSort(values, i, right);
    }
}
