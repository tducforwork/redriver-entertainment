using NPoco;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace RedRiver.Entertainment.Web.Consult;

// Một dòng duy nhất (id = 1): máy chủ gửi thư nhập trong Backoffice. Phần không bí mật lưu dạng JSON để thêm trường
// không cần migration; mật khẩu lưu riêng, đã mã hóa bằng Data Protection.
[TableName(Name)]
[PrimaryKey("id", AutoIncrement = false)]
[ExplicitColumns]
public sealed class MailSettingsRow
{
    public const string Name = "rrMailSettings";
    public const int SingleId = 1;

    [Column("id")]
    [PrimaryKeyColumn(AutoIncrement = false, Name = "PK_rrMailSettings")]
    public int Id { get; set; } = SingleId;

    [Column("settings")]
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    public string Settings { get; set; } = "{}";

    [Column("passwordCipher")]
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? PasswordCipher { get; set; }

    [Column("updatedUtc")]
    public DateTime UpdatedUtc { get; set; }

    [Column("updatedBy")]
    [Length(255)]
    public string UpdatedBy { get; set; } = string.Empty;
}
