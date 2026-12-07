using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Interfaces
{
    public interface IPasswordService
    {
        bool VerifyPassword(
            User user,
            string password);
    }
}
