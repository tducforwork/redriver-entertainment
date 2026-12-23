using Microsoft.AspNetCore.Authorization;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Mail;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Consult;

public sealed class ConsultComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.Configure<ConsultOptions>(builder.Config.GetSection(ConsultOptions.Section));
        builder.Services.AddSingleton<SqlConsultStore>();
        builder.Services.AddSingleton<IConsultStore>(provider => provider.GetRequiredService<SqlConsultStore>());
        builder.Services.AddSingleton<IConsultAdmin>(provider => provider.GetRequiredService<SqlConsultStore>());
        builder.Services.AddSingleton<IEmailOutbox, SqlEmailOutbox>();
        builder.Services.AddSingleton<MailSecrets>();
        builder.Services.AddSingleton<MailSettingsService>();
        builder.Services.AddSingleton<IMailSender, SmtpMailSender>();
        builder.Services.AddUnique<IEmailSender, BackofficeEmailSender>();
        builder.Services.AddSingleton<ConsultSettingsStore>();
        builder.Services.AddSingleton<ConsultRecipientsProvider>();
        builder.Services.AddSingleton(provider =>
            new ConsultSubmission(provider.GetRequiredService<IConsultStore>(), TimeProvider.System));
        builder.Services.AddSingleton<ConsultRateLimiter>();
        builder.Services.AddScoped<ConsultIntake>();
        builder.Services.AddHostedService<EmailWorker>();
        // Phải là singleton: các authorizer singleton của Umbraco dùng IAuthorizationService.
        builder.Services.AddSingleton<IAuthorizationHandler, ConsultAccessHandler>();
        builder.Services.AddAuthorization(options => options.AddPolicy(
            ConsultPolicies.Access,
            policy => policy.RequireAuthenticatedUser().AddRequirements(new ConsultAccessRequirement())));
    }
}
