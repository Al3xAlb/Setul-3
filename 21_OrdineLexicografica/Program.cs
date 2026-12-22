Console.Write("Lungimea primului vector = ");
int n = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("Lungimea trebuie sa fie nenegativa.");
    return;
}

int[] first = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Primul vector, elementul {i} = ");
    first[i] = int.Parse(Console.ReadLine()!);
}

Console.Write("Lungimea celui de-al doilea vector = ");
int m = int.Parse(Console.ReadLine()!);
if (m < 0)
{
    Console.WriteLine("Lungimea trebuie sa fie nenegativa.");
    return;
}

int[] second = new int[m];
for (int i = 0; i < m; i++)
{
    Console.Write($"Al doilea vector, elementul {i} = ");
    second[i] = int.Parse(Console.ReadLine()!);
}

int commonLength = Math.Min(n, m);
int comparison = 0;
for (int i = 0; i < commonLength; i++)
{
    if (first[i] < second[i])
    {
        comparison = -1;
        break;
    }
    if (first[i] > second[i])
    {
        comparison = 1;
        break;
    }
}

if (comparison == 0)
{
    comparison = n.CompareTo(m);
}

if (comparison < 0)
{
    Console.WriteLine("Primul vector este primul in ordine lexicografica.");
}
else if (comparison > 0)
{
    Console.WriteLine("Al doilea vector este primul in ordine lexicografica.");
}
else
{
    Console.WriteLine("Vectorii sunt egali.");
}
