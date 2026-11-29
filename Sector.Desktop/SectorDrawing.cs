using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Sector.Desktop;

public sealed class SectorDrawing : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        const double radius = 76;
        var center = new Point(100, 94);
        if (value is not double degrees || degrees <= 0)
            return Geometry.Empty;
        if (degrees == 360)
            return new EllipseGeometry(center, radius, radius);

        double radians = degrees * Math.PI / 180;
        var end = new Point(center.X + radius * Math.Cos(radians),
                            center.Y - radius * Math.Sin(radians));
        var sector = new StreamGeometry();
        using (var drawing = sector.Open())
        {
            drawing.BeginFigure(center, isFilled: true, isClosed: true);
            drawing.LineTo(new Point(center.X + radius, center.Y), true, false);
            drawing.ArcTo(end, new Size(radius, radius), 0, degrees > 180,
                          SweepDirection.Counterclockwise, true, false);
        }
        sector.Freeze();
        return sector;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
