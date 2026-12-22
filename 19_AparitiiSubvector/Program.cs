Console.Write("Lungimea vectorului s = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("Lungimea trebuie sa fie pozitiva.");
    return;
}

int[] s = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"s[{i}] = ");
    s[i] = int.Parse(Console.ReadLine()!);
}

Console.Write("Lungimea vectorului p = ");
int m = int.Parse(Console.ReadLine()!);
if (m <= 0)
{
    Console.WriteLine("Lungimea trebuie sa fie pozitiva.");
    return;
}

int[] p = new int[m];
for (int i = 0; i < m; i++)
{
    Console.Write($"p[{i}] = ");
    p[i] = int.Parse(Console.ReadLine()!);
}

int occurrences = 0;
for (int start = 0; start <= n - m; start++)
{
    int i = 0;
    while (i < m && s[start + i] == p[i])
    {
        i++;
    }

    if (i == m)
    {
        occurrences++;
    }
}

Console.WriteLine($"Numarul de aparitii = {occurrences}");
