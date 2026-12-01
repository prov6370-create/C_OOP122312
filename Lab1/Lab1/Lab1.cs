using System;

class Program
{
    static void Main()
    {
        double a = InputSide("a");
        double b = InputSide("b");
        double c = InputSide("c");

        if (!IsTriangle(a, b, c))
        {
            Console.WriteLine("Ці сторони не можуть утворити трикутник.");
            return;
        }

        double perimeter = a + b + c;

        Console.WriteLine($"Периметр: {perimeter}");
        Console.WriteLine($"Площа: {GetArea(a, b, c)}");
        Console.WriteLine($"За сторонами: {GetSideType(a, b, c)}");
        Console.WriteLine(IsRight(a, b, c)
            ? "Трикутник прямокутний."
            : "Трикутник не є прямокутним.");
    }

    static double InputSide(string name)
    {
        double side;

        while (true)
        {
            Console.Write($"Введіть сторону {name}: ");
            bool isNumber = double.TryParse(Console.ReadLine(), out side);

            if (isNumber && side > 0 && !double.IsInfinity(side))
                return side;

            Console.WriteLine("Введіть додатне число.");
        }
    }

    static bool IsTriangle(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    // Площа за формулою Герона
    static double GetArea(double a, double b, double c)
    {
        double half = (a + b + c) / 2;
        return Math.Sqrt(half * (half - a) * (half - b) * (half - c));
    }

    static string GetSideType(double a, double b, double c)
    {
        if (a == b && b == c)
            return "рівносторонній";

        if (a == b || b == c || a == c)
            return "рівнобедрений";

        return "довільний (різносторонній)";
    }

    static bool IsRight(double a, double b, double c)
    {
        double[] sides = { a, b, c };
        Array.Sort(sides);

        double legs = sides[0] * sides[0] + sides[1] * sides[1];
        double hypotenuse = sides[2] * sides[2];

        return Math.Abs(legs - hypotenuse) < 1e-10 * Math.Max(1, hypotenuse);
    }
}
