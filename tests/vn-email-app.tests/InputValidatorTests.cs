using nt106.r12_vn_emai_app.services;
using Xunit;

namespace vn_email_app.tests;

public sealed class InputValidatorTests
{
    [Theory]
    [InlineData("user@gmail.com")]
    [InlineData("user.name+tag@company.edu.vn")]
    [InlineData("  user@gmail.com  ")]
    public void IsValidEmail_AcceptsValidAddresses(string email)
    {
        Assert.True(InputValidator.IsValidEmail(email));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("user@localhost")]
    [InlineData("user@.gmail.com")]
    [InlineData("user@gmail.com.")]
    [InlineData("user@gmail..com")]
    [InlineData("Display Name <user@gmail.com>")]
    public void IsValidEmail_RejectsInvalidAddresses(string? email)
    {
        Assert.False(InputValidator.IsValidEmail(email));
    }

    [Fact]
    public void ParseRecipients_ParsesMultipleAndDeduplicates()
    {
        var ok = InputValidator.ParseRecipients(
            "alice@gmail.com; bob@example.com, ALICE@gmail.com",
            out var recipients,
            out var invalid);

        Assert.True(ok);
        Assert.Null(invalid);
        Assert.Equal(["alice@gmail.com", "bob@example.com"], recipients);
    }

    [Fact]
    public void ParseRecipients_ReportsInvalidEntry()
    {
        var ok = InputValidator.ParseRecipients(
            "alice@gmail.com, bad@host",
            out var recipients,
            out var invalid);

        Assert.False(ok);
        Assert.Equal("bad@host", invalid);
        Assert.Empty(recipients);
    }

    [Theory]
    [InlineData("abcdefghijklmnop", "abcdefghijklmnop")]
    [InlineData("abcd efgh ijkl mnop", "abcdefghijklmnop")]
    [InlineData("  ABCD efgh IJKL mnop  ", "ABCDefghIJKLmnop")]
    public void TryNormalizeAppPassword_Accepts16AsciiLetters(string input, string expected)
    {
        var ok = InputValidator.TryNormalizeAppPassword(input, out var normalized);

        Assert.True(ok);
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("abcdefghijklmnopq")]
    [InlineData("abcd1234efgh5678")]
    public void TryNormalizeAppPassword_RejectsInvalidFormats(string? input)
    {
        var ok = InputValidator.TryNormalizeAppPassword(input, out var normalized);

        Assert.False(ok);
        Assert.Equal(string.Empty, normalized);
    }
}
