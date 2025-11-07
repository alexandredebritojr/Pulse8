using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Pulse8.Application.Common.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Pulse8.Infrastructure.Services;

public class SendGridEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SendGridEmailService> _logger;
    private readonly SendGridClient _client;
    private readonly string _fromEmail;
    private readonly string _fromName;

    public SendGridEmailService(IConfiguration configuration, ILogger<SendGridEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        // Lê a API Key do SendGrid
        var apiKey = GetConfigValue("Email:SendGridApiKey");
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException(
                "Email:SendGridApiKey não configurado. Configure a variável de ambiente Email__SendGridApiKey no Render.");
        }

        _client = new SendGridClient(apiKey);

        // Lê configurações do remetente
        _fromEmail = GetConfigValue("Email:FromEmail");
        _fromName = GetConfigValue("Email:FromName", "Pulse8");

        if (string.IsNullOrEmpty(_fromEmail))
        {
            throw new InvalidOperationException(
                "Email:FromEmail não configurado. Configure a variável de ambiente Email__FromEmail no Render.");
        }

        _logger.LogInformation("SendGridEmailService inicializado. FromEmail: {FromEmail}, FromName: {FromName}", 
            _fromEmail, _fromName);
    }

    private string GetConfigValue(string key, string defaultValue = null)
    {
        // Tenta ler da configuração primeiro (appsettings.json ou variáveis de ambiente com __)
        var value = _configuration[key];
        
        // Se não encontrar, tenta ler diretamente da variável de ambiente
        if (string.IsNullOrEmpty(value))
        {
            // Converte Email:SmtpHost para Email__SmtpHost
            var envKey = key.Replace(":", "__");
            value = Environment.GetEnvironmentVariable(envKey);
        }
        
        // Se ainda não encontrar e tiver defaultValue, usa ele
        if (string.IsNullOrEmpty(value) && defaultValue != null)
        {
            return defaultValue;
        }
        
        return value;
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
    {
        try
        {
            _logger.LogInformation("Preparando envio de email via SendGrid para {To}", to);

            var from = new EmailAddress(_fromEmail, _fromName);
            var toEmail = new EmailAddress(to);
            
            var message = MailHelper.CreateSingleEmail(from, toEmail, subject, 
                isHtml ? null : body, 
                isHtml ? body : null);

            _logger.LogInformation("Enviando email via SendGrid API para {To}", to);

            var response = await _client.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email enviado com sucesso via SendGrid para {To}. StatusCode: {StatusCode}", 
                    to, response.StatusCode);
            }
            else
            {
                var responseBody = await response.Body.ReadAsStringAsync();
                _logger.LogError(
                    "Erro ao enviar email via SendGrid. StatusCode: {StatusCode}, Body: {Body}", 
                    response.StatusCode, responseBody);
                
                throw new InvalidOperationException(
                    $"Erro ao enviar email via SendGrid. StatusCode: {response.StatusCode}, Body: {responseBody}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar email via SendGrid para {To}. Detalhes: {Message}", to, ex.Message);
            throw new InvalidOperationException($"Erro ao enviar email via SendGrid: {ex.Message}", ex);
        }
    }
}

