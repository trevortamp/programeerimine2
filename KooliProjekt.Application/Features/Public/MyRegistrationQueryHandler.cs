using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyRegistrationQueryHandler : IRequestHandler<MyRegistrationQuery, OperationResult<RegistrationDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyRegistrationQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<RegistrationDto>> Handle(MyRegistrationQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<RegistrationDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            result.Value = await _dbContext.Registrations
                .AsNoTracking()
                .Where(r => r.Id == request.Id && r.UserId == userId.Value)
                .Select(r => new RegistrationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    UserFullName = r.User.FirstName + " " + r.User.LastName,
                    EventId = r.EventId,
                    EventName = r.Event.Name,
                    EventStartDateTime = r.Event.StartDateTime,
                    EventPrice = r.Event.Price,
                    RegistrationDate = r.RegistrationDate
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
