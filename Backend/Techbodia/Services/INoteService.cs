using Techbodia.API.DTOs.DTOs;
using Techbodia.API.Models;

namespace Techbodia.API.Services
{
    public interface INoteService
    {
        Task<IEnumerable<Note>> GetNotesAsync(Guid userId, string? search, string? sortBy, bool desc, int limit, int offset);
        Task<int> CountAsync(Guid userId, string? search);
        Task<Note?> GetByIdAsync(Guid id, Guid userId);
        Task<Note> CreateAsync(Guid userId, NoteCreateDto dto);
        Task UpdateAsync(Guid id, Guid userId, NoteUpdateDto dto);
        Task DeleteAsync(Guid id, Guid userId);
    }
}
