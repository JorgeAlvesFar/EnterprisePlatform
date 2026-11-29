namespace Repository.ADO.Interfaces
{
    public interface IConnectionStringProvider
    {
        string GetConnectionString(string key);
    }
}
