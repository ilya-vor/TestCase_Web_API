using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestCase_Web_API.Core.Models;

namespace TestCase_Web_API.Infrastructure.Data.Configurations;

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.HasIndex(m => m.Name)
               .IsUnique();

        builder.HasMany(m => m.ObjectMaterials)
               .WithOne(om => om.Material)
               .HasForeignKey(om => om.MaterialId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
