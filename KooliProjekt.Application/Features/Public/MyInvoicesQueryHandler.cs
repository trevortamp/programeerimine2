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
    public class MyInvoicesQueryHandler : IRequestHandler<MyInvoicesQuery, OperationResult<PagedResult<InvoiceListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyInvoicesQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<InvoiceListItemDto>>> Handle(MyInvoicesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<InvoiceListItemDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            result.Value = await _dbContext.Invoices
                .AsNoTracking()
                .Where(i => i.Registration.UserId == userId.Value)
                .OrderByDescending(i => i.Id)
                .Select(i => new InvoiceListItemDto
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    Amount = i.Amount,
                    UserFullName = i.Registration.User.FirstName + " " + i.Registration.User.LastName,
                    EventName = i.Registration.Event.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
