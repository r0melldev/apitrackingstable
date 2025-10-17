namespace ExpressApiTracking.Models;

public class PaginationParameters
{
    private int _limit = 10;
    private int _offset;

    public int Limit
    {
        get => _limit;
        set => _limit = Math.Min(value, 500);
    }

    public int Offset
    {
        get => _offset;
        set => _offset = Math.Max(value, 0);
    }
}
