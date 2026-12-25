using ServicesLayer.Abstraction;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ServicesLayer.Service
{
    internal class EmailConfirm : IEmailConfirm
    {
        private readonly IConfiguration _configuration;

        public EmailConfirm(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendEmail(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Khaled Hadad", _configuration["EmailSettings:Email"]!));
            message.To.Add(new MailboxAddress("", to));
            message.Subject=subject;
            var bodyBuilder=new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();
            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_configuration.GetSection("EmailSettings")["Host"]!,
                                          int.Parse(_configuration.GetSection("EmailSettings")["Port"]!),
                                          MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_configuration["EmailSettings:Email"]!, _configuration["EmailSettings:Password"]!);
                await client.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex.Message);
                throw;
            }
            finally
            {
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(true);
                }
            }


        }
    }
}
