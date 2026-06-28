using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PriceList.Data.Entities;

namespace PriceList.Data.Configurations
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.HasMany(pc => pc.Products)
                .WithMany(p => p.ProductCategories);
            builder.Property(x => x.CreatedDate).HasDefaultValueSql("getutcdate()");
            builder.Property(x => x.LastUpdateDate).ValueGeneratedOnUpdate();
            builder.HasOne(pc => pc.Parentcategory).WithMany(p => p.ChildProductCategoris).HasForeignKey(pc => pc.Id).OnDelete(DeleteBehavior.NoAction);
                
        }
    }
}
