using System;
using System.Linq;

namespace StandingOut.Shared.Helpers.Extensions
{
    public static class PrimitiveDataTypeExtension
    {
        private static readonly string[] TruthValues = { "ON", "YES", "TRUE", "1" };
        private static readonly string[] FalseValues = { "OFF", "NO", "FALSE", "0" };

        public static bool TryParseBool(this string value, out bool? boolValue)
        {
            if (TruthValues.All(x => x.ToUpperInvariant() != value.ToUpperInvariant().Trim()) &&
                FalseValues.All(x => x.ToUpperInvariant() != value.ToUpperInvariant().Trim()))
            {
                boolValue = null;
                return false;
            }

            boolValue = TruthValues.Any(x => x.ToUpperInvariant() == value.ToUpperInvariant().Trim());
                     
            return true;
        }
        public static string ToTitleCase(this string value) => string.IsNullOrEmpty(value)? value: char.ToUpper(value[0]) + value[1..];
    }

    public static class DateTimeOffsetExtensions
    {
        public static string ToTimeZoneDisplay(this DateTimeOffset dateTime)
        {
            try
            {
                var offset = dateTime.Offset;

                var timeZone = TimeZoneInfo.GetSystemTimeZones()
                    .FirstOrDefault(x => x.BaseUtcOffset == offset);

                if (timeZone == null)
                    return $"(UTC {(offset >= TimeSpan.Zero ? "+" : "")}{offset:hh\\:mm} Hrs)";

                string sign = offset >= TimeSpan.Zero ? "+" : "";

                return $"({timeZone.StandardName} {sign}{offset:hh\\:mm} Hrs)";
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
