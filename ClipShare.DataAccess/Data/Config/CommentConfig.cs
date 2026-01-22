using ClipShare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClipShare.DataAccess.Data.Config;

public class CommentConfig : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        // Defining the primary key which is the combination of AppUserId and VideoId 
        builder.HasKey(c => new { c.AppUserId, c.VideoId });
        builder.HasOne(a => a.AppUser).WithMany(c => c.Comments).HasForeignKey(c => c.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Video).WithMany(c => c.Comments).HasForeignKey(c => c.VideoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}