using Techbodia.API.DTOs.DTOs;
using Techbodia.API.Models;
using Techbodia.API.Repositorys.Repositories;

namespace Techbodia.API.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepo;
        public NoteService(INoteRepository noteRepo)
        {
            _noteRepo = noteRepo;
        }

        public async Task<IEnumerable<Note>> GetNotesAsync(Guid userId, string? search, string? sortBy, bool desc, int limit, int offset) =>
            await _noteRepo.GetListAsync(userId, search, sortBy, desc, limit, offset);

        public async Task<int> CountAsync(Guid userId, string? search) =>
            await _noteRepo.CountAsync(userId, search);

        public async Task<Note?> GetByIdAsync(Guid id, Guid userId) =>
            await _noteRepo.GetByIdAsync(id, userId);

        public async Task<Note> CreateAsync(Guid userId, NoteCreateDto dto)
        {
            var note = new Note
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };
            await _noteRepo.CreateAsync(note);
            return note;
        }

        public async Task UpdateAsync(Guid id, Guid userId, NoteUpdateDto dto)
        {
            var existing = await _noteRepo.GetByIdAsync(id, userId);
            if (existing == null) throw new Exception("Not found or not allowed");
            existing.Title = dto.Title;
            existing.Content = dto.Content;
            existing.UpdatedAt = DateTime.UtcNow;
            await _noteRepo.UpdateAsync(existing);
        }

        public async Task DeleteAsync(Guid id, Guid userId)
        {
            await _noteRepo.DeleteAsync(id, userId);
        }
    }
}
