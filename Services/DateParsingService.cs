using System;
using System.Globalization;

namespace EmployeeProjectAnalyzer.Services
{
    public class DateParsingService
    {
        private static readonly string[] DateFormats = {
            "yyyy-MM-dd",
            "dd/MM/yyyy",
            "MM/dd/yyyy",
            "dd.MM.yyyy",
            "yyyy/MM/dd",
            "dd-MM-yyyy",
            "MM-dd-yyyy",
            "yyyy.MM.dd",
            "dd MMM yyyy",
            "MMM dd, yyyy",
            "MMMM dd, yyyy",
            "dd MMMM yyyy"
        };

        public static DateTime? ParseDate(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString) ||
                dateString.Equals("NULL", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Try each format
            foreach (var format in DateFormats)
            {
                if (DateTime.TryParseExact(dateString.Trim(), format,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
            }

            // Try general parsing as fallback
            if (DateTime.TryParse(dateString.Trim(), out DateTime fallbackResult))
            {
                return fallbackResult;
            }

            return null;
        }
    }
}