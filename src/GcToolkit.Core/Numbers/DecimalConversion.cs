using System.Globalization;

namespace GcToolkit.Core.Numbers;

public static class DecimalConversion
{
    /// <summary>
    /// Converts to 15 significant digits. Since .NET 11 a plain cast keeps the double's binary error,
    /// so 0.1 would become 0.1000000000000000055511151231.
    /// </summary>
    public static decimal FromDouble(double value)
        => decimal.Parse(value.ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
}
