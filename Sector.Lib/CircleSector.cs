namespace Sector.Lib;

public static class CircleSector
{
    public static double Area(double radius, double angleDegrees)
    {
        if (!double.IsFinite(radius) || radius <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius));
        if (!double.IsFinite(angleDegrees) || angleDegrees < 0 || angleDegrees > 360)
            throw new ArgumentOutOfRangeException(nameof(angleDegrees));

        double area = radius * (radius * (Math.PI / 360) * angleDegrees);
        if (!double.IsFinite(area))
            throw new OverflowException();

        return area;
    }
}
