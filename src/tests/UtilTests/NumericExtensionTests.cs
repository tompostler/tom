using System.Numerics;
using Unlimitedinf.Utilities.Extensions;

namespace tests.UtilTests
{
    [TestClass]
    public sealed class NumericExtensionTests
    {
        [TestMethod]
        [DataRow(-1, 2, "-1")]
        [DataRow(-1, 10, "-1")]
        [DataRow(-1, 16, "-1")]
        [DataRow(-1, 36, "-1")]
        [DataRow(-1, 42, "-1")]
        [DataRow(-1, 63, "-1")]
        [DataRow(0, 2, "0")]
        [DataRow(0, 10, "0")]
        [DataRow(0, 16, "0")]
        [DataRow(0, 36, "0")]
        [DataRow(0, 42, "0")]
        [DataRow(0, 63, "0")]
        [DataRow(1, 2, "1")]
        [DataRow(1, 10, "1")]
        [DataRow(1, 16, "1")]
        [DataRow(1, 36, "1")]
        [DataRow(1, 42, "1")]
        [DataRow(1, 63, "1")]
        [DataRow(42, 2, "101010")]
        [DataRow(42, 10, "42")]
        [DataRow(42, 16, "2A")]
        [DataRow(42, 36, "16")]
        [DataRow(42, 42, "10")]
        [DataRow(42, 63, "g")]
        [DataRow(1234567890, 2, "1001001100101100000001011010010")]
        [DataRow(1234567890, 10, "1234567890")]
        [DataRow(1234567890, 16, "499602D2")]
        [DataRow(1234567890, 36, "KF12OI")]
        [DataRow(1234567890, 42, "9IVMHO")]
        [DataRow(1234567890, 63, "1FNLdj")]
        [DataRow(9876543210, 2, "1001001100101100000001011011101010")]
        [DataRow(9876543210, 10, "9876543210")]
        [DataRow(9876543210, 16, "24CB016EA")]
        [DataRow(9876543210, 36, "4JC8LII")]
        [DataRow(9876543210, 42, "1XO0BGU")]
        [DataRow(9876543210, 63, "9xyl49")]
        [DataRow(-96869239493027, 2, "-10110000001101000100000100111000001000110100011")]
        [DataRow(-96869239493027, 10, "-96869239493027")]
        [DataRow(-96869239493027, 16, "-581A209C11A3")]
        [DataRow(-96869239493027, 36, "-YC5443RFN")]
        [DataRow(-96869239493027, 42, "-A07WaT9fT")]
        [DataRow(-96869239493027, 63, "-ObKUq_mo")]
        [DataRow(96869239493027, 2, "10110000001101000100000100111000001000110100011")]
        [DataRow(96869239493027, 10, "96869239493027")]
        [DataRow(96869239493027, 16, "581A209C11A3")]
        [DataRow(96869239493027, 36, "YC5443RFN")]
        [DataRow(96869239493027, 42, "A07WaT9fT")]
        [DataRow(96869239493027, 63, "ObKUq_mo")]
        public void ToBaseXTests(long source, int @base, string target)
        {
            // Arrange
            // Act
            string actual = source.ToBaseX((byte)@base);
            string actualBig = new BigInteger(source).ToBaseX((byte)@base);

            // Assert
            Assert.AreEqual(target, actual);
            Assert.AreEqual(target, actualBig);
            Assert.AreEqual(source, target.FromBaseXBigInteger((byte)@base));
        }

        [TestMethod]
        [DataRow(0L)]
        [DataRow(42L)]
        [DataRow(-96869239493027L)]
        [DataRow(long.MaxValue)]
        [DataRow(long.MinValue)]
        public void FromBaseX_RoundTripsToBaseX(long source)
        {
            for (byte @base = 2; @base <= 63; @base++)
            {
                Assert.AreEqual(source, source.ToBaseX(@base).FromBaseX(@base), $"base{@base}");
            }
        }

        [TestMethod]
        public void FromBaseXUnsigned_RoundTripsMaxValue()
        {
            for (byte @base = 2; @base <= 63; @base++)
            {
                Assert.AreEqual(ulong.MaxValue, ulong.MaxValue.ToBaseX(@base).FromBaseXUnsigned(@base), $"base{@base}");
            }
        }

        [TestMethod]
        public void FromBaseXBigInteger_RoundTripsPastUInt64()
        {
            BigInteger[] sources = [(BigInteger.One << 256) - 1, -(BigInteger.One << 64), BigInteger.Pow(10, 100)];
            foreach (BigInteger source in sources)
            {
                for (byte @base = 2; @base <= 63; @base++)
                {
                    Assert.AreEqual(source, source.ToBaseX(@base).FromBaseXBigInteger(@base), $"{source} in base{@base}");
                }
            }
        }

        [TestMethod]
        public void ToBaseXBigInteger_MatchesKnownValue()
            => Assert.AreEqual(new string('F', 64), ((BigInteger.One << 256) - 1).ToBaseX(16));

        [TestMethod]
        [DataRow("ff", 16, 255L)]
        [DataRow("Ff", 16, 255L)]
        [DataRow("kf12oi", 36, 1234567890L)]
        public void FromBaseX_IsCaseInsensitiveUpToBase36(string source, int @base, long target)
            => Assert.AreEqual(target, source.FromBaseX((byte)@base));

        [TestMethod]
        public void FromBaseX_IsCaseSensitiveAboveBase36()
            => Assert.AreNotEqual("A".FromBaseX(63), "a".FromBaseX(63));

        [TestMethod]
        [DataRow("", 10)]
        [DataRow("-", 10)]
        [DataRow("2", 2)]
        [DataRow("G", 16)]
        [DataRow("_", 62)]
        [DataRow("1 2", 10)]
        public void FromBaseX_RejectsInvalidDigits(string source, int @base)
        {
            _ = Assert.ThrowsExactly<FormatException>(() => source.FromBaseX((byte)@base));
            _ = Assert.ThrowsExactly<FormatException>(() => source.FromBaseXBigInteger((byte)@base));
        }

        [TestMethod]
        [DataRow("9223372036854775808")]
        [DataRow("-9223372036854775809")]
        [DataRow("18446744073709551616")]
        public void FromBaseX_RejectsValuesOutsideLong(string source)
            => _ = Assert.ThrowsExactly<OverflowException>(() => source.FromBaseX(10));
    }
}
