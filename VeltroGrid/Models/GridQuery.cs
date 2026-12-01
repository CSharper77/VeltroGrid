namespace VeltroGrid.Models;

public class GridQuery
{
    public string? GlobalSearchTerm { get; set; }

    public int PageSize { get; set; } = 50;

    public int CurrentPage { get; set; }

    public object? LastFetchedRow { get; set; }

    public GridPaginationMode PaginationMode { get; set; } = GridPaginationMode.Pager;
}
