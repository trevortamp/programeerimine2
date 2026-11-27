using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Registreeru üritusele. Tasulise ürituse puhul luuakse registreerumisega automaatselt ka arve.
    // Tagastab registreeringu Id.
    public class RegisterForEventCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int EventId { get; set; }
    }
}
