using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Streamify.Models;

public partial class PlayList
{
    public int PlayListId { get; set; }

    public int? UserId { get; set; }

    public string Title { get; set; }

    public string? Description { get; set; }
    [JsonIgnore]

    public virtual ICollection<PlayListWiseVideo> PlayListWiseVideos { get; set; } = new List<PlayListWiseVideo>();
    [JsonIgnore]
    public virtual User? User { get; set; }
}
