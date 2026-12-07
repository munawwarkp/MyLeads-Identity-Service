using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IEmailSender
    {
            Task SendEmailAsync(
                string to,
                string subject,
                string body,
                CancellationToken cancellationToken = default);
        
    }
}
