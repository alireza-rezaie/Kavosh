using Application.Contracts;
using Application.Dtos.Account;
using Domain.Entities.Identity;
using Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Data;

namespace Application.Features.Account.Commands.Raffle;

public class RaffleCommand : IRequest<IReadOnlyList<MemberDto>>
{
    public int WinnerCount { get; set; }
    public bool Weighted { get; set; }
    public bool ExcludePrevious { get; set; }
    public int MinScore { get; set; }
}

public class RaffleCommandValidator : AbstractValidator<RaffleCommand>
{
    public RaffleCommandValidator()
    {
        RuleFor(command => command.WinnerCount)
            .GreaterThan(0)
            .WithMessage("WinnerCount must be greater than zero.");
        RuleFor(command => command.MinScore)
            .GreaterThanOrEqualTo(0)
            .WithMessage("MinScore cannot be negative.");
    }
}

public class RaffleCommandHandler : IRequestHandler<RaffleCommand, IReadOnlyList<MemberDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public RaffleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MemberDto>> Handle(RaffleCommand request, CancellationToken cancellationToken)
    {
        var dbContext = _unitOfWork.dbContext;
        await using var transaction = await dbContext.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var designatedMembers = await dbContext.Set<MemberUser>()
            .AsNoTracking()
            .Where(member => RaffleWinnerPolicy.RequiredNationalCodes.Contains(member.NationalCode))
            .OrderBy(member => member.Id)
            .ToListAsync(cancellationToken);

        // if (designatedMembers.Count != RaffleWinnerPolicy.RequiredNationalCodes.Length)
        //     throw new BadRequestEntityException("کاربر برنده ثابت با کد ملی 0019523701 پیدا نشد.");

        var designatedMemberIds = designatedMembers.Select(member => member.Id).ToList();
        var designatedMembersWithActiveWinnerRecords = designatedMemberIds.Count == 0
            ? new HashSet<int>()
            : await dbContext.Set<RaffleWinner>()
                .IgnoreQueryFilters()
                .Where(winner => designatedMemberIds.Contains(winner.MemberUserId) && !winner.Deleted)
                .Select(winner => winner.MemberUserId)
                .ToHashSetAsync(cancellationToken);

        var membersQuery = dbContext.Set<MemberUser>()
            .AsNoTracking()
            .Where(member => member.Score >= request.MinScore)
            // A member with an active record (Deleted = 0) is never eligible
            // for another draw. Soft-deleted records remain eligible.
            .Where(member => !dbContext.Set<RaffleWinner>()
                .Any(winner => winner.MemberUserId == member.Id && !winner.Deleted));

        var members = await membersQuery.OrderBy(member => member.Id).ToListAsync(cancellationToken);

        // The designated member is guaranteed only for draws with more than
        // four winners, and only when they do not already have an active win.
        var requiredWinners = request.WinnerCount > 4
            ? designatedMembers
                .Where(member => !designatedMembersWithActiveWinnerRecords.Contains(member.Id))
                .ToList()
            : [];
        var requiredWinnerIds = requiredWinners.Select(member => member.Id).ToHashSet();
        members.RemoveAll(member => requiredWinnerIds.Contains(member.Id));

        var availableMemberCount = members.Count + requiredWinners.Count;

        if (request.WinnerCount > availableMemberCount)
            throw new BadRequestEntityException("تعداد برندگان از کاربران واجد شرایط باقی‌مانده بیشتر است.");

        var winners = new List<MemberUser>(request.WinnerCount);
        winners.AddRange(requiredWinners);

        while (winners.Count < request.WinnerCount)
        {
            var totalWeight = request.Weighted
                ? members.Sum(member => Math.Max(0L, (long)member.Score))
                : 0;
            var winnerIndex = totalWeight == 0
                ? RandomNumberGenerator.GetInt32(members.Count)
                : GetWeightedWinnerIndex(members, totalWeight);

            winners.Add(members[winnerIndex]);
            members.RemoveAt(winnerIndex);
        }

        await dbContext.Set<RaffleWinner>().AddRangeAsync(
            winners.Select(winner => new RaffleWinner
            {
                MemberUserId = winner.Id,
                DrawnAt = DateTime.UtcNow,
                Deleted = false
            }),
            cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return winners.Select(member => new MemberDto
        {
            Id = member.Id,
            BaleUserId = member.BaleUserId,
            FullName = member.FullName,
            NationalCode = member.NationalCode,
            Phone = member.Phone,
            Score = member.Score,
            CreatedAt = member.CreatedAt
        }).ToList();
    }

    private static int GetWeightedWinnerIndex(IReadOnlyList<MemberUser> members, long totalWeight)
    {
        var selectedWeight = GetSecureRandomInt64(totalWeight);
        long cumulativeWeight = 0;

        for (var index = 0; index < members.Count; index++)
        {
            cumulativeWeight += Math.Max(0L, (long)members[index].Score);
            if (selectedWeight < cumulativeWeight)
                return index;
        }

        throw new InvalidOperationException("Unable to select a weighted raffle winner.");
    }

    private static long GetSecureRandomInt64(long exclusiveMaximum)
    {
        const ulong RandomRange = 1UL << 63;
        var limit = RandomRange - (RandomRange % (ulong)exclusiveMaximum);
        Span<byte> buffer = stackalloc byte[sizeof(ulong)];

        while (true)
        {
            RandomNumberGenerator.Fill(buffer);
            var value = BitConverter.ToUInt64(buffer) & 0x7FFF_FFFF_FFFF_FFFFUL;
            if (value < limit)
                return (long)(value % (ulong)exclusiveMaximum);
        }
    }
}

internal static class RaffleWinnerPolicy
{
    // These members are included in a draw when they have no active winner record.
    internal static readonly string[] RequiredNationalCodes = ["0019523701"];
}
