using System.Globalization;
using System.Collections.Generic;

namespace CalculatorWPF.Helpers
{
    public static class NumberFormatter
    {
        public static string FormatNumber(string number, bool isDigitGroupingEnabled)
        {
            var numberFormat = CultureInfo.CurrentCulture.NumberFormat;
            string groupSeparator = numberFormat.NumberGroupSeparator;
            string decimalSeparator = numberFormat.NumberDecimalSeparator;

            number = RemoveSeparators(number); 

            string[] parts = number.Split(decimalSeparator);

            if (isDigitGroupingEnabled)
            {
                parts[0] = FormatIntegerPart(parts[0], groupSeparator);
            }

            return parts.Length > 1 ? parts[0] + decimalSeparator + parts[1] : parts[0];
        }

        private static string FormatIntegerPart(string number, string groupSeparator)
        {
            if (number.Length <= 3)
                return number;

            List<string> groups = new List<string>();
            int firstGroupSize = number.Length % 3;

            if (firstGroupSize > 0)
            {
                groups.Add(number.Substring(0, firstGroupSize));
            }

            for (int i = firstGroupSize; i < number.Length; i += 3)
            {
                groups.Add(number.Substring(i, 3));
            }

            return string.Join(groupSeparator, groups);
        }

        /// <summary>
        /// Formateaza un numar in mod special pentru modul Programmer.
        /// </summary>
        public static string FormatProgrammerNumber(string number, string numberBase, bool isDigitGroupingEnabled)
        {
            if (!isDigitGroupingEnabled)
                return number;

            var numberFormat = CultureInfo.CurrentCulture.NumberFormat;
            string groupSeparator = numberFormat.NumberGroupSeparator;

            return numberBase switch
            {
                "HEX" => FormatWithSpaces(number, 4),
                "DEC" => FormatDec(number, groupSeparator),
                "OCT" => FormatWithSpaces(number, 3),
                "BIN" => FormatWithSpaces(number, 4),
                _ => number
            };
        }

        private static string FormatDec(string number, string groupSeparator)
        {
            number = RemoveSeparators(number);

            if (number.Length <= 3)
                return number;

            List<string> groups = new List<string>();
            int firstGroupSize = number.Length % 3;

            if (firstGroupSize > 0)
            {
                groups.Add(number.Substring(0, firstGroupSize));
            }

            for (int i = firstGroupSize; i < number.Length; i += 3)
            {
                groups.Add(number.Substring(i, 3));
            }

            return string.Join(groupSeparator, groups);
        }

        private static string FormatWithSpaces(string number, int groupSize)
        {
            number = RemoveSeparators(number);

            if (number.Length <= groupSize)
                return number;

            List<string> groups = new List<string>();
            int firstGroupSize = number.Length % groupSize;

            if (firstGroupSize > 0)
            {
                groups.Add(number.Substring(0, firstGroupSize));
            }

            for (int i = firstGroupSize; i < number.Length; i += groupSize)
            {
                groups.Add(number.Substring(i, groupSize));
            }

            return string.Join(" ", groups);
        }

        public static string RemoveSeparators(string value)
        {
            var numberFormat = CultureInfo.CurrentCulture.NumberFormat;
            return value.Replace(numberFormat.NumberGroupSeparator, "").Replace(" ", "");
        }
    }
}

