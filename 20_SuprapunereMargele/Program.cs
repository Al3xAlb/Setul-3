Console.Write("Numarul de margele din primul sirag = ");
int n = int.Parse(Console.ReadLine()!);
if (n <= 0)
{
    Console.WriteLine("Numarul de margele trebuie sa fie pozitiv.");
    return;
}

int[] first = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Culoarea primului sirag la pozitia {i} (0=alb, 1=negru) = ");
    first[i] = int.Parse(Console.ReadLine()!);
    if (first[i] != 0 && first[i] != 1)
    {
        Console.WriteLine("Culoarea trebuie sa fie 0 sau 1.");
        return;
    }
}

Console.Write("Numarul de margele din al doilea sirag = ");
int m = int.Parse(Console.ReadLine()!);
if (m != n)
{
    Console.WriteLine("Pentru suprapunere circulara, siragurile trebuie sa aiba aceeasi lungime.");
    return;
}

int[] second = new int[m];
for (int i = 0; i < m; i++)
{
    Console.Write($"Culoarea celui de-al doilea sirag la pozitia {i} (0=alb, 1=negru) = ");
    second[i] = int.Parse(Console.ReadLine()!);
    if (second[i] != 0 && second[i] != 1)
    {
        Console.WriteLine("Culoarea trebuie sa fie 0 sau 1.");
        return;
    }
}

int rotations = 0;
for (int shift = 0; shift < n; shift++)
{
    bool sameColors = true;
    for (int i = 0; i < n; i++)
    {
        if (first[i] != second[(i + shift) % n])
        {
            sameColors = false;
            break;
        }
    }

    if (sameColors)
    {
        rotations++;
    }
}

Console.WriteLine($"Numarul de suprapuneri corecte = {rotations}");
