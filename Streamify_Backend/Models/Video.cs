using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Streamify.Models;

public partial class Video
{
    public int VideoId { get; set; }

    public int? UserId { get; set; }

    public string? Title { get; set; }

    public string? VideoUrl { get; set; }
    public string? ThumbnailUrl {get; set; }

    public DateTime? Created { get; set; }

    public DateTime? Modified { get; set; }

    public bool? IsShort { get; set; }
    [JsonIgnore]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    [JsonIgnore]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    [JsonIgnore]
    public virtual ICollection<PlayListWiseVideo> PlayListWiseVideos { get; set; } = new List<PlayListWiseVideo>();
    [JsonIgnore]
    public virtual User? User { get; set; }
}
