using Microsoft.AspNetCore.Http;
using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Services
{
    public class CurrentUserContext(
        IHttpContextAccessor httpContextAccessor) : ICurrentUserContext
    {
        //public Guid UserId =>
        //   Guid.Parse("49D358B9-8C79-4E6B-BA11-ABEE239A15EE");

        //public Guid CompanyId =>
        //  Guid.Parse("E1325268-636F-44C3-87DF-438D6C540534");
        public Guid UserId
        {
            get
            {
                var userId = httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier);

                return Guid.TryParse(userId, out var id)
                   ? id
                   : throw new UnauthorizedAccessException("User ID claim is missing.");
            }
        }

        public Guid CompanyId
        {
            get
            {
                var companyId = httpContextAccessor.HttpContext?
                    .User.FindFirstValue("CompanyId");

                return Guid.TryParse(companyId, out var id)
                    ? id
                    : throw new UnauthorizedAccessException("Company ID claim is missing.");
            }
        }
    }
}
