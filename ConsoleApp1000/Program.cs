double a = Convert.ToDouble(Console.ReadLine());
double b = Convert.ToDouble(Console.ReadLine());
double c = Convert.ToDouble(Console.ReadLine());
double D;
double y;

if (a != 0 && b != 0 && c != 0)
{
    D = 1 / a + 1 / b + 1 / c;
    if (D > 0 && a > 0)
    {
        y = Math.Sqrt(D);
        Console.WriteLine("Ответ:" + y);
    }
    else
    {
        y = 2;
        Console.WriteLine("Ответ:" + y);
    }
}

else
{
    Console.WriteLine("Нет решения");
}

Console.ReadKey();