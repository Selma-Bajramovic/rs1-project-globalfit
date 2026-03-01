namespace API.Helpers;

public class MemberQuery
{
    // Filtering
    public string? Gender { get; set; }
    public string? City { get; set; }

    // Paginacija
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value < 1 ? 10 : value;
    }

    // Sorting
    public string? SortBy { get; set; } = "DisplayName";
    public string? SortDir { get; set; } = "asc";
}