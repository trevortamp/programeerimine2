using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Uue kasutaja registreerimine (avalik, ei vaja sisselogimist). Uus kasutaja ei ole kunagi admin.
    public class RegisterUserCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
