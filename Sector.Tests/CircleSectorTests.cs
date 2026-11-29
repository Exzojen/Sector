using Sector.Lib;

namespace Sector.Tests;

public class CircleSectorTests
{
    [Test]
    public void QuarterOfCircle()
    {
        Assert.AreEqual(Math.PI, CircleSector.Area(2, 90), 1e-12);
    }

    [Test]
    public void FullCircle()
    {
        Assert.AreEqual(9 * Math.PI, CircleSector.Area(3, 360), 1e-12);
    }

    [Test]
    public void ZeroAngle()
    {
        Assert.AreEqual(0, CircleSector.Area(double.MaxValue, 0));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void InvalidRadius(double radius)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CircleSector.Area(radius, 90));
    }

    [TestCase(-1)]
    [TestCase(361)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void InvalidAngle(double angle)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CircleSector.Area(2, angle));
    }

    [Test]
    public void AreaExceedsDoubleRange()
    {
        Assert.Throws<OverflowException>(() => CircleSector.Area(double.MaxValue, 90));
    }
}
