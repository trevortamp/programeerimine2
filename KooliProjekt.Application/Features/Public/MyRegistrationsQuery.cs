using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Minu registreerumised (nii tulevased kui ka ajalugu)
    public class MyRegistrationsQuery : IRequest<OperationResult<PagedResult<MyRegistrationListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
