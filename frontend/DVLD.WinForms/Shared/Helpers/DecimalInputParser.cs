#nullable enable
using System.Globalization;

namespace DVLD.WinForms.Shared.Helpers
{
    public static class DecimalInputParser
    {
        private const NumberStyles StrictStyles =
            NumberStyles.AllowLeadingWhite |
            NumberStyles.AllowTrailingWhite |
            NumberStyles.AllowDecimalPoint;

        public static bool TryParseNonNegative(string? rawValue, out decimal parsedValue)
        {
            if (decimal.TryParse(rawValue, StrictStyles, CultureInfo.InvariantCulture, out parsedValue) && parsedValue >= 0m)
                return true;

            parsedValue = 0m;
            return false;
        }
    }
}
