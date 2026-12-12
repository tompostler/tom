using System.Globalization;
using System.Numerics;
using System.Text;

namespace Unlimitedinf.Utilities.Extensions
{
    /// <summary>
    /// Extensions for primitive numeric types.
    /// </summary>
    public static class NumericExtensions
    {
        private const string BaseXChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_";

        /// <summary>
        /// Convert a number of bytes to a base2 representation
        /// </summary>
        public static string AsBytesToFriendlyString(this long bytes)
        {
            if (bytes < 1_048_576)
            {
                return $"{bytes / 1_024d:0.00}KiB";
            }
            else if (bytes >= 1_048_576 && bytes < 1_073_741_824)
            {
                return $"{bytes / 1_048_576d:0.00}MiB";
            }
            else if (bytes >= 1_073_741_824 && bytes < 1_099_511_627_776)
            {
                return $"{bytes / 1_073_741_824d:0.00}GiB";
            }
            else
            {
                return $"{bytes / 1_099_511_627_776d:0.00}TiB";
            }
        }

        /// <summary>
        /// Convert a number of bytes to a base10 numbers of bits
        /// </summary>
        public static string AsBytesToFriendlyBitString(this long bytes)
        {
            decimal bits = bytes * 8;
            if (bits < 1_000_000)
            {
                return $"{bits / 1_000:0.00}Kb";
            }
            else if (bits >= 1_000_000 && bits < 1_000_000_000)
            {
                return $"{bits / 1_000_000:0.00}Mb";
            }
            else if (bits >= 1_000_000_000 && bits < 1_000_000_000_000)
            {
                return $"{bits / 1_000_000_000:0.00}Gb";
            }
            else
            {
                return $"{bits / 1_000_000_000_000:0.00}Tb";
            }
        }

        /// <summary>
        /// Given a source number, convert it to a baseX representation of that number.
        /// Primary goal is shortened counting values that are still "double-click safe" in browsers.
        /// Implementation details:<br/>
        ///     - Base2-Base63 conversions are custom implementation, but stable.<br/>
        ///     - Base2-Base10 is numeric.<br/>
        ///     - Base11-Base36 is uppercase alphabet.<br/>
        ///     - Base37-Base62 is lowercase alphabet.<br/>
        ///     - Base63 adds underscore (to maintain double-click to copy behavior).<br/>
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation to use. Max of 63.</param>
        public static string ToBaseX(this long @this, byte @base)
        {
            bool wasNeg = false;
            if (@this < 0)
            {
                wasNeg = true;
                @this *= -1;
            }
            string positiveResult = ToBaseX((ulong)@this, @base);

            return wasNeg ? '-' + positiveResult : positiveResult;
        }

        /// <summary>
        /// Given a source number, convert it to a baseX representation of that number.
        /// Primary goal is shortened counting values that are still "double-click safe" in browsers.
        /// Implementation details:<br/>
        ///     - Base2-Base63 conversions are custom implementation, but stable.<br/>
        ///     - Base2-Base10 is numeric.<br/>
        ///     - Base11-Base36 is uppercase alphabet.<br/>
        ///     - Base37-Base62 is lowercase alphabet.<br/>
        ///     - Base63 adds underscore (to maintain double-click to copy behavior).<br/>
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation to use. Max of 63.</param>
        public static string ToBaseX(this ulong @this, byte @base)
        {
            if (@base < 2 || @base > 63)
            {
                throw new ArgumentOutOfRangeException(nameof(@base), "Maximum of Base63 and minimum of Base2");
            }
            else if (@this == 0)
            {
                return "0";
            }
            else if (@base == 10)
            {
                return @this.ToString(CultureInfo.InvariantCulture);
            }

            string chars = BaseXChars.Substring(0, @base);
            StringBuilder sb = new();

            while (@this > 0)
            {
                _ = sb.Insert(0, chars[(int)(@this % (ulong)chars.Length)]);
                @this /= (ulong)chars.Length;
            }

            return sb.ToString();
        }
    

        /// <summary>
        /// Given a baseX representation of a number, as produced by <see cref="ToBaseX(long, byte)"/>, convert it back to the number.
        /// A leading '-' marks a negative number.
        /// Base2-Base36 accept lowercase letters as well as uppercase, so "ff" and "FF" are both 255 in base16.
        /// Base37-Base63 are case-sensitive, because there lowercase letters are separate digits.
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation the source is in. Max of 63.</param>
        /// <exception cref="FormatException">The source is empty or has a character that is not a digit in the base.</exception>
        /// <exception cref="OverflowException">The source is outside the range of <see cref="long"/>.</exception>
        public static long FromBaseX(this string @this, byte @base)
        {
            ArgumentNullException.ThrowIfNull(@this);

            bool isNeg = @this.StartsWith('-');
            ulong magnitude = FromBaseXUnsigned(isNeg ? @this[1..] : @this, @base);

            if (isNeg)
            {
                if (magnitude > (ulong)long.MaxValue + 1)
                {
                    throw new OverflowException($"'{@this}' in base{@base} is less than {long.MinValue}.");
                }
                return unchecked(-(long)magnitude);
            }
            else if (magnitude > long.MaxValue)
            {
                throw new OverflowException($"'{@this}' in base{@base} is greater than {long.MaxValue}.");
            }
            return (long)magnitude;
        }

