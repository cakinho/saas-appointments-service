using CoreService.CrossCutting.Paginations;

namespace CoreService.CrossCutting.Services;

public interface IPaginationService
{
    Task<PaginatedResult<T>> PaginateAsync<T>(IQueryable<T> query, PaginationFilter filter, CancellationToken cancellationToken);
}
