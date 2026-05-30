
namespace OneStream.Data;

public interface ISqlDataAccess
{
    Task<T> LoadDataOneAsync<T>(string v, object value);

    Task<IEnumerable<T>> LoadData<T, U>(string storedProcedure, U parameters);

    Task<int> SaveData<T>(string storedProcedure, T parameters);
}