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
    public class MyInvoiceQueryHandler : IRequestHandler<MyInvoiceQuery, OperationResult<InvoiceDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyInvoiceQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<InvoiceDto>> Handle(MyInvoiceQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<InvoiceDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            result.Value = await _dbContext.Invoices
                .AsNoTracking()
                .Where(i => i.Id == request.Id && i.Registration.UserId == userId.Value)
                .Select(i => new InvoiceDto
                {
                    Id = i.Id,
                    RegistrationId = i.RegistrationId,
                    InvoiceNumber = i.InvoiceNumber,
                    Amount = i.Amount,
                    UserFullName = i.Registration.User.FirstName + " " + i.Registration.User.LastName,
                    EventName = i.Registration.Event.Name,
                    PaidAmount = i.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount),
                    Payments = i.Payments.OrderBy(p => p.PaymentDate).Select(p => new PaymentSummaryDto
                    {
                        Id = p.Id,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate,
                        Status = p.Status
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
