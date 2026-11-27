using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class EventDetailsQueryHandler : IRequestHandler<EventDetailsQuery, OperationResult<EventDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public EventDetailsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<EventDto>> Handle(EventDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<EventDto>();

            result.Value = await _dbContext.Events
                .AsNoTracking()
                .Where(e => e.Id == request.Id)
                .Select(e => new EventDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    StartDateTime = e.StartDateTime,
                    EndDateTime = e.EndDateTime,
                    Description = e.Description,
                    Price = e.Price
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
