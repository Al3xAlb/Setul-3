Console.Write("Lungimea vectorului sortat v1 = ");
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
    if (i > 0 && v1[i] < v1[i - 1])
    {
        Console.WriteLine("v1 trebuie sa fie sortat crescator.");
        return;
    }
}

Console.Write("Lungimea vectorului sortat v2 = ");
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
    if (i > 0 && v2[i] < v2[i - 1])
    {
        Console.WriteLine("v2 trebuie sa fie sortat crescator.");
        return;
    }
}

int[] merged = new int[n + m];
int a = 0;
int b = 0;
int position = 0;
while (a < n && b < m)
{
    if (v1[a] <= v2[b])
    {
        merged[position] = v1[a];
        a++;
    }
    else
    {
        merged[position] = v2[b];
        b++;
    }
    position++;
}

while (a < n)
{
    merged[position] = v1[a];
    a++;
    position++;
}
while (b < m)
{
    merged[position] = v2[b];
    b++;
    position++;
}

Console.WriteLine("Vectorul interclasat:");
for (int i = 0; i < merged.Length; i++)
{
    Console.Write($"{merged[i]} ");
}
