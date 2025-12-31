using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Streamify.Models;

public partial class PlayListWiseVideo
{
    public int PlayListWiseVideosId { get; set; }

    public int? UserId { get; set; }

    public int? VideoId { get; set; }

    public int? PlayListId { get; set; }

    public virtual PlayList? PlayList { get; set; }

    public virtual User? User { get; set; }

    public virtual Video? Video { get; set; }
}
