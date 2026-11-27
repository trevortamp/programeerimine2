using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class PayInvoiceCommandValidator : AbstractValidator<PayInvoiceCommand>
    {
        public PayInvoiceCommandValidator()
        {
            RuleFor(x => x.InvoiceId).GreaterThan(0);
        }
    }
}
