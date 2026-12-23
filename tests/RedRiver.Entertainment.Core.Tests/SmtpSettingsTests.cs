using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Tests;

public class SmtpSettingsTests
{
    private static readonly SmtpSettings _valid = new(
        "smtp.example.com", 587, MailSecurity.StartTls, "gui@example.com", "gui@example.com", null);

    [Fact]
    public void ValidSettingsPass() => Assert.Empty(SmtpSettingsRules.Validate(_valid, hasPassword: true));

    [Fact]
    public void UsernameNeedsPassword() =>
        Assert.Equal(["password"], SmtpSettingsRules.Validate(_valid, hasPassword: false).Keys);

    [Fact]
    public void NoUsernameNeedsNoPassword() =>
        Assert.Empty(SmtpSettingsRules.Validate(_valid with { Username = " " }, hasPassword: false));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://smtp.example.com")]
    [InlineData("smtp.example.com:587")]
    [InlineData("smtp example.com")]
    public void BadHostIsRejected(string? host) =>
        Assert.Equal(["host"], SmtpSettingsRules.Validate(_valid with { Host = host }, true).Keys);

    [Theory]
    [InlineData(0)]
    [InlineData(70000)]
    public void BadPortIsRejected(int port) =>
        Assert.Equal(["port"], SmtpSettingsRules.Validate(_valid with { Port = port }, true).Keys);

    [Theory]
    [InlineData(null)]
    [InlineData("khong-hop-le")]
    public void FromAddressMustBeEmail(string? from) =>
        Assert.Equal(["fromAddress"], SmtpSettingsRules.Validate(_valid with { FromAddress = from }, true).Keys);

    [Fact]
    public void FromNameCannotBreakLines() =>
        Assert.Equal(["fromName"], SmtpSettingsRules.Validate(_valid with { FromName = "a\r\nBcc: b" }, true).Keys);

    [Fact]
    public void NormalizeTrimsAndFillsName()
    {
        SmtpSettings clean = SmtpSettingsRules.Normalize(
            _valid with { Host = " SMTP.Example.com ", Username = " ", FromName = " " });
        Assert.Equal("smtp.example.com", clean.Host);
        Assert.Null(clean.Username);
        Assert.Equal(SmtpSettings.DefaultFromName, clean.FromName);
    }

    // Giữ mật khẩu cũ khi đổi máy chủ sẽ gửi mật khẩu đó tới máy chủ mới.
    [Theory]
    [InlineData("SMTP.example.com ", "gui@example.com", true)]
    [InlineData("smtp.khac.example", "gui@example.com", false)]
    [InlineData("smtp.example.com", "khac@example.com", false)]
    public void SavedPasswordOnlyStaysWithSameAccount(string host, string username, bool kept) =>
        Assert.Equal(kept, SmtpSettingsRules.CanKeepPassword(_valid, _valid with { Host = host, Username = username }));

    [Fact]
    public void CanSendNeedsHostAndFrom()
    {
        Assert.True(_valid.CanSend);
        Assert.False((_valid with { Host = null }).CanSend);
        Assert.False((_valid with { FromAddress = null }).CanSend);
    }
}
