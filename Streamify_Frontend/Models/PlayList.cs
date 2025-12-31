using System.ComponentModel.DataAnnotations;

namespace Streamify_Frontend.Models
{
    public class PlayList
    {
        public int PlayListId { get; set; }

        public int? UserId { get; set; }
        [Required(ErrorMessage = "Title is required")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters")]
        public string? Description { get; set; }
    }
}
