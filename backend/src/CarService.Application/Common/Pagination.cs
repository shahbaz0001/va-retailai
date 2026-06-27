namespace CarService.Application.Common;

public static class Pagination
{
    public static int NormalizePage(int page) => page <= 0 ? 1 : page;
    public static int NormalizePageSize(int pageSize, int max = 100)
    {
        if (pageSize <= 0) return 20;
        return Math.Min(pageSize, max);
    }
}

