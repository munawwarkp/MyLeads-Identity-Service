using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.Users.Commands;

namespace MyLeads.Identity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly CreateUser _createUser;
        public UserController(CreateUser createUser)
        {
            _createUser = createUser;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _createUser.CreateUserAsync(
                request,
                cancellationToken);

            return StatusCode(
             StatusCodes.Status201Created,
             result);
        }
    }
}
