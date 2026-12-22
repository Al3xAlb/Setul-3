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

int[] temporary = new int[n];
MergeSort(values, temporary, 0, n - 1);

Console.WriteLine("Vector sortat:");
for (int i = 0; i < n; i++)
{
    Console.Write($"{values[i]} ");
}

static void MergeSort(int[] values, int[] temporary, int left, int right)
{
    if (left >= right)
    {
        return;
    }

    int middle = left + (right - left) / 2;
    MergeSort(values, temporary, left, middle);
    MergeSort(values, temporary, middle + 1, right);

    int first = left;
    int second = middle + 1;
    int position = left;
    while (first <= middle && second <= right)
    {
        if (values[first] <= values[second])
        {
            temporary[position] = values[first];
            first++;
        }
        else
        {
            temporary[position] = values[second];
            second++;
        }
        position++;
    }

    while (first <= middle)
    {
        temporary[position] = values[first];
        first++;
        position++;
    }
    while (second <= right)
    {
        temporary[position] = values[second];
        second++;
        position++;
    }

    for (int i = left; i <= right; i++)
    {
        values[i] = temporary[i];
    }
}
