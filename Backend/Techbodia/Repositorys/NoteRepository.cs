using Dapper;
using Microsoft.Data.SqlClient;
using System.Text;
using Techbodia.API.Models;
using Techbodia.API.Repositorys.Repositories;

namespace Techbodia.API.Repositorys
{
    public class NoteRepository : INoteRepository
    {
        private readonly string _conn;
        public NoteRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Note>> GetListAsync(Guid userId, string? search, string? sortBy, bool descending, int limit, int offset)
        {
            using var conn = new SqlConnection(_conn);
            var sb = new StringBuilder();
            sb.Append("SELECT * FROM Notes WHERE UserId = @UserId ");

            if (!string.IsNullOrWhiteSpace(search))
            {
                sb.Append(" AND (Title LIKE @Search OR Content LIKE @Search) ");
            }

       
            var sort = "CreatedAt";
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (sortBy.Equals("title", StringComparison.OrdinalIgnoreCase)) sort = "Title";
                else if (sortBy.Equals("createdAt", StringComparison.OrdinalIgnoreCase)) sort = "CreatedAt";
                else if (sortBy.Equals("updatedAt", StringComparison.OrdinalIgnoreCase)) sort = "UpdatedAt";
            }

            sb.Append($" ORDER BY {sort} {(descending ? "DESC" : "ASC")} ");
            sb.Append(" OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY;");

            return await conn.QueryAsync<Note>(sb.ToString(), new { UserId = userId, Search = $"%{search}%", Limit = limit, Offset = offset });
        }

        public async Task<int> CountAsync(Guid userId, string? search)
        {
            using var conn = new SqlConnection(_conn);
            var sql = "SELECT COUNT(1) FROM Notes WHERE UserId = @UserId";
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND (Title LIKE @Search OR Content LIKE @Search)";
            }
            return await conn.ExecuteScalarAsync<int>(sql, new { UserId = userId, Search = $"%{search}%" });
        }

        public async Task<Note?> GetByIdAsync(Guid id, Guid userId)
        {
            using var conn = new SqlConnection(_conn);
            var sql = "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId";
            return await conn.QueryFirstOrDefaultAsync<Note>(sql, new { Id = id, UserId = userId });
        }

        public async Task CreateAsync(Note note)
        {
            using var conn = new SqlConnection(_conn);
            var sql = @"INSERT INTO Notes (Id, UserId, Title, Content, CreatedAt, UpdatedAt)
                        VALUES (@Id, @UserId, @Title, @Content, @CreatedAt, @UpdatedAt)";
            await conn.ExecuteAsync(sql, note);
        }

        public async Task UpdateAsync(Note note)
        {
            using var conn = new SqlConnection(_conn);
            var sql = @"UPDATE Notes SET Title = @Title, Content = @Content, UpdatedAt = @UpdatedAt
                        WHERE Id = @Id AND UserId = @UserId";
            await conn.ExecuteAsync(sql, note);
        }

        public async Task DeleteAsync(Guid id, Guid userId)
        {
            using var conn = new SqlConnection(_conn);
            var sql = "DELETE FROM Notes WHERE Id = @Id AND UserId = @UserId";
            await conn.ExecuteAsync(sql, new { Id = id, UserId = userId });
        }
    }
}
