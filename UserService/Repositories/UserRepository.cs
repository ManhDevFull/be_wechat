using Dapper;
using UserService.Db;
using UserService.Models.Entity;

namespace UserService.Repositories;

public class UserRepository
{
    private readonly DapperContext _context;

    public UserRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByPhoneAsync(string phone)
    {
        const string sql = """
                SELECT * FROM users
                WHERE phone = @phone
            """;

        using var conn = _context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(sql, new { phone });
    }

    public async Task<Guid> CreateAsync(User user)
    {
        const string sql = """
                INSERT INTO users (name, email, phone, password_hash)
                VALUES (@name, @phone, @phone, @password_hash)
                RETURNING _id;
            """;

        using var conn = _context.CreateConnection();
        return await conn.ExecuteScalarAsync<Guid>(sql, user);
    }
}
