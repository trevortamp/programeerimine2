using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Short cut: tasu oma arve järelejäänud summa. Tagastab makse Id.
    public class PayInvoiceCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int InvoiceId { get; set; }
    }
}
