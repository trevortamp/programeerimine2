using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Kasutaja muudab enda profiili andmeid (parooli ja admin-õigust siit muuta ei saa)
    public class UpdateMyProfileCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
    }
}
