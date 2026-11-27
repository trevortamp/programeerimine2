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
    public class CancelMyRegistrationCommandHandler : IRequestHandler<CancelMyRegistrationCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public CancelMyRegistrationCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(CancelMyRegistrationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            // Teise kasutaja registreeringut ei leita => 404
            var registration = await _dbContext.Registrations
                .Include(r => r.Event)
                .Include(r => r.Invoices).ThenInclude(i => i.Payments)
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.UserId == userId.Value, cancellationToken);
            if (registration == null)
            {
                return result;
            }

            if (registration.Event.StartDateTime <= DateTime.Now)
            {
                return result.AddError("This event has already started, registration can no longer be cancelled");
            }

            var hasPaidPayments = registration.Invoices
                .SelectMany(i => i.Payments)
                .Any(p => p.Status == PaymentStatus.Paid);
            if (hasPaidPayments)
            {
                return result.AddError("This registration has already been paid for and cannot be cancelled here. Please contact the organizer for a refund");
            }

            result.Value = registration.Id;

            // Arved ja maksed kustutatakse koos registreeringuga (kaskaadkustutus)
            _dbContext.Registrations.Remove(registration);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
