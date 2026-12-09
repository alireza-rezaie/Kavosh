using Application.Dtos.Account;
using Application.Features.Account.Commands.AccountUser;
using Application.Features.Account.Commands.CreateAddress;
using Application.Features.Account.Commands.LoginUser;
using Application.Features.Account.Commands.Raffle;
using Application.Features.Account.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers
{
    [Authorize]
    public class AccountController : BaseApiController
    {
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login([FromBody] LoginCommand request,CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(request,cancellationToken));
        }

        //[AllowAnonymous]
        //[HttpPost("Register")]
        //public async Task<ActionResult<UserDto>> Register([FromBody] RegisterCommand request,
        //CancellationToken cancellationToken)
        //{
        //    return Ok(await Mediator.Send(request, cancellationToken));
        //}
        [HttpPost("CreateAddress")]
        public async Task<ActionResult<AddressDto>> CreateAddress([FromBody] CreateAddressCommand request,CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(request, cancellationToken));
        }

        [HttpGet("GetAddress")]
        public async Task<ActionResult<IEnumerable<AddressDto>>> GetAddress(CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(new GetAddressesQuery(), cancellationToken));
        }

        [HttpGet("GetMember")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetMember(CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(new GetMemberUserQuery(), cancellationToken));
        }

        // Public DTO consumed by the Lucky Draw frontend.
        [HttpGet("/api/users")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetUsers(CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(new GetMemberUserQuery(), cancellationToken));
        }

        [HttpPost("Raffle")]
        public async Task<ActionResult<IReadOnlyList<MemberDto>>> Raffle(
            [FromBody] RaffleCommand request,
            CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(request, cancellationToken));
        }

        // Frontend-friendly alias. The old /api/Account/Raffle route remains available.
        [HttpPost("/api/raffles")]
        public async Task<ActionResult<IReadOnlyList<MemberDto>>> DrawRaffle(
            [FromBody] RaffleCommand request,
            CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(request, cancellationToken));
        }

        /// <summary>
        /// Marks current winner records as deleted without removing their history,
        /// so former winners are eligible for the next raffle.
        /// </summary>
        [HttpPost("/api/raffles/restart")]
        public async Task<IActionResult> RestartRaffle(CancellationToken cancellationToken)
        {
            await Mediator.Send(new RestartRaffleCommand(), cancellationToken);
            return NoContent();
        }
    }
}
