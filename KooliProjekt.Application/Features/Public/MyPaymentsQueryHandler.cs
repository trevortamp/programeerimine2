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
    public class MyPaymentsQueryHandler : IRequestHandler<MyPaymentsQuery, OperationResult<PagedResult<PaymentListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPaymentsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PaymentListItemDto>>> Handle(MyPaymentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PaymentListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            result.Value = await _dbContext.Payments
                .AsNoTracking()
                .Where(p => p.Invoice.Registration.UserId == userId.Value)
                .OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.Id)
                .Select(p => new PaymentListItemDto
                {
                    Id = p.Id,
                    InvoiceNumber = p.Invoice.InvoiceNumber,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    Status = p.Status
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
