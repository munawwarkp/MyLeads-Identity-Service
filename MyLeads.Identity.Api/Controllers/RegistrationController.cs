using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.CompanyRegistration.Commands;

namespace MyLeads.Identity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController(RegisterCompany registerCompany) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> RegisterCompany(
            RegisterCompanyRequest request,
            CancellationToken cancellationToken)
        {
            var result = await registerCompany.ExecuteAsync(
                request,
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}
