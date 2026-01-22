using ClipShare.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClipShare.DataAccess.Data.Config;

public class LikeDislikeConfig : IEntityTypeConfiguration<LikeDislike>
{
    public void Configure(EntityTypeBuilder<LikeDislike> builder)
    {
        // Defining the primary key which is the combination of AppUserId and VideoId
        builder.HasKey(c => new { c.AppUserId, c.VideoId });
        builder.HasOne(a => a.AppUser).WithMany(c => c.LikeDislikes).HasForeignKey(c => c.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.Video).WithMany(c => c.LikeDislikes).HasForeignKey(c => c.VideoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}