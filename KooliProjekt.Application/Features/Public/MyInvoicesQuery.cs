using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Minu arved
    public class MyInvoicesQuery : IRequest<OperationResult<PagedResult<InvoiceListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
