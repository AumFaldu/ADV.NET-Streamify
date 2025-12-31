using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
namespace Streamify.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }
    public string? Role { get; set; }
    public DateTime? Created { get; set; }
    public DateTime? Modified { get; set; }
    [JsonIgnore]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    [JsonIgnore]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    [JsonIgnore]
    public virtual ICollection<PlayListWiseVideo> PlayListWiseVideos { get; set; } = new List<PlayListWiseVideo>();
    [JsonIgnore]
    public virtual ICollection<PlayList> PlayLists { get; set; } = new List<PlayList>();
    [JsonIgnore]
    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
}
