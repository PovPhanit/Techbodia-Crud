using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Techbodia.API.CustomActionFilters;
using Techbodia.API.DTOs.DTOs;
using Techbodia.API.Services;

namespace Techbodia.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _service;
        private readonly ILogger<NotesController> logger;
        public NotesController(INoteService service,ILogger<NotesController> logger)
        {
            _service = service;
            this.logger = logger;
        }

        private Guid GetUserId()
        {
            var sub = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrEmpty(sub))
                throw new UnauthorizedAccessException("User not authenticated");

            return Guid.Parse(sub);
        }


        [HttpGet]
        public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] string? sortBy, [FromQuery] bool desc = true, [FromQuery] int limit = 6, [FromQuery] int offset = 0)
        {
            var userId = GetUserId();
            var list = await _service.GetNotesAsync(userId, search, sortBy, desc, limit, offset);
            var count = await _service.CountAsync(userId, search);
            return Ok(new { data = list, total = count });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var userId = GetUserId();
            var note = await _service.GetByIdAsync(id, userId);
            if (note == null) return NotFound();
            return Ok(note);
        }

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] NoteCreateDto dto)
        {
            var userId = GetUserId();
            var note = await _service.CreateAsync(userId, dto);
            return CreatedAtAction(nameof(Get), new { id = note.Id }, note);
        }

        [HttpPut("{id}")]
        [ValidateModel]
        public async Task<IActionResult> Update(Guid id, [FromBody] NoteUpdateDto dto)
        {
            var userId = GetUserId();
            try
            {
                await _service.UpdateAsync(id, userId, dto);
                return NoContent();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetUserId();
            await _service.DeleteAsync(id, userId);
            return NoContent();
        }

    }
}
