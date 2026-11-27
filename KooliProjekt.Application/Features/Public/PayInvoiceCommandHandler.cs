using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public PayInvoiceCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(PayInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            // Teise kasutaja arvet ei leita => 404
            var invoice = await _dbContext.Invoices
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.Registration.UserId == userId.Value, cancellationToken);
            if (invoice == null)
            {
                return result;
            }

            var paid = invoice.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount);
            var outstanding = invoice.Amount - paid;
            if (outstanding <= 0)
            {
                return result.AddError("This invoice has already been paid");
            }

            // Kui arvel on ootel makse, siis kinnitame selle; muidu loome uue
            var payment = invoice.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Pending);
            if (payment == null)
            {
                payment = new Payment { InvoiceId = invoice.Id };
                _dbContext.Payments.Add(payment);
            }

            payment.Amount = outstanding;
            payment.PaymentDate = DateTime.Now;
            payment.Status = PaymentStatus.Paid;

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = payment.Id;

            return result;
        }
    }
}
