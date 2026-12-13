namespace Sector.Web.Models;

public sealed class SectorForm
{
    public required string Radius { get; init; }
    public required string Angle { get; init; }
    public double? Area { get; set; }
    public double DiagramAngle { get; set; } = 60;
}
