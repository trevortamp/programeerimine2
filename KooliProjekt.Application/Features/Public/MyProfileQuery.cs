using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja enda profiil
    public class MyProfileQuery : IRequest<OperationResult<MyProfileDto>>
    {
    }
}
