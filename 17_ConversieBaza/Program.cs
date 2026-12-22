Console.Write("Numarul zecimal n = ");
long n = long.Parse(Console.ReadLine()!);
Console.Write("Baza b (2-16) = ");
int b = int.Parse(Console.ReadLine()!);
if (n < 0)
{
    Console.WriteLine("n trebuie sa fie nenegativ.");
    return;
}
if (b < 2 || b > 16)
{
    Console.WriteLine("Baza trebuie sa fie intre 2 si 16.");
    return;
}

const string digits = "0123456789ABCDEF";
string result = "";
if (n == 0)
{
    result = "0";
}
else
{
    while (n > 0)
    {
        int remainder = (int)(n % b);
        result = digits[remainder] + result;
        n /= b;
    }
}

Console.WriteLine($"Numarul in baza {b} = {result}");
