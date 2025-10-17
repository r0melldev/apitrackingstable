namespace ExpressApiTracking.Infrastructure.Jsend;

public class PagedResult<T>(IEnumerable<T> items, int total)
{
    public IEnumerable<T> Items { get; set; } = items;
    public int Total { get; set; } = total;
}
