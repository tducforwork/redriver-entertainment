using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingCodeTests
{
    [Fact]
    public void Codes_have_prefix_and_fixed_length_from_the_safe_alphabet()
    {
        for (int i = 0; i < 2000; i++)
        {
            string code = BookingCode.Generate(System.Security.Cryptography.RandomNumberGenerator.GetInt32);
            Assert.Equal(Booking.CodeLength, code.Length);
            Assert.StartsWith("RRE-", code, StringComparison.Ordinal);
            Assert.All(code[4..], c => Assert.Contains(c, BookingCode.Alphabet));
        }
    }

    [Fact]
    public void Alphabet_has_no_lookalike_characters()
    {
        foreach (char c in "01OIlo")
        {
            Assert.DoesNotContain(c, BookingCode.Alphabet);
        }

        Assert.Equal(32, BookingCode.Alphabet.Length);
    }

    [Fact]
    public void Generate_uses_the_random_source_in_order()
    {
        Queue<int> source = new([0, 1, 2, 3, 4, 5]);
        Assert.Equal("RRE-234567", BookingCode.Generate(_ => source.Dequeue()));
    }

    [Theory]
    [InlineData("RRE-24A7KQ", true)]
    [InlineData("rre-24a7kq", false)]
    [InlineData("RRE-24A7K", false)]
    [InlineData("RRE-24A7K0", false)]
    [InlineData("XXX-24A7KQ", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsWellFormed(string? code, bool expected) => Assert.Equal(expected, BookingCode.IsWellFormed(code));

    [Fact]
    public void Access_tokens_are_22_url_safe_characters_and_differ()
    {
        string a = BookingCode.NewToken();
        string b = BookingCode.NewToken();
        Assert.Equal(Booking.TokenLength, a.Length);
        Assert.Matches("^[A-Za-z0-9_-]{22}$", a);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Reference_guid_is_stable_and_unique_per_booking_id()
    {
        Assert.Equal(BookingCode.Reference(7), BookingCode.Reference(7));
        Assert.NotEqual(BookingCode.Reference(7), BookingCode.Reference(8));
    }
}
