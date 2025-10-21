using Dapper;
using Microsoft.Data.SqlClient;
using Techbodia.API.Models;

namespace Techbodia.API.Repositorys
{
    public class UserRepository : IUserRepository
    {
        private readonly string _conn;
        public UserRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var conn = new SqlConnection(_conn);
            var sql = "SELECT TOP 1 * FROM Users WHERE Username = @Username";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            using var conn = new SqlConnection(_conn);
            var sql = "SELECT TOP 1 * FROM Users WHERE Id = @Id";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task CreateAsync(User user)
        {
            using var conn = new SqlConnection(_conn);
            var sql = @"INSERT INTO Users (Id, Username, PasswordHash, CreatedAt)
                        VALUES (@Id, @Username, @PasswordHash, @CreatedAt)";
            await conn.ExecuteAsync(sql, user);
        }
    }
}
