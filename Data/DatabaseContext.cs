using Microsoft.EntityFrameworkCore;
using PriceList.Data.Entities;
using PriceList.Areas.Admin.Models;

namespace PriceList.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
            
        }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        }
        public DbSet<PriceList.Areas.Admin.Models.ProductViewModel> ProductViewModel { get; set; } = default!;
        public DbSet<PriceList.Areas.Admin.Models.CheckBoxModel> CheckBoxModel { get; set; } = default!;
    }
}
