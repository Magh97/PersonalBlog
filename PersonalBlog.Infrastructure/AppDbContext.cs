using Microsoft.EntityFrameworkCore;
using PersonalBlog.Domain.Entities;

namespace PersonalBlog.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Post>()
            .HasMany(p => p.Comments)
            .WithOne(c => c.Post)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Post>()
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Post>()
            .Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Post>()
            .Property(p => p.Content)
            .IsRequired();

        modelBuilder.Entity<Post>()
            .Property(p => p.CreatedAt)
            .HasDefaultValue(DateTime.UtcNow);

        modelBuilder.Entity<Post>()
            .Property(p => p.UpdatedAt)
            .HasDefaultValue(DateTime.UtcNow)
            .ValueGeneratedOnAddOrUpdate();
        

        modelBuilder.Entity<Comment>()
            .Property(c => c.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Comment>()
            .Property(c => c.Author)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Comment>()
            .Property(c => c.Content)
            .IsRequired();

        modelBuilder.Entity<Comment>()
            .Property(c => c.CreatedAt)
            .HasDefaultValue(DateTime.UtcNow);

        modelBuilder.Entity<Comment>()
            .Property(c => c.PostedDate)
            .HasDefaultValue(DateTime.UtcNow);

        modelBuilder.Entity<Comment>()
            .Property(c => c.UpdatedAt)
            .HasDefaultValue(DateTime.UtcNow)
            .ValueGeneratedOnAddOrUpdate();

        
    }
}