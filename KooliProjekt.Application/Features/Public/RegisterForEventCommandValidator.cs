using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterForEventCommandValidator : AbstractValidator<RegisterForEventCommand>
    {
        public RegisterForEventCommandValidator()
        {
            RuleFor(x => x.EventId).GreaterThan(0);
        }
    }
}
