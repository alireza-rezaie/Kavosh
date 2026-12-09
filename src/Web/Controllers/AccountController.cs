using Application.Dtos.Account;
using Application.Features.Account.Commands.AccountUser;
using Application.Features.Account.Commands.LoginUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers;

[AllowAnonymous]
public class AccountController : BaseApiController
{
    [HttpPost("Register")]
    public async Task<ActionResult<UserDto>> Register(
        [FromBody] RegisterCommand request,
        CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(request, cancellationToken));
    }

    [HttpPost("Login")]
    public async Task<ActionResult<UserDto>> Login(
        [FromBody] LoginCommand request,
        CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(request, cancellationToken));
    }
}
