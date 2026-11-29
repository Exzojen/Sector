using System.ComponentModel;
using System.Globalization;
using Sector.Lib;

namespace Sector.Desktop;

public sealed class SectorViewModel : INotifyPropertyChanged
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private string radius = "6";
    private string angle = "60";

    public SectorViewModel() => Recalculate();

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Radius
    {
        get => radius;
        set
        {
            if (radius == value) return;
            radius = value;
            Notify(nameof(Radius));
            Recalculate();
        }
    }

    public string Angle
    {
        get => angle;
        set
        {
            if (angle == value) return;
            angle = value;
            Notify(nameof(Angle));
            Recalculate();
        }
    }

    public string Result { get; private set; } = "";
    public string Error { get; private set; } = "";
    public double? DiagramAngle { get; private set; }

    private void Recalculate()
    {
        DiagramAngle = null;
        Result = "—";
        if (!TryRead(radius, out double r) || r <= 0)
        {
            Error = "Введите радиус больше нуля.";
        }
        else if (!TryRead(angle, out double degrees) || degrees < 0 || degrees > 360)
        {
            Error = "Введите угол от 0 до 360°.";
        }
        else
        {
            try
            {
                double area = CircleSector.Area(r, degrees);
                Result = area.ToString("G10", Russian);
                DiagramAngle = degrees;
                Error = "";
            }
            catch (OverflowException)
            {
                Error = "Площадь слишком велика для расчёта.";
            }
        }

        Notify(nameof(Result));
        Notify(nameof(Error));
        Notify(nameof(DiagramAngle));
    }

    private static bool TryRead(string text, out double value) =>
        double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value);

    private void Notify(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
