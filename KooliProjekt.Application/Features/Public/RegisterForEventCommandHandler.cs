using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterForEventCommandHandler : IRequestHandler<RegisterForEventCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public RegisterForEventCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(RegisterForEventCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var ev = await _dbContext.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken);
            if (ev == null)
            {
                return result.AddPropertyError("EventId", "Cannot find event with ID " + request.EventId);
            }

            // Toimunud või juba alanud üritusele registreeruda ei saa
            if (ev.StartDateTime <= DateTime.Now)
            {
                return result.AddError("Registration is closed: this event has already started");
            }

            var alreadyRegistered = await _dbContext.Registrations
                .AnyAsync(r => r.UserId == userId.Value && r.EventId == ev.Id, cancellationToken);
            if (alreadyRegistered)
            {
                return result.AddError("You are already registered for this event");
            }

            var registration = new Registration
            {
                UserId = userId.Value,
                EventId = ev.Id,
                RegistrationDate = DateTime.Now
            };
            _dbContext.Registrations.Add(registration);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Tasuta ürituse eest arvet ei koostata
            if (ev.Price > 0)
            {
                _dbContext.Invoices.Add(new Invoice
                {
                    RegistrationId = registration.Id,
                    InvoiceNumber = "ARVE-" + DateTime.Now.Year + "-" + registration.Id.ToString("D6"),
                    Amount = ev.Price
                });
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            result.Value = registration.Id;

            return result;
        }
    }
}
