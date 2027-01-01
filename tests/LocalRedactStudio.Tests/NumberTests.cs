using LocalRedactStudio.Core.Text;

namespace LocalRedactStudio.Tests;

/// <summary>
/// Telephone numbers and personal identity codes. The identity codes have individual numbers from 900 to 999, which are
/// never given to a person.
/// </summary>
public class NumberTests
{
    private static string Redact(string text, params string[] disabled) => TextRedactor.Apply(
        text,
        TextDetector.Detect(text, new DetectionSettings { FindRepeats = false, DisabledRules = disabled }, TestContext.Current.CancellationToken).Findings).Text;

    [Theory]
    [InlineData("0401234567")]
    [InlineData("050123456")]
    [InlineData("04571234567")]
    [InlineData("040 1234567")]
    [InlineData("040-1234567")]
    [InlineData("040 123 4567")]
    [InlineData("040-123 4567")]
    [InlineData("050 12 34 567")]
    [InlineData("050 123 45 67")]
    [InlineData("0400 123 456")]
    [InlineData("0400\u00A0123\u00A0456")]
    [InlineData("040\u2011123\u20114567")]
    [InlineData("(040) 123 4567")]
    [InlineData("09 123 4567")]
    [InlineData("09-1234567")]
    [InlineData("09 1234 5678")]
    [InlineData("(09) 123 4567")]
    [InlineData("(09)1234567")]
    [InlineData("013 123 456")]
    [InlineData("020 123 4567")]
    [InlineData("0295 123 456")]
    [InlineData("0800 12345")]
    [InlineData("+358401234567")]
    [InlineData("+358 40 1234567")]
    [InlineData("+358 40 123 4567")]
    [InlineData("+358-40-123-4567")]
    [InlineData("+358 (0)40 123 4567")]
    [InlineData("+358 040 123 4567")]
    [InlineData("+358 50 12 34 567")]
    [InlineData("+358 9 1234 5678")]
    [InlineData("+358 9 123 456")]
    [InlineData("+358 457 123 4567")]
    [InlineData("00358 40 123 4567")]
    [InlineData("00358401234567")]
    [InlineData("%2B358401234567")]
    [InlineData("+46 8 123 456 78")]
    [InlineData("+1 (202) 555-0143")]
    [InlineData("+12025550143")]
    [InlineData("+44 20 7946 0958")]
    public void PhoneNumbers(string number)
    {
        foreach (var format in (string[])["{0}", "call {0}.", "phone={0}&x=1", "\"{0}\",", "1,{0},2", "10:00 {0} ok", "2027-01-02 {0}, x", "tel:{0}"])
        {
            Assert.Equal(format.Replace("{0}", "[REDACTED:PHONE]", StringComparison.Ordinal), Redact(format.Replace("{0}", number, StringComparison.Ordinal)));
        }
    }

    [Theory]
    [InlineData("040 1234567 050 7654321", "[REDACTED:PHONE] [REDACTED:PHONE]")]
    [InlineData("040 123 4567 050 765 4321", "[REDACTED:PHONE] [REDACTED:PHONE]")]
    [InlineData("10:05 050 123 4567, item 05 050 123 4567", "10:05 [REDACTED:PHONE], item 05 [REDACTED:PHONE]")]
    [InlineData("row 09 1234 040 1234567", "row [REDACTED:PHONE]")]
    [InlineData("+358401234567 200 45 ms", "[REDACTED:PHONE] 200 45 ms")]
    [InlineData("+358 40 123 4567 12 items", "[REDACTED:PHONE] 12 items")]
    [InlineData("+44 20 7946 0958 2027-01-01", "[REDACTED:PHONE] 2027-01-01")]
    public void NothingIsLostOrAddedNextToAPhoneNumber(string text, string expected) => Assert.Equal(expected, Redact(text));

