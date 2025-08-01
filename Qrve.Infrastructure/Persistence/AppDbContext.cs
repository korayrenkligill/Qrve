using Microsoft.EntityFrameworkCore;
using Qrve.Domain.Model;
using Qrve.Domain.Model.BusinessContainer;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Domain.Model.UserContainer;

namespace Qrve.Infrastructure.Persistence;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Users> Users => Set<Users>();
    public DbSet<Businesses> Businesses => Set<Businesses>();
    public DbSet<BusinessUsers> BusinessUsers => Set<BusinessUsers>();
    public DbSet<Categories> Categories => Set<Categories>();
    public DbSet<Products> Products => Set<Products>();
    public ICollection<ProductContents> ProductContents { get; set; } = new List<ProductContents>();
    public ICollection<ProductVariants> ProductVariants { get; set; } = new List<ProductVariants>();
    public ICollection<ProductLikes> ProductLikes { get; set; } = new List<ProductLikes>();
    public ICollection<ProductOptions> ProductOptions { get; set; } = new List<ProductOptions>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Businesses>()
            .Property(b => b.Type)
            .HasConversion<string>();

        modelBuilder.Entity<BusinessUsers>()
            .Property(b => b.Role)
            .HasConversion<string>();

        modelBuilder.Entity<Products>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Products>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Products>()
            .HasOne(p => p.Business)
            .WithMany(b => b.Products)
            .HasForeignKey(p => p.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Categories>()
            .HasOne(c => c.Business)
            .WithMany(b => b.Categories)
            .HasForeignKey(c => c.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
