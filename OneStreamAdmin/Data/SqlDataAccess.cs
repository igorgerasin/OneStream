using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace OneStream.Data;

public class SqlDataAccess : ISqlDataAccess
{
    private readonly IConfiguration _config;

    public string ConnectionString { get; set; } = "DefaultConnection";

    public SqlDataAccess(IConfiguration config)
    {
        _config = config;
    }

    public async Task<IEnumerable<T>> LoadData<T, U>(string storedProcedure, U parameters)
    {
        using IDbConnection connection = new SqlConnection(_config.GetConnectionString(ConnectionString));
        try
        {
            return await connection.QueryAsync<T>(storedProcedure, parameters,
                commandType: CommandType.StoredProcedure);
        }
        catch (Exception ex)
        {
            string message = ex.Message;
            return new List<T>();
        }

    }

    public async Task<int> SaveData<T>(string storedProcedure, T parameters)
    {
        using IDbConnection connection = new SqlConnection(_config.GetConnectionString(ConnectionString));

        try
        {
            object obj = await connection.ExecuteScalarAsync(storedProcedure, parameters,
                commandType: CommandType.StoredProcedure);
            return Convert.ToInt32(obj);
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return Convert.ToInt32(null);
        }
    }

    public async Task<T> LoadDataOneAsync<T>(string v, object value)
    {
        using IDbConnection connection = new SqlConnection(_config.GetConnectionString(ConnectionString));
        try
        {
            return await connection.QueryFirstAsync<T>(v, value,
                commandType: CommandType.StoredProcedure);
        }
        catch (Exception ex)
        {
            string message = ex.Message;
            return default;
        }
    }

    //public Task<T> LoadDataOneAsync<T>(string v, object value)
    //{
    //    using IDbConnection connection = new SqlConnection(_config.GetConnectionString(ConnectionString));
    //    try
    //    {
    //        return await connection.QueryFirstAsync<T>(v, value,
    //            commandType: CommandType.StoredProcedure);
    //    }
    //    catch (Exception ex)
    //    {
    //        string message = ex.Message;
    //        return default;
    //    }
    //}


}