    [Theory]
    [InlineData("2027-01-02 02-01-2027 02.01.2027 05 12 2026 05122026 20270102")]
    [InlineData("id 09 2027-01-01 10:05 05 2027-01 05 20270101")]
    [InlineData("10:05 123 456 and 10.05 123 456 and 2027-01-05 123 4567")]
    [InlineData("+2027-01-01 10:00:00 and 10:00:00+0200 and +0200 12345")]
    [InlineData("10.0.26100.1 and 1.2.3 and v0.9.123 and 040.123.45.67")]
    [InlineData("orderId=12345678901234 004012345678 0401234567890 x0401234567 0401234567x id_0401234567")]
    [InlineData("INV-0401234567 and INV-040-123-4567 and 040-1234567-89 and 951-0-12345-6")]
    [InlineData("3f0a1b2c-0401-4f3a-9a1b-0401234567ab")]
    [InlineData("1 050 123 456 and 12 345 050 123 456")]
    [InlineData("FI21 0457 1234 5600 0785 and 4929 0400 1234 5678")]
    [InlineData("1790000000 1790000000123 0.0401234567")]
    [InlineData("0101 0110 1010 and 010 1010101")]
    [InlineData("ab+358401234567cd and x+46701234567")]
    [InlineData("+15000000 and +1 2 3 and 040 and 112 and 0800")]
    public void TextThatOnlyLooksLikeAPhoneNumber(string text) => Assert.Equal(text, Redact(text, "ipv4"));

    [Fact]
    public void AnIpAddressIsNotAPhoneNumber() => Assert.Equal("050 [REDACTED:IP] 040", Redact("050 192.0.2.17 040"));

    [Fact]
    public void IdentityCodesWithEveryCenturySign()
    {
        foreach (var sign in "+-YXWVUABCDEF")
        {
            Assert.Equal($"hetu [REDACTED:IDENTITY-CODE], ok", Redact($"hetu 010190{sign}900P, ok"));
        }

        Assert.Equal("[REDACTED:IDENTITY-CODE] [REDACTED:IDENTITY-CODE]", Redact("311299-999E 010190a900p"));
        Assert.Equal("[REDACTED:IDENTITY-CODE]", Redact("010190\u2013900P"));
        Assert.Equal("hetu=[REDACTED:IDENTITY-CODE]&x", Redact("hetu=010190-900P&x"));
        // All digits: the phone rule does not take it over.
        Assert.Equal("[REDACTED:IDENTITY-CODE]", Redact("290204A9500"));
        Assert.Equal("[REDACTED:IDENTITY-CODE]", Redact("290204-9500"));
    }

    [Theory]
    [InlineData("010190-900A 010190-900R")] // wrong check character
    [InlineData("320190-900P 001190-9000 011390-900P")] // no such date
    [InlineData("010190G900P 010190Z900P 010190 900P 010190900P")] // no such sign
    [InlineData("1010190-900P 010190-900PX 010190-900P1 x010190-900P")] // part of something longer
    public void TextThatOnlyLooksLikeAnIdentityCode(string text) => Assert.Equal(text, Redact(text));

    [Fact]
    public void LeapDaysFollowTheCentury()
    {
        // 2000 was a leap year, 1900 and 1800 were not. The check character is right in all of them.
        Assert.Equal("[REDACTED:IDENTITY-CODE] 290200-901C 290200+901C", Redact("290200A901C 290200-901C 290200+901C"));
    }

    [Fact]
    public void TheNewRulesCanBeSwitchedOff()
    {
        const string Text = "040 1234567 010190-900P";
        Assert.Equal(Text, Redact(Text, "phone", "personal-identity-code"));
    }

    [Fact]
    public void LongRunsOfDigitsDoNotStallTheSearch()
    {
        foreach (var piece in (string[])["0", "040 ", "+358 ", "+1 ", "010190-", "(09) ", "12 "])
        {
            var text = string.Concat(Enumerable.Repeat(piece, 200_000 / piece.Length));
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Redact(text);
            Assert.True(watch.Elapsed < TimeSpan.FromSeconds(10), $"{piece} took {watch.Elapsed}");
        }
    }
}