        /// <summary>
        /// Given a baseX representation of a non-negative number, as produced by <see cref="ToBaseX(ulong, byte)"/>, convert it back to the number.
        /// Base2-Base36 accept lowercase letters as well as uppercase, so "ff" and "FF" are both 255 in base16.
        /// Base37-Base63 are case-sensitive, because there lowercase letters are separate digits.
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation the source is in. Max of 63.</param>
        /// <exception cref="FormatException">The source is empty or has a character that is not a digit in the base.</exception>
        /// <exception cref="OverflowException">The source is greater than <see cref="ulong.MaxValue"/>.</exception>
        public static ulong FromBaseXUnsigned(this string @this, byte @base)
        {
            ArgumentNullException.ThrowIfNull(@this);
            if (@base < 2 || @base > 63)
            {
                throw new ArgumentOutOfRangeException(nameof(@base), "Maximum of Base63 and minimum of Base2");
            }
            if (@this.Length == 0)
            {
                throw new FormatException("Source value is empty.");
            }

            ulong result = 0;
            foreach (char c in @this)
            {
                int digit = ParseBaseXDigit(c, @base);

                try
                {
                    result = checked((result * @base) + (ulong)digit);
                }
                catch (OverflowException)
                {
                    throw new OverflowException($"'{@this}' in base{@base} is greater than {ulong.MaxValue}.");
                }
            }

            return result;
        }

        /// <summary>
        /// Given a source number of any size, convert it to a baseX representation of that number.
        /// Uses the same digits as <see cref="ToBaseX(long, byte)"/>, so the two agree for any value that fits in a <see cref="long"/>.
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation to use. Max of 63.</param>
        public static string ToBaseX(this BigInteger @this, byte @base)
        {
            if (@base < 2 || @base > 63)
            {
                throw new ArgumentOutOfRangeException(nameof(@base), "Maximum of Base63 and minimum of Base2");
            }
            else if (@this.IsZero)
            {
                return "0";
            }
            else if (@base == 10)
            {
                return @this.ToString(CultureInfo.InvariantCulture);
            }

            bool wasNeg = @this.Sign < 0;
            BigInteger remaining = BigInteger.Abs(@this);
            StringBuilder sb = new();

            while (!remaining.IsZero)
            {
                remaining = BigInteger.DivRem(remaining, @base, out BigInteger digit);
                _ = sb.Append(BaseXChars[(int)digit]);
            }
            if (wasNeg)
            {
                _ = sb.Append('-');
            }

            char[] chars = new char[sb.Length];
            sb.CopyTo(0, chars, 0, sb.Length);
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>
        /// Given a baseX representation of a number of any size, as produced by <see cref="ToBaseX(BigInteger, byte)"/>, convert it back to the number.
        /// A leading '-' marks a negative number.
        /// Base2-Base36 accept lowercase letters as well as uppercase, so "ff" and "FF" are both 255 in base16.
        /// Base37-Base63 are case-sensitive, because there lowercase letters are separate digits.
        /// </summary>
        /// <param name="this">Source value to convert</param>
        /// <param name="base">The base-X notation the source is in. Max of 63.</param>
        /// <exception cref="FormatException">The source is empty or has a character that is not a digit in the base.</exception>
        public static BigInteger FromBaseXBigInteger(this string @this, byte @base)
        {
            ArgumentNullException.ThrowIfNull(@this);
            if (@base < 2 || @base > 63)
            {
                throw new ArgumentOutOfRangeException(nameof(@base), "Maximum of Base63 and minimum of Base2");
            }

            bool isNeg = @this.StartsWith('-');
            int start = isNeg ? 1 : 0;
            if (@this.Length == start)
            {
                throw new FormatException("Source value is empty.");
            }

            BigInteger result = BigInteger.Zero;
            for (int i = start; i < @this.Length; i++)
            {
                result = (result * @base) + ParseBaseXDigit(@this[i], @base);
            }

            return isNeg ? -result : result;
        }

        private static int ParseBaseXDigit(char c, byte @base)
        {
            char digitChar = @base <= 36 ? char.ToUpperInvariant(c) : c;
            int digit = BaseXChars.IndexOf(digitChar, StringComparison.Ordinal);
            if (digit < 0 || digit >= @base)
            {
                throw new FormatException($"'{c}' is not a digit in base{@base}.");
            }
            return digit;
        }
    }
}
