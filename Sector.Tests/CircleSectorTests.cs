using Sector.Lib;

namespace Sector.Tests;

public class CircleSectorTests
{
    [Test]
    public void QuarterOfCircle()
    {
        Assert.AreEqual(Math.PI, CircleSector.Area(2, 90), 1e-12);
    }
}
