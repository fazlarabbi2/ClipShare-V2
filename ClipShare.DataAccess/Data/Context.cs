using System.Reflection;
using ClipShare.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClipShare.DataAccess.Data;

public class Context : IdentityDbContext<AppUser, AppRole, int>
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Channel> Channels { get; set; }
    public DbSet<Video> Videos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // $ shorter way of applying configurations
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Longer way of applying configurations
        // modelBuilder.ApplyConfiguration(new CommentConfig());
        // modelBuilder.ApplyConfiguration(new SubscribeConfig());
        // modelBuilder.ApplyConfiguration(new LikeDislikeConfig());
    }
}