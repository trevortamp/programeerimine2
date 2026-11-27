using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class UpcomingEventsQueryHandler : IRequestHandler<UpcomingEventsQuery, OperationResult<PagedResult<PublicEventListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpcomingEventsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicEventListItemDto>>> Handle(UpcomingEventsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicEventListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var now = DateTime.Now;

            result.Value = await _dbContext.Events
                .AsNoTracking()
                .Where(e => e.StartDateTime > now)
                .OrderBy(e => e.StartDateTime).ThenBy(e => e.Id)
                .Select(e => new PublicEventListItemDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    StartDateTime = e.StartDateTime,
                    EndDateTime = e.EndDateTime,
                    Price = e.Price,
                    IsRegistered = e.Registrations.Any(r => r.UserId == userId.Value)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
