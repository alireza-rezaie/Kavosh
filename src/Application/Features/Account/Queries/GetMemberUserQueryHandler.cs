using Application.Contracts;
using Application.Dtos.Account;
using Domain.Entities.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Account.Queries
{

    public class GetMemberUserQuery : IRequest<IEnumerable<MemberDto>>
    {

    }
    public class GetMemberUserQueryHandler : IRequestHandler<GetMemberUserQuery, IEnumerable<MemberDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetMemberUserQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<MemberDto>> Handle(GetMemberUserQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.dbContext.Set<MemberUser>()
                .AsNoTracking()
                .OrderByDescending(member => member.Score)
                .ThenBy(member => member.Id)
                .Select(member => new MemberDto
                {
                    Id = member.Id,
                    BaleUserId = member.BaleUserId,
                    FullName = member.FullName,
                    NationalCode = member.NationalCode,
                    Phone = member.Phone,
                    Score = member.Score,
                    CreatedAt = member.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }
    }
}
