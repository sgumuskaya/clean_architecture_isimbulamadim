namespace Core.BaseEntities;

public class PagedResponse<T>
{
    public uint Page { get; set; }
    public uint PageSize { get; set; }
    public uint TotalCount { get; set; }
    public IEnumerable<T> Data { get; set; }

    public PagedResponse(uint page, uint pageSize, uint totalCount, IEnumerable<T> data)
    {
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        Data = data;
    }
}