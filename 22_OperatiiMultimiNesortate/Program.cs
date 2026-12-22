Console.Write("Lungimea vectorului v1 = ");
int n = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("Lungimea trebuie sa fie nenegativa.");
    return;
}

int[] v1 = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"v1[{i}] = ");
    v1[i] = int.Parse(Console.ReadLine()!);
}

Console.Write("Lungimea vectorului v2 = ");
int m = int.Parse(Console.ReadLine()!);
if (m < 0)
{
    Console.WriteLine("Lungimea trebuie sa fie nenegativa.");
    return;
}

int[] v2 = new int[m];
for (int i = 0; i < m; i++)
{
    Console.Write($"v2[{i}] = ");
    v2[i] = int.Parse(Console.ReadLine()!);
}

List<int> intersection = new();
List<int> union = new();
List<int> difference12 = new();
List<int> difference21 = new();

foreach (int value in v1)
{
    if (Contains(v2, value) && !intersection.Contains(value))
    {
        intersection.Add(value);
    }
    if (!union.Contains(value))
    {
        union.Add(value);
    }
    if (!Contains(v2, value) && !difference12.Contains(value))
    {
        difference12.Add(value);
    }
}

foreach (int value in v2)
{
    if (!union.Contains(value))
    {
        union.Add(value);
    }
    if (!Contains(v1, value) && !difference21.Contains(value))
    {
        difference21.Add(value);
    }
}

Print("Intersectia", intersection);
Print("Reuniunea", union);
Print("v1 - v2", difference12);
Print("v2 - v1", difference21);

static bool Contains(int[] values, int searched)
{
    foreach (int value in values)
    {
        if (value == searched)
        {
            return true;
        }
    }
    return false;
}

static void Print(string label, List<int> values)
{
    Console.Write($"{label}: ");
    foreach (int value in values)
    {
        Console.Write($"{value} ");
    }
    Console.WriteLine();
}
