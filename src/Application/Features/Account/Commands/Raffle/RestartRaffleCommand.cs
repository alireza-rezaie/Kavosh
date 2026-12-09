using Application.Contracts;
using Domain.Entities.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Account.Commands.Raffle;

public sealed class RestartRaffleCommand : IRequest
{
}

public sealed class RestartRaffleCommandHandler : IRequestHandler<RestartRaffleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public RestartRaffleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(RestartRaffleCommand request, CancellationToken cancellationToken)
    {
        // Keep the audit/history rows. They are ignored by normal raffle queries
        // after a restart, so former winners can participate in the next draw.
        await _unitOfWork.dbContext.Set<RaffleWinner>()
            .IgnoreQueryFilters()
            .Where(winner => !winner.Deleted)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(winner => winner.Deleted, true),
                cancellationToken);
        return Unit.Value;
    }
}
