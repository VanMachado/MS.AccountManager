namespace MS.AccountManager.Crosscuting.Results
{
    public sealed record PagedResult<T>(
        List<T> Items,
        int Page,
        int PageSize,
        long TotalCount)
    {
        public long TotalPages =>
            TotalCount == 0 ? 0 : (long)Math.Ceiling((double)TotalCount / PageSize);
    }
}
