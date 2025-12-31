namespace Streamify_Frontend.Models
{
    public class PlayListWiseVideo
    {
        public int PlayListWiseVideosId { get; set; }

        public int? UserId { get; set; }

        public int? VideoId { get; set; }

        public int? PlayListId { get; set; }
        public PlayList? PlayList { get; set; }
        public Video? Video { get; set; }
    }
}
