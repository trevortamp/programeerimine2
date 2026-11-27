using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyRegistrationQuery : IRequest<OperationResult<RegistrationDto>>
    {
        public int Id { get; set; }
    }
}
