namespace Streamify_Frontend.Models
{
    public class Like
    {
        public int LikeId { get; set; }

        public int? VideoId { get; set; }

        public int? UserId { get; set; }
    }
}
