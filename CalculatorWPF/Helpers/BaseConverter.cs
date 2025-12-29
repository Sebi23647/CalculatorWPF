using System;

namespace CalculatorWPF.Helpers
{
    public static class BaseConverter
    {
        /// <summary>
        /// Converts a number from one base to another.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="fromBase">The base of the input number.</param>
        /// <param name="toBase">The base to convert the number to.</param>
        /// <returns>The converted number as a string.</returns>
        /// <exception cref="ArgumentException">Thrown when the number is null or empty.</exception>
        public static string ConvertToBase(string number, int fromBase, int toBase)
        {
            if (string.IsNullOrEmpty(number))
            {
                throw new ArgumentException("Number cannot be null or empty", nameof(number));
            }

            int decimalValue = Convert.ToInt32(number, fromBase);

            return Convert.ToString(decimalValue, toBase).ToUpper();
        }

        /// <summary>
        /// Converts a number to binary (base 2).
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="fromBase">The base of the input number.</param>
        /// <returns>The converted number as a binary string.</returns>
        public static string ConvertToBinary(string number, int fromBase)
        {
            return ConvertToBase(number, fromBase, 2);
        }

        /// <summary>
        /// Converts a number to octal (base 8).
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="fromBase">The base of the input number.</param>
        /// <returns>The converted number as an octal string.</returns>
        public static string ConvertToOctal(string number, int fromBase)
        {
            return ConvertToBase(number, fromBase, 8);
        }

        /// <summary>
        /// Converts a number to decimal (base 10).
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="fromBase">The base of the input number.</param>
        /// <returns>The converted number as a decimal string.</returns>
        public static string ConvertToDecimal(string number, int fromBase)
        {
            return ConvertToBase(number, fromBase, 10);
        }

        /// <summary>
        /// Converts a number to hexadecimal (base 16).
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="fromBase">The base of the input number.</param>
        /// <returns>The converted number as a hexadecimal string.</returns>
        public static string ConvertToHexadecimal(string number, int fromBase)
        {
            return ConvertToBase(number, fromBase, 16);
        }

        /// <summary>
        /// Validates if the given number is valid for the specified base.
        /// </summary>
        /// <param name="number">The number to validate.</param>
        /// <param name="numberBase">The base to validate against.</param>
        /// <returns>True if the number is valid for the specified base, otherwise false.</returns>
        public static bool IsValidNumberForBase(string number, int numberBase)
        {
            try
            {
                Convert.ToInt32(number, numberBase);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
