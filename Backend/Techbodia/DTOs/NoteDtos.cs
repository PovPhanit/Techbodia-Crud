using System.ComponentModel.DataAnnotations;

namespace Techbodia.API.DTOs
{
    namespace DTOs
    {
        public class NoteCreateDto
        {

            [Required]
            public string Title { get; set; }
            public string Content { get; set; }
        }
        public class NoteUpdateDto
        {
            [Required]
            public string Title { get; set; }
            public string Content { get; set; }
        }
    }

}
