using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.EmployeeRegistration.Commands;

namespace MyLeads.Identity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeRegistrationController(
        RegisterEmployee registerEmployee) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Register(
        RegisterEmployeeRequest request,
        CancellationToken cancellationToken)
        {
            var response = await registerEmployee.ExecuteAsync(
                request,
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
