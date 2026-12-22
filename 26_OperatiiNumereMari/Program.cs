Console.Write("Primul numar natural foarte mare = ");
string firstText = Console.ReadLine()!;
Console.Write("Al doilea numar natural foarte mare = ");
string secondText = Console.ReadLine()!;

if (!IsNaturalNumber(firstText) || !IsNaturalNumber(secondText))
{
    Console.WriteLine("Introduceti doar cifre zecimale.");
    return;
}

int[] first = ToDigits(firstText);
int[] second = ToDigits(secondText);
int[] sum = Add(first, second);

int comparison = Compare(first, second);
string difference;
if (comparison == 0)
{
    difference = "0";
}
else if (comparison > 0)
{
    difference = Format(Subtract(first, second));
}
else
{
    difference = "-" + Format(Subtract(second, first));
}

int[] product = Multiply(first, second);

Console.WriteLine($"Suma = {Format(sum)}");
Console.WriteLine($"Diferenta (primul - al doilea) = {difference}");
Console.WriteLine($"Produsul = {Format(product)}");

static bool IsNaturalNumber(string value)
{
    if (value.Length == 0)
    {
        return false;
    }

    foreach (char digit in value)
    {
        if (digit < '0' || digit > '9')
        {
            return false;
        }
    }
    return true;
}

static int[] ToDigits(string value)
{
    value = value.TrimStart('0');
    if (value.Length == 0)
    {
        value = "0";
    }

    int[] digits = new int[value.Length];
    for (int i = 0; i < value.Length; i++)
    {
        digits[i] = value[value.Length - 1 - i] - '0';
    }
    return digits;
}

static int[] Add(int[] first, int[] second)
{
    int[] result = new int[Math.Max(first.Length, second.Length) + 1];
    int carry = 0;
    for (int i = 0; i < result.Length - 1; i++)
    {
        int value = carry;
        if (i < first.Length)
        {
            value += first[i];
        }
        if (i < second.Length)
        {
            value += second[i];
        }

        result[i] = value % 10;
        carry = value / 10;
    }
    result[result.Length - 1] = carry;
    return result;
}

static int Compare(int[] first, int[] second)
{
    if (first.Length != second.Length)
    {
        return first.Length.CompareTo(second.Length);
    }

    for (int i = first.Length - 1; i >= 0; i--)
    {
        if (first[i] != second[i])
        {
            return first[i].CompareTo(second[i]);
        }
    }
    return 0;
}

static int[] Subtract(int[] larger, int[] smaller)
{
    int[] result = new int[larger.Length];
    int borrow = 0;
    for (int i = 0; i < larger.Length; i++)
    {
        int value = larger[i] - borrow;
        if (i < smaller.Length)
        {
            value -= smaller[i];
        }

        if (value < 0)
        {
            value += 10;
            borrow = 1;
        }
        else
        {
            borrow = 0;
        }
        result[i] = value;
    }
    return result;
}

static int[] Multiply(int[] first, int[] second)
{
    int[] result = new int[first.Length + second.Length];
    for (int i = 0; i < first.Length; i++)
    {
        int carry = 0;
        for (int j = 0; j < second.Length; j++)
        {
            int value = result[i + j] + first[i] * second[j] + carry;
            result[i + j] = value % 10;
            carry = value / 10;
        }

        int position = i + second.Length;
        while (carry > 0)
        {
            int value = result[position] + carry;
            result[position] = value % 10;
            carry = value / 10;
            position++;
        }
    }
    return result;
}

static string Format(int[] digits)
{
    int last = digits.Length - 1;
    while (last > 0 && digits[last] == 0)
    {
        last--;
    }

    System.Text.StringBuilder result = new();
    for (int i = last; i >= 0; i--)
    {
        result.Append(digits[i]);
    }
    return result.ToString();
}
