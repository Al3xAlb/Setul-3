Console.Write("Lungimea vectorului strict crescator v1 = ");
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
    if (i > 0 && v1[i] <= v1[i - 1])
    {
        Console.WriteLine("Elementele lui v1 trebuie sa fie strict crescatoare.");
        return;
    }
}

Console.Write("Lungimea vectorului strict crescator v2 = ");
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
    if (i > 0 && v2[i] <= v2[i - 1])
    {
        Console.WriteLine("Elementele lui v2 trebuie sa fie strict crescatoare.");
        return;
    }
}

List<int> intersection = new();
List<int> union = new();
List<int> difference12 = new();
List<int> difference21 = new();
int a = 0;
int b = 0;
while (a < n && b < m)
{
    if (v1[a] == v2[b])
    {
        intersection.Add(v1[a]);
        union.Add(v1[a]);
        a++;
        b++;
    }
    else if (v1[a] < v2[b])
    {
        union.Add(v1[a]);
        difference12.Add(v1[a]);
        a++;
    }
    else
    {
        union.Add(v2[b]);
        difference21.Add(v2[b]);
        b++;
    }
}

while (a < n)
{
    union.Add(v1[a]);
    difference12.Add(v1[a]);
    a++;
}
while (b < m)
{
    union.Add(v2[b]);
    difference21.Add(v2[b]);
    b++;
}

Print("Intersectia", intersection);
Print("Reuniunea", union);
Print("v1 - v2", difference12);
Print("v2 - v1", difference21);

static void Print(string label, List<int> values)
{
    Console.Write($"{label}: ");
    foreach (int value in values)
    {
        Console.Write($"{value} ");
    }
    Console.WriteLine();
}
