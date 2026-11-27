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
    public class MyRegistrationsQueryHandler : IRequestHandler<MyRegistrationsQuery, OperationResult<PagedResult<MyRegistrationListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyRegistrationsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<MyRegistrationListItemDto>>> Handle(MyRegistrationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MyRegistrationListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var now = DateTime.Now;

            result.Value = await _dbContext.Registrations
                .AsNoTracking()
                .Where(r => r.UserId == userId.Value)
                .OrderByDescending(r => r.Event.StartDateTime).ThenByDescending(r => r.Id)
                .Select(r => new MyRegistrationListItemDto
                {
                    Id = r.Id,
                    EventId = r.EventId,
                    EventName = r.Event.Name,
                    EventStartDateTime = r.Event.StartDateTime,
                    EventPrice = r.Event.Price,
                    RegistrationDate = r.RegistrationDate,
                    IsUpcoming = r.Event.StartDateTime > now,
                    InvoiceId = r.Invoices.OrderBy(i => i.Id).Select(i => (int?)i.Id).FirstOrDefault(),
                    InvoiceNumber = r.Invoices.OrderBy(i => i.Id).Select(i => i.InvoiceNumber).FirstOrDefault(),
                    IsPaid = r.Invoices.Any() &&
                             r.Invoices.All(i => i.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount) >= i.Amount)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
