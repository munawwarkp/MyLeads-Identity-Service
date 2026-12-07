using Microsoft.AspNetCore.Identity;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Repositories
{
    public class PasswordService(IPasswordHasher<User> passwordHasher) : IPasswordService
    {
        public bool VerifyPassword(User user, string password)
        {
            var result =  passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

            return result != PasswordVerificationResult.Failed;
        }

      
    }
}
