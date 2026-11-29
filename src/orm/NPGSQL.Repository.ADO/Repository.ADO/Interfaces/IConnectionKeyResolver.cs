namespace Repository.ADO.Interfaces
{
    public interface IConnectionKeyResolver
    {
        string ResolveConnectionKey(string logicalName);
    }
}


