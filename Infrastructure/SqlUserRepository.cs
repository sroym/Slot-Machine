using Dapper;
using Domain;
using Domain.Gateway;
using Microsoft.Data.SqlClient;

namespace Infrastructure;


public class SqlUserRepository : UserRepositoryGateway
{
    private const int UniqueConstraintViolation = 2627;
    private const int UniqueIndexViolation = 2601;
    private const string UsernameConstraint = "UQ_Users_Username";

    private readonly string _connectionString;

    public SqlUserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public User FindFromUsername(string username)
    {
        return null;
    }
    public User FindFromUsernameAndPassword(string username, string password)
    {
        return null;
    }

    public void AddUser(string username, string passwordHash, int balance)
    {
        const string sql = """
            INSERT INTO dbo.Users (Username, PasswordHash, Balance)
            VALUES (@username, @passwordHash, @balance);
            """;

        using var connection = new SqlConnection(_connectionString);
        try
        {
            connection.Execute(sql, new { username, passwordHash, balance });
        }
        catch (SqlException e) when (IsDuplicateUsername(e))
        {
            throw new DuplicateUsernameException();
        }
    }

    // 帳號是否重複由資料庫的唯一限制判斷，兩個人同時註冊同一個帳號時也擋得住。
    private static bool IsDuplicateUsername(SqlException e)
    {
        return e.Number is UniqueConstraintViolation or UniqueIndexViolation
            && e.Message.Contains(UsernameConstraint);
    }
}
