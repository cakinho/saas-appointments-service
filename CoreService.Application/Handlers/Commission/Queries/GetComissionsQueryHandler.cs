using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces.Commission;
using CoreService.Application.Queries.Commission.DTOS;
using CoreService.Application.Queries.Commission.Requests;
using CoreService.CrossCutting.Paginations;
using CoreService.CrossCutting.Services;
using MediatR;

namespace CoreService.Application.Handlers.Commission.Queries;

public class GetComissionsQueryHandler : IRequestHandler<GetComissionsQuery, PaginatedResult<CommissionsDto>>
{
    private readonly ICommissionQueryService _commissionQueryService;
    private readonly IPaginationService _paginationService;
    private readonly IUserContextService _userContext;

    public GetComissionsQueryHandler(
        ICommissionQueryService commissionQueryService,
        IUserContextService userContext, IPaginationService paginationService)
    {
        _commissionQueryService = commissionQueryService;
        _userContext = userContext;
        _paginationService = paginationService;
    }

    public async Task<PaginatedResult<CommissionsDto>> Handle(GetComissionsQuery request, CancellationToken cancellationToken)
    {
        var query = _userContext.IsAdmin
            ? _commissionQueryService.GetAllCommissions(cancellationToken)
            : _commissionQueryService.GetAllCommissionsByBarber(_userContext.BarbeiroId, cancellationToken);

        var dtoQuery = query
            .Select(c => new CommissionsDto
            {
                Id = c.Id,
                OrderId = c.OrderId,
                BarberId = c.UserId,
                TotalValue = c.TotalValue,
                CreatedAt = c.CreatedAt
            });

        return await _paginationService.PaginateAsync(dtoQuery, request.Pagination, cancellationToken);
    }
}