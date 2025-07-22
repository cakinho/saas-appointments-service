namespace CoreService.CrossCutting.Paginations;

public class PaginatedResult<T>
{
    public List<T> Items { get; }
    public int TotalItems { get; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    public int PageSize { get; }
    public int CurrentPage { get; }

    public PaginatedResult(List<T> items, int totalItems, int pageSize, int currentPage)
    {
        Items = items;
        TotalItems = totalItems;
        PageSize = pageSize;
        CurrentPage = currentPage;
    }
}