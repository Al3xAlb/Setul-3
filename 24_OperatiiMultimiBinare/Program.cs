Console.Write("Lungimea vectorilor binari = ");
int n = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("Lungimea trebuie sa fie nenegativa.");
    return;
}

int[] v1 = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"v1[{i}] (0 sau 1) = ");
    v1[i] = int.Parse(Console.ReadLine()!);
    if (v1[i] != 0 && v1[i] != 1)
    {
        Console.WriteLine("Valorile vectorului trebuie sa fie 0 sau 1.");
        return;
    }
}

int[] v2 = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"v2[{i}] (0 sau 1) = ");
    v2[i] = int.Parse(Console.ReadLine()!);
    if (v2[i] != 0 && v2[i] != 1)
    {
        Console.WriteLine("Valorile vectorului trebuie sa fie 0 sau 1.");
        return;
    }
}

Console.Write("Intersectia: ");
for (int i = 0; i < n; i++)
{
    if (v1[i] == 1 && v2[i] == 1)
    {
        Console.Write($"{i} ");
    }
}

Console.Write("\nReuniunea: ");
for (int i = 0; i < n; i++)
{
    if (v1[i] == 1 || v2[i] == 1)
    {
        Console.Write($"{i} ");
    }
}

Console.Write("\nv1 - v2: ");
for (int i = 0; i < n; i++)
{
    if (v1[i] == 1 && v2[i] == 0)
    {
        Console.Write($"{i} ");
    }
}

Console.Write("\nv2 - v1: ");
for (int i = 0; i < n; i++)
{
    if (v2[i] == 1 && v1[i] == 0)
    {
        Console.Write($"{i} ");
    }
}
