using System.ComponentModel.DataAnnotations;

namespace Streamify_Frontend.Models
{
    public class Comment
    {
        public int CommentId { get; set; }

        public int? VideoId { get; set; }

        public int? UserId { get; set; }
        [Required(ErrorMessage = "Content is required")]
        [MinLength(1, ErrorMessage = "Content must be at least 1 character")]
        public string? Content { get; set; }

        public DateTime? Created { get; set; }

        public DateTime? Modified { get; set; }
        public string? UserName { get; set; }
    }
}
