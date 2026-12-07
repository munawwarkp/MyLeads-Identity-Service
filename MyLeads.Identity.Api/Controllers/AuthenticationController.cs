using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.Authentication.Commands;

namespace MyLeads.Identity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(
        Signin signin,
        SelectCompany selectCompany) : ControllerBase
    {
        [HttpPost("signin")]
        public async Task<IActionResult> Signin(
            SigninRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var response = await signin.ExecuteAsync(
                  request,
                  cancellationToken);

                return Ok(response);
            }
            catch(UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
            
        }

        [HttpPost("select-company")]
        [Authorize(Policy = "AuthenticationToken")]
        public async Task<IActionResult> SelectCompany(
            SelectCompanyRequest request,
            CancellationToken cancellationToken)
        {
            var response = await selectCompany.ExecuteAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
    }
}
