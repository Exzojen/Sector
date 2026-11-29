using System.Globalization;
using Sector.Lib;

Console.Write("Радиус: ");
if (!ReadNumber(out double radius))
{
    Console.Error.WriteLine("Введите радиус числом.");
    return 1;
}

Console.Write("Угол в градусах: ");
if (!ReadNumber(out double angle))
{
    Console.Error.WriteLine("Введите угол числом.");
    return 1;
}

try
{
    double area = CircleSector.Area(radius, angle);
    Console.WriteLine($"Площадь сектора: {area:G12}");
    return 0;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.Error.WriteLine(ex.ParamName == "radius"
        ? "Радиус должен быть конечным числом больше нуля."
        : "Угол должен быть от 0 до 360 градусов.");
    return 1;
}
catch (OverflowException)
{
    Console.Error.WriteLine("Площадь слишком велика для вычисления.");
    return 1;
}

static bool ReadNumber(out double value)
{
    string? input = Console.ReadLine()?.Replace(',', '.');
    return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}
