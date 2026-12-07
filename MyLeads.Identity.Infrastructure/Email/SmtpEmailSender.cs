using Microsoft.Extensions.Options;
using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Email
{
    public class SmtpEmailSender: IEmailSender
    {
        private readonly SmtpOptions _options;

        public SmtpEmailSender(IOptions<SmtpOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string body,
            CancellationToken cancellationToken = default)
        {
            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                Credentials = new NetworkCredential(
                   _options.UserName,
                   _options.Password),

                EnableSsl = true
            };

            using var message = new MailMessage
            {
                From = new MailAddress(
                  _options.FromEmail,
                  _options.FromName),

                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(to);

            await client.SendMailAsync(message, cancellationToken);
        }
    }
}
