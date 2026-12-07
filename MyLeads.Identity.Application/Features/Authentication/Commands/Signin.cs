using Microsoft.AspNetCore.Identity;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.Authentication.Commands
{
    public class Signin(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService,
        IMembershipRepository membershipRepository)
    {
        public async Task<SigninResponse> ExecuteAsync(
            SigninRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Password is required.");

            var user = await userRepository.GetByEmailAsync(
               request.Email.Trim(),
               cancellationToken);

            if (user == null)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            if (!user.IsActive)
                throw new UnauthorizedAccessException(
                    "Your account is inactive.");

            var passwordResult = passwordHasher.VerifyHashedPassword(
               user,
               user.PasswordHash,
               request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");

            var memberships = await membershipRepository.GetActiveByUserIdAsync(
                user.Id,
                cancellationToken);

            var accessToken = tokenService.GenerateAccessToken(user);

            return new SigninResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                AccessToken = accessToken,
                Companies = memberships.Select(m => new CompanyMembershipResponse
                {
                    CompanyId = m.CompanyId,
                    RoleId = m.RoleId
                }).ToList()
            };
        }
    }
}
