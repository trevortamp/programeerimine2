using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Tühista oma registreerumine (kuni ürituse alguseni ja kui selle eest pole veel tasutud)
    public class CancelMyRegistrationCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int Id { get; set; }
    }
}
