using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Streamify.Models;

public partial class StreamifyContext : DbContext
{
    public StreamifyContext()
    {
    }

    public StreamifyContext(DbContextOptions<StreamifyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Like> Likes { get; set; }

    public virtual DbSet<PlayList> PlayLists { get; set; }

    public virtual DbSet<PlayListWiseVideo> PlayListWiseVideos { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Video> Videos { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__Comments__C3B4DFAAF030DDFF");

            entity.Property(e => e.CommentId).HasColumnName("CommentID");
            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Modified).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.VideoId).HasColumnName("VideoID");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Comments__UserID__4E88ABD4");

            entity.HasOne(d => d.Video).WithMany(p => p.Comments)
                .HasForeignKey(d => d.VideoId)
                .HasConstraintName("FK__Comments__VideoI__4F7CD00D");
        });

        modelBuilder.Entity<Like>(entity =>
        {
            entity.HasKey(e => e.LikeId).HasName("PK__Likes__A2922CF47B14D219");

            entity.Property(e => e.LikeId).HasColumnName("LikeID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.VideoId).HasColumnName("VideoID");

            entity.HasOne(d => d.User).WithMany(p => p.Likes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Likes__UserID__52593CB8");

            entity.HasOne(d => d.Video).WithMany(p => p.Likes)
                .HasForeignKey(d => d.VideoId)
                .HasConstraintName("FK__Likes__VideoID__534D60F1");
        });

        modelBuilder.Entity<PlayList>(entity =>
        {
            entity.HasKey(e => e.PlayListId).HasName("PK__PlayList__38709FBBA47F0C9D");

            entity.ToTable("PlayList");

            entity.Property(e => e.PlayListId).HasColumnName("PlayListID");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.PlayLists)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__PlayList__UserID__6C190EBB");
        });

        modelBuilder.Entity<PlayListWiseVideo>(entity =>
        {
            entity.HasKey(e => e.PlayListWiseVideosId).HasName("PK__PlayList__936722366609D8B9");

            entity.Property(e => e.PlayListWiseVideosId).HasColumnName("PlayListWiseVideosID");
            entity.Property(e => e.PlayListId).HasColumnName("PlayListID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.VideoId).HasColumnName("VideoID");

            entity.HasOne(d => d.PlayList).WithMany(p => p.PlayListWiseVideos)
                .HasForeignKey(d => d.PlayListId)
                .HasConstraintName("FK__PlayListW__PlayL__70DDC3D8");

            entity.HasOne(d => d.User).WithMany(p => p.PlayListWiseVideos)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__PlayListW__UserI__6EF57B66");

            entity.HasOne(d => d.Video).WithMany(p => p.PlayListWiseVideos)
                .HasForeignKey(d => d.VideoId)
                .HasConstraintName("FK__PlayListW__Video__6FE99F9F");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACEE46742B");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(e => e.VideoId).HasName("PK__Videos__BAE5124A23307D81");

            entity.Property(e => e.VideoId).HasColumnName("VideoID");
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.IsShort).HasColumnName("isShort");
            entity.Property(e => e.Modified).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.VideoUrl)
                .HasMaxLength(255)
                .HasColumnName("VideoURL");

            entity.HasOne(d => d.User).WithMany(p => p.Videos)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Videos__UserID__4BAC3F29");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
