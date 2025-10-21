namespace Techbodia.API.Repositorys
{
    using Models;

    namespace Repositories
    {
        public interface INoteRepository
        {
            Task<IEnumerable<Note>> GetListAsync(Guid userId, string? search, string? sortBy, bool descending, int limit, int offset);
            Task<int> CountAsync(Guid userId, string? search);
            Task<Note?> GetByIdAsync(Guid id, Guid userId);
            Task CreateAsync(Note note);
            Task UpdateAsync(Note note);
            Task DeleteAsync(Guid id, Guid userId);
        }
    }

}
