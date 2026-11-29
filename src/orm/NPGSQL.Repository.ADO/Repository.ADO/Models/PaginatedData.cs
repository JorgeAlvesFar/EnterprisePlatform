namespace Repository.ADO.Models;

public sealed class PaginatedData<T>
{
    public List<T> Items { get; } = new();
    public int TotalCount { get; set; }
}
