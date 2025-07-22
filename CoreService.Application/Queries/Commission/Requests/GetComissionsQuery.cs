using CoreService.Application.Queries.Commission.DTOS;
using CoreService.CrossCutting.Paginations;
using MediatR;

namespace CoreService.Application.Queries.Commission.Requests;

public record GetComissionsQuery(PaginationFilter Pagination) : IRequest<PaginatedResult<CommissionsDto>>;