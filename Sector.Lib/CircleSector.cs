namespace Sector.Lib;

public static class CircleSector
{
    public static double Area(double radius, double angleDegrees)
    {
        return radius * (radius * (Math.PI / 360) * angleDegrees);
    }
}
