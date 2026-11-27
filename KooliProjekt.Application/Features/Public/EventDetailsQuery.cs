using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Ühe ürituse üksikasjad (avalik info)
    public class EventDetailsQuery : IRequest<OperationResult<EventDto>>
    {
        public int Id { get; set; }
    }
}
