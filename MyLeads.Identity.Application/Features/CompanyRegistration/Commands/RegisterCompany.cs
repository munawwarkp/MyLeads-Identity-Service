using Microsoft.AspNetCore.Identity;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.MembershipsCompany.Commands;
using MyLeads.Identity.Application.Features.Users.Commands;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Application.Features.CompanyRegistration.Commands
{
    public class RegisterCompany(
        CreateUser createUser,
        ITenantServiceClient tenantServiceClient,
        IDefaultRoleInitializer defaultRoleInitializer,
        IUserRepository userRepository,
        CreateOwnerMembership createOwnerMembership,
        IPasswordHasher<User> passwordHasher,
        IRegistrationAttemptRepository registrationAttemptRepository
        )
    {
        public async Task<RegisterCompanyResponse> ExecuteAsync(
            RegisterCompanyRequest request,
            CancellationToken cancellationToken)
        {
            // Check whether this registration was already started
            var registrationAttempt = await registrationAttemptRepository.GetByIdempotencyKeyAsync(
                request.IdempotencyKey,
                cancellationToken);

            if(registrationAttempt == null)
            {
                // Create a new registration attempt
                registrationAttempt = new RegistrationAttempt
                {
                    Id = Guid.NewGuid(),
                    IdempotencyKey = request.IdempotencyKey,
                    Email = request.Email.Trim(),
                    Status = RegistrationStatus.Pending,
                    CompanyName = request.CompanyName.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    Type = RegistrationType.Company
                };

                await registrationAttemptRepository.AddAsync(
                  registrationAttempt,
                  cancellationToken);

                await registrationAttemptRepository.SaveChangesAsync(
                    cancellationToken);
            }
            else
            {
                if (registrationAttempt.Type != RegistrationType.Company)
                {
                    throw new InvalidOperationException(
                        "This idempotency key belongs to a different registration type.");
                }

                // Ensure the idempotency key belongs to the same email
                if (!string.Equals(
                    registrationAttempt.Email,
                    request.Email.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "This idempotency key is already used for another registration.");
                }

                if (!string.Equals(
                    registrationAttempt.CompanyName,
                    request.CompanyName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "This idempotency key is already used with a different company name.");
                }
            }

            if (registrationAttempt.Status == RegistrationStatus.Completed)
            {
                throw new InvalidOperationException(
                    "This registration has already been completed.");
            }

            try
            {
                CreateUserResponse user;

                if (registrationAttempt.Status == RegistrationStatus.Pending)
                {
                    //create user in identity service
                     user = await createUser.CreateUserAsync(
                        new CreateUserRequest
                        {
                            FullName = request.FullName,
                            Email = request.Email,
                            Password = request.Password
                        }, cancellationToken);

                    // Update registration attempt after user creation
                    registrationAttempt!.UserId = user.UserId;
                    registrationAttempt.Status = RegistrationStatus.UserCreated;


                    await registrationAttemptRepository.SaveChangesAsync(
                        cancellationToken);

                    //throw new Exception("Simulated failure after user creation.");

                }
                else
                {
                    // Retrieve the existing user from Identity DB
                    if (registrationAttempt.UserId == null)
                    {
                        throw new InvalidOperationException(
                            "Registration attempt has no associated UserId.");
                    }

                    var existingUser = await userRepository.GetByIdAsync(
                      registrationAttempt.UserId.Value,
                      cancellationToken);

                    if (existingUser == null)
                    {
                        throw new InvalidOperationException(
                            "The user associated with this registration attempt was not found.");
                    }

                    // Verify that the retry uses the original user's credentials
                    var verifyPw = passwordHasher.VerifyHashedPassword(existingUser, existingUser.PasswordHash, request.Password);
                    if (verifyPw == PasswordVerificationResult.Failed)
                    {
                        throw new UnauthorizedAccessException(
                            "Invalid registration credentials.");
                    }

                    user = new CreateUserResponse
                    {
                        UserId = existingUser.Id,
                        FullName = existingUser.FullName,
                        Email = existingUser.Email
                    };

                }

                TenantCompanyResponse company;
                if(registrationAttempt.Status == RegistrationStatus.UserCreated)
                {
                    //create company in tenant service
                    company = await tenantServiceClient.CreateCompanyAsync(
                       new TenantCompanyRequest
                       {
                           IdempotencyKey = request.IdempotencyKey,

                           Name = request.CompanyName,
                           Email = request.CompanyEmail,
                           PhoneNumber = request.CompanyPhoneNumber,
                           Address = request.CompanyAddress,
                           Currency = request.Currency
                       }, cancellationToken);

                    // Update registration attempt after company creation
                    registrationAttempt.CompanyId = company.CompanyId;
                    registrationAttempt.Status = RegistrationStatus.CompanyCreated;

                    await registrationAttemptRepository.SaveChangesAsync(
                        cancellationToken);
                }
                else
                {
                    if(registrationAttempt.CompanyId == null)
                    {
                        throw new InvalidOperationException(
                            "Registration attempt has no associated CompanyId.");
                    }

                    company = await tenantServiceClient.GetCompanyByIdAsync(
                               registrationAttempt.CompanyId.Value,
                               cancellationToken)
                               ?? throw new InvalidOperationException(
                                   "The company associated with this registration attempt was not found.");
                }

               
                //create owner and user roles 
                //and assig their permissions
                if(registrationAttempt.Status == RegistrationStatus.CompanyCreated)
                {
                    await defaultRoleInitializer.InitializeAsync(
                    company.CompanyId,
                    cancellationToken);

                    // Update registration attempt after role initialization
                    registrationAttempt.Status = RegistrationStatus.RolesInitialized;

                    await registrationAttemptRepository.SaveChangesAsync(
                        cancellationToken);
                }

                
                if(registrationAttempt.Status == RegistrationStatus.RolesInitialized)
                {
                    await createOwnerMembership.CreateOwnerMembershipAsync(
                   company.CompanyId,
                   user.UserId,
                   cancellationToken);

                    // Update registration attempt after membership creation
                    registrationAttempt.Status = RegistrationStatus.MembershipCreated;

                    await registrationAttemptRepository.SaveChangesAsync(
                        cancellationToken);

                }

                // Clear previous failure details
                registrationAttempt.LastError = null;
                registrationAttempt.LastFailedAtUtc = null;

                //throw new Exception("Simulated failure after membership creation.");

                // Mark registration as completed
                registrationAttempt.Status = RegistrationStatus.Completed;
                registrationAttempt.CompletedAtUtc = DateTime.UtcNow;

                await registrationAttemptRepository.SaveChangesAsync(
                    cancellationToken);

                //return registration response
                return new RegisterCompanyResponse
                {
                    UserId = user.UserId,
                    CompanyId = company.CompanyId,
                    FullName = user.FullName,
                    Email = user.Email,
                    CompanyName = company.Name
                };
            }
            catch(Exception ex)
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
