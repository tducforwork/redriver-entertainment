using RedRiver.Entertainment.Core.Security;
using RedRiver.Entertainment.Web.Consult;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Packaging;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.OperationStatus;
using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Infrastructure.Migrations;

namespace RedRiver.Entertainment.Web.Migrations;

// Cấu hình không đồng bộ được bằng uSync (nhóm người dùng). Umbraco chạy plan này khi khởi động
// và ghi trạng thái từng bước vào database, nên mỗi bước chỉ chạy một lần trên một database.
public sealed class EntertainmentMigrationPlan : PackageMigrationPlan
{
    public EntertainmentMigrationPlan()
        : base("RedRiver.Entertainment.Web")
    {
    }

    protected override void DefinePlan() =>
        To<CreateEditorialUserGroups>("rre-user-groups-1")
            .To<CreateConsultTables>("rre-consult-1");
}

// Tạo bốn nhóm theo EditorialRoles; nhóm đã có thì giữ nguyên.
public sealed class CreateEditorialUserGroups(
    IMigrationContext context,
    IUserGroupService userGroupService,
    IShortStringHelper shortStringHelper) : AsyncMigrationBase(context)
{
    protected override async Task MigrateAsync()
    {
        foreach (EditorialRole role in EditorialRoles.All)
        {
            if (await userGroupService.GetAsync(role.Alias) is not null)
            {
                continue;
            }

            var group = new UserGroup(shortStringHelper)
            {
                Alias = role.Alias,
                Name = role.Name,
                Icon = role.Icon,
                HasAccessToAllLanguages = true,
                Permissions = role.Permissions.ToHashSet(),
            };

            // Nhóm không vào khu vực nào thì không đặt nút gốc nội dung, media.
            if (role.Sections.Count > 0)
            {
                group.StartContentId = Constants.System.Root;
                group.StartMediaId = Constants.System.Root;
            }

            foreach (string section in role.Sections)
            {
                group.AddAllowedSection(section);
            }

            Attempt<IUserGroup, UserGroupOperationStatus> result =
                await userGroupService.CreateAsync(group, Constants.Security.SuperUserKey, []);
            if (!result.Success)
            {
                throw new InvalidOperationException($"Không tạo được nhóm {role.Alias}: {result.Status}");
            }
        }
    }
}

// Bảng yêu cầu tư vấn, hàng đợi thư dùng chung và cấu hình người nhận. Bảng đã có thì giữ nguyên.
public sealed class CreateConsultTables(IMigrationContext context) : AsyncMigrationBase(context)
{
    protected override Task MigrateAsync()
    {
        if (!TableExists(ConsultRequestRow.Name))
        {
            Create.Table<ConsultRequestRow>().Do();
        }

        if (!TableExists(EmailOutboxRow.Name))
        {
            Create.Table<EmailOutboxRow>().Do();
        }

        if (!TableExists(ConsultSettingsRow.Name))
        {
            Create.Table<ConsultSettingsRow>().Do();
        }

        return Task.CompletedTask;
    }
}
