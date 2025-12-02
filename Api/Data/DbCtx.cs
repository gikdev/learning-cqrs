using Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class DbCtx : DbContext {
    public DbCtx(DbContextOptions<DbCtx> options) : base(options) {
        Database.EnsureCreated();
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Product>().HasData(
            new Product() {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "iPhone 15 Pro",
                Description = "Apple's latest flagship smartphone with a ProMotion display and improved cameras",
                Price = 999.99m,
            },
            new Product() {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Dell XPS 15",
                Description = "Dell's high-performance laptop with a 4K InfinityEdge display",
                Price = 1899.99m,
            },
            new Product() {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Name = "Sony WH-1000XM4",
                Description = "Sony's top-of-the-line wireless noise-canceling headphones",
                Price = 349.99m,
            }
        );
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseInMemoryDatabase("codewithmukesh");
    }
}
