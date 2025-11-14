// See Lab 1
try
{
    double sum = 0;
    Console.Write("Введите цифру: ");
    double cif = double.Parse(Console.ReadLine());
    if (cif < 0)
    {
        sum += cif;
    }
    while (cif != 0)
    {
        Console.Write("Введите цифру: ");
        cif = double.Parse(Console.ReadLine());
        if (cif < 0)
        {
            sum += cif;
        }
    }
    Console.WriteLine(sum);
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

// Lab 2
try
{
    Console.Write("Введите N: ");
    double N = double.Parse(Console.ReadLine());
    double k3 = 0;
    double max = 0;
    for (int k = 1; k < N; k++)
    {
        k3 = k * 3;
        if (k3 < N && k > max)
        {
            max = k; break;
        }

    }
    Console.WriteLine($"Наибольшее число: {max}");
    Console.WriteLine($"3k равен: {k3}");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

//Lab 3
try
{
    Console.Write("Введите n:");
    int n = int.Parse(Console.ReadLine());
    Console.Write("Введите x:");
    double x = double.Parse(Console.ReadLine());
    double fac = 1;
    double s = 0;
    s += x;
    for (int i = 2; i <= n; i *= 2)
    {
        s -= (Math.Pow(x, i) / fac);
        for (int k = 1; k <= i; k++)
        {
            fac *= k;
        }
        i *= 2;
        for (int k = 1; k <= i; k++)
        {
            fac *= k;
        }
        s += (Math.Pow(x, i) / fac);
    }
    Console.WriteLine($"S={s:F2}");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

//Lab 4
try
{
    Console.WriteLine("---------------------------------");
    Console.WriteLine("|       x       |       y       |");
    Console.WriteLine("---------------------------------");
    for (double x = Math.PI; x <= Math.PI * 2; x += 0.2)
    {
        if (x > 3.61)
        {
            Console.WriteLine($"|{x,9:F2}{"",6}|{Math.Pow(Math.E, -(x + 0.8)),9:F2}{"",6}|");
        }
        if (0 <= x && x <= 3.61)
        {
            Console.WriteLine($"|{x,9:F2}{"",6}|{1,9:F2}{"",6}|");
        }
        if (x < 0)
        {
            Console.WriteLine($"|{x,9:F2}{"",6}|{0.5 * x,9:F2}{"",6}|");
        }
    }
    Console.WriteLine("------------------------------");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}