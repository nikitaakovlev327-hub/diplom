using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Tools;

public static class MainConnector
{
    private const string ConnectionString =
        "Server=OSCARDPC\\SQLEXPRESS;Database=WarehouseEquipmentDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public static T? Get<T>(string sqlCommand, DynamicParameters? parameters = null)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        return connection.QueryFirstOrDefault<T>(sqlCommand, parameters);
    }

    public static List<T> GetList<T>(string sqlCommand, DynamicParameters? parameters = null)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        return connection.Query<T>(sqlCommand, parameters).ToList();
    }

    public static int Execute(string sqlCommand, DynamicParameters? parameters = null)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        return connection.Execute(sqlCommand, parameters);
    }

    public static async Task<T?> GetAsync<T>(string sqlCommand, DynamicParameters? parameters = null)
    {
        await using SqlConnection connection = new(ConnectionString);
        return await connection.QueryFirstOrDefaultAsync<T>(sqlCommand, parameters);
    }

    public static async Task<List<T>> GetListAsync<T>(string sqlCommand, DynamicParameters? parameters = null)
    {
        await using SqlConnection connection = new(ConnectionString);
        IEnumerable<T> result = await connection.QueryAsync<T>(sqlCommand, parameters);
        return result.ToList();
    }

    public static async Task<int> ExecuteAsync(string sqlCommand, DynamicParameters? parameters = null)
    {
        await using SqlConnection connection = new(ConnectionString);
        return await connection.ExecuteAsync(sqlCommand, parameters);
    }

    public static async Task<T> ExecuteInTransactionAsync<T>(
    Func<SqlConnection, SqlTransaction, Task<T>> action)
    {
        await using SqlConnection connection = new(ConnectionString);
        await connection.OpenAsync();

        SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            T result = await action(connection, transaction);

            await transaction.CommitAsync();

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            transaction.Dispose();
        }
    }
}
