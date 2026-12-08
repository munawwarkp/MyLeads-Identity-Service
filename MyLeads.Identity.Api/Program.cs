using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyLeads.Identity.Api.BackgroundServices;
using MyLeads.Identity.Application.Features.Authentication.Commands;
using MyLeads.Identity.Application.Features.CompanyRegistration.Commands;
using MyLeads.Identity.Application.Features.EmployeeRegistration.Commands;
using MyLeads.Identity.Application.Features.Invitation.Commands;
using MyLeads.Identity.Application.Features.MembershipsCompany.Commands;
using MyLeads.Identity.Application.Features.Outbox.Commands;
using MyLeads.Identity.Application.Features.Users.Commands;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using MyLeads.Identity.Infrastructure.Email;
using MyLeads.Identity.Infrastructure.Jwt;
using MyLeads.Identity.Infrastructure.Messaging;
using MyLeads.Identity.Infrastructure.Persistence;
using MyLeads.Identity.Infrastructure.Persistence.Seeders;
using MyLeads.Identity.Infrastructure.Repositories;
using MyLeads.Identity.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//read service name from configuration
var serviceName = builder.Configuration.GetSection("Service:Name").Value;

builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();


builder.Services.AddScoped<CreateUser>();
builder.Services.AddScoped<RegisterCompany>();
builder.Services.AddScoped<CreateOwnerMembership>();
builder.Services.AddScoped<CreateInvitation>();


builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IDefaultRoleInitializer, DefaultRoleInitializer>();
builder.Services.AddScoped<IRegistrationAttemptRepository, RegistrationAttemptRepository>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();

builder.Services.Configure<RabbitMQOption>(
    builder.Configuration.GetSection("RabbitMQ"));
builder.Services.AddSingleton<RabbitMQConnectionFactory>();
builder.Services.AddScoped<IEventPublisher, RabbitMQEventPublisher>();
builder.Services.AddHostedService<EmployeeInvitedConsumer>();


builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();


builder.Services.AddScoped<AcceptInvitation>();
builder.Services.AddScoped<RegisterEmployee>();
builder.Services.AddScoped<RevokeInvitation>();

builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<MarkOutboxMessageAsProcessed>();
builder.Services.AddScoped<ProcessOutboxMessages>();

builder.Services.AddHostedService<OutboxBackgroundService>();

builder.Services.AddScoped<IInboxRepository, InboxRepository>();

builder.Services.AddScoped<Signin>();
builder.Services.AddScoped<SelectCompany>();
builder.Services.Configure<JwtOption>(
    builder.Configuration.GetSection(JwtOption.SectionName));
builder.Services.AddScoped<ITokenService, JwtTokenService>();

var jwtSettings = builder.Configuration
    .GetSection(JwtOption.SectionName)
    .Get<JwtOption>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtSettings.SecretKey)),

            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AuthenticationToken", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("TokenType", "Authentication");
        });

        options.AddPolicy("CompanyAccess", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("TokenType", "CompanyAccess");
            policy.RequireClaim("CompanyId");
            policy.RequireClaim("RoleId");
        });
    });


builder.Services.AddHttpClient<ITenantServiceClient, TenantServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri("https://localhost:7228");
    });

builder.Services.AddControllers();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await PermissionSeeder.SeedAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Service = serviceName,
        Status = "Healthy"
    });
});

app.Run();

