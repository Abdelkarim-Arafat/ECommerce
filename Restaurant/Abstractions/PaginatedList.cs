namespace ECommerce.Abstractions;

public class PaginatedList<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    // When System.Text.Json tries to deserialize JSON cache (turn JSON → object), it needs one of these:
    // A parameterless constructor it can call,
    // then it sets properties one by one via public set; accessors.
    // Or a constructor with parameters whose names match the JSON properties exactly.
    public PaginatedList() { }

    public PaginatedList(List<T> items, int count, int pageSize, int pageNumber)
    {
        Items = items;
        PageNumber = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
    }

    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedList<T>(items, count, pageSize, pageNumber);
    }
}
