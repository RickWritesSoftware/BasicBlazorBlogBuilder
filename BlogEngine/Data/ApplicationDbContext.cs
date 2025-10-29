using BlogEngine.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogEngine.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<BlogPost> BlogPosts { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<Tag> Tags { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);           

            // Configure Category relationship (1 Category : Many BlogPosts)
            modelBuilder.Entity<BlogPost>()
                .HasOne(bp => bp.Category)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Tag relationship (Many BlogPosts : Many Tags)
            modelBuilder.Entity<BlogPost>()
                .HasMany(bp => bp.Tags)
                .WithMany()
                .UsingEntity(j => j.ToTable("BlogPostTags"));
        }
    }
}
