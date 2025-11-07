using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using Pulse8.Application.Common.Interfaces;

namespace Pulse8.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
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
            _logger.LogInformation("Preparando envio de email para {To}", to);

            // Lê configurações com fallback para variáveis de ambiente
            var smtpHost = GetConfigValue("Email:SmtpHost", "smtp.gmail.com");
            var smtpPortStr = GetConfigValue("Email:SmtpPort", "587");
            var smtpUser = GetConfigValue("Email:SmtpUser");
            var smtpPassword = GetConfigValue("Email:SmtpPassword");
            var fromEmail = GetConfigValue("Email:FromEmail") ?? smtpUser;
            var fromName = GetConfigValue("Email:FromName", "Pulse8");

            // Log das configurações (sem senha)
            _logger.LogInformation("Configuração SMTP - Host: {Host}, Port: {Port}, User: {User}, FromEmail: {FromEmail}, FromName: {FromName}",
                smtpHost, smtpPortStr, smtpUser, fromEmail, fromName);

            // Validação das configurações obrigatórias
            if (string.IsNullOrEmpty(smtpUser))
            {
                _logger.LogError("Email:SmtpUser não configurado. Verifique as variáveis de ambiente Email__SmtpUser");
                throw new InvalidOperationException("Email:SmtpUser não configurado. Verifique as variáveis de ambiente Email__SmtpUser no Render.");
            }

            if (string.IsNullOrEmpty(smtpPassword))
            {
                _logger.LogError("Email:SmtpPassword não configurado. Verifique as variáveis de ambiente Email__SmtpPassword");
                throw new InvalidOperationException("Email:SmtpPassword não configurado. Verifique as variáveis de ambiente Email__SmtpPassword no Render.");
            }

            if (!int.TryParse(smtpPortStr, out var smtpPort))
            {
                _logger.LogError("Email:SmtpPort inválido: {Port}", smtpPortStr);
                throw new InvalidOperationException($"Email:SmtpPort inválido: {smtpPortStr}");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder();
            if (isHtml)
            {
                bodyBuilder.HtmlBody = body;
            }
            else
            {
                bodyBuilder.TextBody = body;
            }
            message.Body = bodyBuilder.ToMessageBody();

            // Tenta conectar usando diferentes estratégias
            Exception lastException = null;
            bool success = false;

            // Lista de configurações para tentar (porta 587 com STARTTLS primeiro, depois 465 com SSL)
            var connectionConfigs = new List<(int Port, SecureSocketOptions Options, string Name)>();
            
            // Adiciona a porta configurada primeiro
            if (smtpPort == 465)
            {
                connectionConfigs.Add((465, SecureSocketOptions.SslOnConnect, "Porta 465 (SSL)"));
            }
            else
            {
                connectionConfigs.Add((smtpPort, SecureSocketOptions.StartTls, $"Porta {smtpPort} (STARTTLS)"));
            }
            
            // Adiciona outras portas como fallback (sem duplicar)
            if (smtpPort != 587)
            {
                connectionConfigs.Add((587, SecureSocketOptions.StartTls, "Porta 587 (STARTTLS)"));
            }
            if (smtpPort != 465)
            {
                connectionConfigs.Add((465, SecureSocketOptions.SslOnConnect, "Porta 465 (SSL)"));
            }

            foreach (var config in connectionConfigs)
            {
                using var client = new SmtpClient();
                client.Timeout = 30000; // 30 segundos de timeout
                
                try
                {
                    _logger.LogInformation("Tentando conectar ao servidor SMTP {Host}:{Port} usando {Method}", smtpHost, config.Port, config.Name);
                    
                    // CancellationToken com timeout de 30 segundos
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                    
                    await client.ConnectAsync(smtpHost, config.Port, config.Options, cts.Token);
                    _logger.LogInformation("Conexão SMTP estabelecida com sucesso na {Method}", config.Name);

                    try
                    {
                        await client.AuthenticateAsync(smtpUser, smtpPassword, cts.Token);
                        _logger.LogInformation("Autenticação SMTP bem-sucedida");

                        await client.SendAsync(message, cts.Token);
                        _logger.LogInformation("Email enviado com sucesso para {To}", to);
                        
                        await client.DisconnectAsync(true, cts.Token);
                        success = true;
                        break;
                    }
                    catch (Exception authEx)
                    {
                        _logger.LogWarning(authEx, "Erro ao autenticar/enviar na {Method}. Tentando próxima configuração...", config.Name);
                        await client.DisconnectAsync(true);
                        lastException = authEx;
                        continue;
                    }
                }
                catch (System.TimeoutException timeoutEx)
                {
                    _logger.LogWarning(timeoutEx, "Timeout ao conectar na {Method} ({Host}:{Port}). Tentando próxima configuração...", config.Name, smtpHost, config.Port);
                    lastException = timeoutEx;
                    continue;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Erro ao conectar na {Method} ({Host}:{Port}). Tentando próxima configuração...", config.Name, smtpHost, config.Port);
                    lastException = ex;
                    continue;
                }
            }

            if (!success)
            {
                _logger.LogError(lastException, "Falha ao enviar email após tentar todas as configurações SMTP. O Render pode estar bloqueando conexões SMTP de saída. Considere usar um serviço de email profissional como SendGrid ou Mailgun.");
                
                if (lastException is System.TimeoutException)
                {
                    throw new InvalidOperationException(
                        "Timeout ao conectar ao servidor SMTP. O Render pode estar bloqueando conexões SMTP de saída na porta 587/465. " +
                        "Soluções: 1) Use um serviço de email profissional (SendGrid, Mailgun, Amazon SES) que oferece API HTTP, " +
                        "2) Entre em contato com o suporte do Render para verificar se há bloqueio de firewall, " +
                        "3) Verifique se o Gmail está bloqueando conexões do Render.", 
                        lastException);
                }
                
                throw new InvalidOperationException(
                    "Falha ao enviar email após tentar todas as configurações SMTP disponíveis. " +
                    "Considere usar um serviço de email profissional como SendGrid ou Mailgun que não depende de conexões SMTP diretas.", 
                    lastException);
            }
        }
        catch (InvalidOperationException)
        {
            // Re-throw para manter a mensagem específica
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar email para {To}. Detalhes: {Message}", to, ex.Message);
            throw new InvalidOperationException($"Erro ao enviar email: {ex.Message}", ex);
        }
    }
}



