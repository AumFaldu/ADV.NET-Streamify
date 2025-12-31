using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Streamify.Models;

public partial class Like
{
    public int LikeId { get; set; }

    public int? VideoId { get; set; }

    public int? UserId { get; set; }
    [JsonIgnore]

    public virtual User? User { get; set; }
    [JsonIgnore]

    public virtual Video? Video { get; set; }
}
