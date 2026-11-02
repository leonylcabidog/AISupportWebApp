using System;

namespace AISupportWebApp.Services
{
    public static class StringExtensions
    {
        public static string Truncate(this string? value, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (maxLength <= 0) return string.Empty;
            if (value.Length <= maxLength) return value;
            return value.Substring(0, maxLength) + suffix;
        }
    }
}
