using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Pulse8.Application.Common.Interfaces;

namespace Pulse8.Infrastructure.Services;

/// <summary>
/// Wrapper que escolhe entre SendGrid (recomendado) e SMTP baseado na configuração
/// </summary>
public class EmailServiceWrapper : IEmailService
{
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailServiceWrapper> _logger;

    public EmailServiceWrapper(
        IConfiguration configuration,
        ILogger<EmailServiceWrapper> logger,
        ILoggerFactory loggerFactory)
    {
        _logger = logger;

        // Verifica qual provedor usar (SendGrid é o padrão recomendado)
        var provider = GetConfigValue(configuration, "Email:Provider", "SendGrid");

        if (provider.Equals("SendGrid", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Usando SendGrid como provedor de email (recomendado para Render)");
            var sendGridLogger = loggerFactory.CreateLogger<SendGridEmailService>();
            _emailService = new SendGridEmailService(configuration, sendGridLogger);
        }
        else
        {
            _logger.LogInformation("Usando SMTP como provedor de email");
            var smtpLogger = loggerFactory.CreateLogger<EmailService>();
            _emailService = new EmailService(configuration, smtpLogger);
        }
    }

    private string GetConfigValue(IConfiguration configuration, string key, string defaultValue = null)
    {
        var value = configuration[key];
        
        if (string.IsNullOrEmpty(value))
        {
            var envKey = key.Replace(":", "__");
            value = Environment.GetEnvironmentVariable(envKey);
        }
        
        if (string.IsNullOrEmpty(value) && defaultValue != null)
        {
            return defaultValue;
        }
        
        return value;
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
    {
        await _emailService.SendEmailAsync(to, subject, body, isHtml);
    }
}

