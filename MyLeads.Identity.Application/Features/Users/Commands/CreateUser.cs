using Microsoft.AspNetCore.Identity;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.Users.Commands
{
    public class CreateUser
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        public CreateUser(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }  

        public async Task<CreateUserResponse> CreateUserAsync(
            CreateUserRequest request,
            CancellationToken ct = default  )
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Password is required.");

            var email = request.Email.Trim();

            var existingUser = await _userRepository.GetByEmailAsync(
                email, ct);

            if(existingUser != null)
            {
                var verificationResult = _passwordHasher.VerifyHashedPassword(
                    existingUser, existingUser.PasswordHash, request.Password);

                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    throw new UnauthorizedAccessException(
                        "Invalid registration credentials."
                        );
                }

                return new CreateUserResponse
                {
                    UserId = existingUser.Id,
                    FullName = existingUser.FullName,
                    Email = existingUser.Email
                };
            }

            //if (existingUser != null)
            //    throw new InvalidOperationException(
            //        "An account with this email already exists.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                IsActive = true,
                IsEmailVerified = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _userRepository.AddAsync(user, ct);
            await _userRepository.SaveChangesAsync(ct);

            return new CreateUserResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email
            };

        }

    }
}
