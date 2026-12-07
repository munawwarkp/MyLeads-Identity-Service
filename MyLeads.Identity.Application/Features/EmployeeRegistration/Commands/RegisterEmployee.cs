using Microsoft.AspNetCore.Identity;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.Users.Commands;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MyLeads.Identity.Application.Features.EmployeeRegistration.Commands
{
    public class RegisterEmployee(
        CreateUser createUser,
        IRegistrationAttemptRepository registrationAttemptRepository,
        IInvitationRepository invitationRepository,
        IUserRepository userRepository, 
        IPasswordHasher<User> passwordHasher)
    {
        public async Task<RegisterEmployeeResponse> ExecuteAsync(
            RegisterEmployeeRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            {
                throw new ArgumentException(
                    "Idempotency key is required.");
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                throw new ArgumentException(
                    "Full name is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                throw new ArgumentException(
                    "Email is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException(
                    "Password is required.");
            }

            if (string.IsNullOrWhiteSpace(request.InvitationToken))
            {
                throw new ArgumentException(
                    "Invitation token is required.");
            }


            // Convert invitation token to hash
            var tokenBytes = Convert.FromBase64String(
                request.InvitationToken);

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(tokenBytes));

            // Find invitation using token hash
            var invitation = await invitationRepository.GetByTokenHashAsync(
                tokenHash,
                cancellationToken);

            if (invitation == null)
            {
                throw new InvalidOperationException(
                    "Invalid invitation token.");
            }

            if (invitation.Status != InvitationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "This invitation is no longer pending.");
            }

            if (invitation.ExpiresAtUtc <= DateTime.UtcNow)
            {
                invitation.Status = InvitationStatus.Expired;

                await invitationRepository.SaveChangesAsync(
                    cancellationToken);

                throw new InvalidOperationException(
                    "This invitation has expired.");
            }

            //verify the registration email
            if (!string.Equals(
                    request.Email.Trim(),
                    invitation.Email,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "The registration email does not match the invited email address.");
            }

            var registrationAttempt =
                await registrationAttemptRepository.GetByIdempotencyKeyAsync(
                    request.IdempotencyKey,
                    cancellationToken);

            if(registrationAttempt != null)
            {
                if(registrationAttempt.Type != RegistrationType.Employee)
                {
                    throw new InvalidOperationException(
                    "This idempotency key belongs to a different registration type.");
                }

                if (!string.Equals(
                  registrationAttempt.Email,
                  request.Email.Trim(),
                  StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "This idempotency key is already used for another registration.");
                }
            }
            else
            {
                var existingUser = await userRepository.GetByEmailAsync(
                    request.Email.Trim(),
                    cancellationToken);

                if (existingUser != null)
                {
                    throw new InvalidOperationException(
                        "An account with this email already exists. Please sign in.");
                }

                registrationAttempt = new RegistrationAttempt
                {
                    Id = Guid.NewGuid(),
                    IdempotencyKey = request.IdempotencyKey,
                    Email = request.Email.Trim(),
                    Type = RegistrationType.Employee,
                    Status = RegistrationStatus.Pending,
                    CreatedAtUtc = DateTime.UtcNow
                };

                await registrationAttemptRepository.AddAsync(
                   registrationAttempt,
                   cancellationToken);
                    
                await registrationAttemptRepository.SaveChangesAsync(
                    cancellationToken);
            }

            if (registrationAttempt.Status == RegistrationStatus.Completed)
            {
                if (registrationAttempt.UserId == null)
                {
                    throw new InvalidOperationException(
                        "Completed registration has no associated UserId.");
                }

                var existingUser = await userRepository.GetByIdAsync(
                    registrationAttempt.UserId.Value,
                    cancellationToken);

                if (existingUser == null)
                {
                    throw new InvalidOperationException(
                        "The user associated with this registration was not found.");
                }

                var verificationResult = passwordHasher.VerifyHashedPassword(
                    existingUser,
                    existingUser.PasswordHash,
                    request.Password);

                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    throw new UnauthorizedAccessException(
                        "Invalid registration credentials.");
                }

                return new RegisterEmployeeResponse
                {
                    UserId = existingUser.Id,
                    FullName = existingUser.FullName,
                    Email = existingUser.Email
                };
            }

            try
            {
                CreateUserResponse? user = null; ;

                if(registrationAttempt.Status == RegistrationStatus.Pending)
                {
                    user = await createUser.CreateUserAsync(
                    new CreateUserRequest
                    {
                        FullName = request.FullName,
                        Email = request.Email,
                        Password = request.Password
                    },
                    cancellationToken);

                    registrationAttempt.UserId = user.UserId;
                    registrationAttempt.Status = RegistrationStatus.UserCreated;

                    await registrationAttemptRepository.SaveChangesAsync(
                        cancellationToken);
                }else if(registrationAttempt.Status == RegistrationStatus.UserCreated)
                {
                    if (registrationAttempt.UserId == null)
                        throw new InvalidOperationException(
                            "Registration attempt has no associated user.");

                    var existingUser = await userRepository.GetByIdAsync(
                       registrationAttempt.UserId.Value,
                       cancellationToken);

                    if (existingUser == null)
                        throw new InvalidOperationException(
                            "Registered user was not found.");

                    var passwordResult = passwordHasher.VerifyHashedPassword(
                          existingUser,
                          existingUser.PasswordHash,
                          request.Password);

                    if (passwordResult == PasswordVerificationResult.Failed)
                        throw new UnauthorizedAccessException(
                            "Invalid registration credentials.");

                    user = new CreateUserResponse
                    {
                        UserId = existingUser.Id,
                        FullName = existingUser.FullName,
                        Email = existingUser.Email
                    };
                }
                if (user == null)
                    throw new InvalidOperationException(
                        "Employee registration did not produce a user.");

                registrationAttempt.Status = RegistrationStatus.Completed;
                registrationAttempt.CompletedAtUtc = DateTime.UtcNow;
                registrationAttempt.LastError = null;
                registrationAttempt.LastFailedAtUtc = null;

                await registrationAttemptRepository.SaveChangesAsync(
                    cancellationToken);

                return new RegisterEmployeeResponse
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email
                };

            }
            catch (Exception ex)
            {
                registrationAttempt.LastError = ex.Message;
                registrationAttempt.LastFailedAtUtc = DateTime.UtcNow;

                await registrationAttemptRepository.SaveChangesAsync(
                    cancellationToken);

                throw;
            }
        }
    }
}
