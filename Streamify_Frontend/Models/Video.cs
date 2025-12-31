using System.ComponentModel.DataAnnotations;
namespace Streamify_Frontend.Models
{
    public class Video
    {
        public int VideoId { get; set; }

        public int UserId { get; set; }
        [Required(ErrorMessage = "Title is required")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters")]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Video URL is required")]
        [Url(ErrorMessage = "Invalid video URL format")]
        public string? VideoUrl { get; set; }
        [Required(ErrorMessage = "Thumbnail URL is required")]
        [Url(ErrorMessage = "Invalid thumbnail URL format")]
        public string? ThumbnailUrl { get; set; }

        public DateTime? Created { get; set; }

        public DateTime? Modified { get; set; }
        public bool IsShort { get; set; }
    }
}
