using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Streamify.Models;

public partial class Comment
{
    public int CommentId { get; set; }

    public int? VideoId { get; set; }

    public int? UserId { get; set; }

    public string? Content { get; set; }

    public DateTime? Created { get; set; }

    public DateTime? Modified { get; set; }
    [JsonIgnore]

    public virtual User? User { get; set; }
    [JsonIgnore]
    public virtual Video? Video { get; set; }
}
