using CoreService.CrossCutting.Paginations;
using Microsoft.EntityFrameworkCore;

namespace CoreService.CrossCutting.Services;

public class PaginationService : IPaginationService
{
    public async Task<PaginatedResult<T>> PaginateAsync<T>(IQueryable<T> query, PaginationFilter filter, CancellationToken cancellationToken)
    {
        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query.Skip(filter.Skip).Take(filter.Take).ToListAsync(cancellationToken);

        return new PaginatedResult<T>(items, totalItems, filter.PageSize, filter.PageNumber);
    }
}