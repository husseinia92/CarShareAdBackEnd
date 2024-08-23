namespace CarShareAd.Repositories
{
    public interface ICarShareAdDapperRepository
    {
        Task<T?> ExecuteStoredProcedureAsync<T>(string storedProcedureName, object? parameters = null);
        Task<IEnumerable<T>> ExecuteIEnumerableStoredProcedureAsync<T>(string storedProcedureName, object parameters = null);
    }
}
