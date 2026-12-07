using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Features.Invitation.Commands;

namespace MyLeads.Identity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvitationController(
        CreateInvitation createInvitation,
        AcceptInvitation acceptInvitation,
        RevokeInvitation revokeInvitation) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = "CompanyAccess")]
        public async Task<IActionResult> CreateInvitation(
           CreateInvitationRequest request,
           CancellationToken cancellationToken)
        {
            try
            {
                var result = await createInvitation.ExecuteAsync(
               request,
               cancellationToken);

                return Ok(result);
            }
            catch(UnauthorizedAccessException ex)
            {
                return StatusCode(
                  StatusCodes.Status403Forbidden,
                  new { message = ex.Message }
                );
            }
           
        }

        [Authorize(Policy = "AuthenticationToken")]
        [HttpPost("accept")]
        public async Task<IActionResult> AcceptInvitation(
            AcceptInvitationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await acceptInvitation.ExecuteAsync(
                request,
                cancellationToken);

            return Ok(result);
        }

        [HttpPost("{invitationId:guid}/revoke")]
        public async Task<IActionResult> RevokeInvitation(
            Guid invitationId,
            CancellationToken cancellationToken
        )
        {
            try
            {
                await revokeInvitation.ExecuteAsync(
                   invitationId,
                   cancellationToken);

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });

            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
           
        }
    }
}   
