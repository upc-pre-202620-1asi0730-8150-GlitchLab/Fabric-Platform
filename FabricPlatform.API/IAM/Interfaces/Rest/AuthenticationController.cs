using System.Net.Mime;
using FabricPlatform.API.IAM.Application.Internal.CommandServices;
using FabricPlatform.API.IAM.Interfaces.Rest.Resources;
using FabricPlatform.API.IAM.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FabricPlatform.API.IAM.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class AuthenticationController(UserCommandService userCommandService) : ControllerBase
{
    [HttpPost("sign-in")]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn([FromBody] SignInResource resource)
    {
        try
        {
            var command = SignInCommandFromResourceAssembler.ToCommandFromResource(resource);
            var (user, token) = await userCommandService.Handle(command);
            var authenticatedResource = AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(user, token);
            return Ok(authenticatedResource);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("sign-up")]
    [AllowAnonymous]
    public async Task<IActionResult> SignUp([FromBody] SignUpResource resource)
    {
        try
        {
            var command = SignUpCommandFromResourceAssembler.ToCommandFromResource(resource);
            await userCommandService.Handle(command);
            return StatusCode(StatusCodes.Status201Created, new { message = "User created successfully" });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}