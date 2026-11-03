using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Data.Configurations;

public class ObjectMaterialConfiguration : IEntityTypeConfiguration<ObjectMaterial>
{
    public void Configure(EntityTypeBuilder<ObjectMaterial> builder)
    {
        builder.HasIndex(om => om.DetectedObjectId)
               .HasDatabaseName("ix_object_materials_detected_object_id");

        builder.HasIndex(om => om.MaterialId)
               .HasDatabaseName("ix_object_materials_material_id");

        builder.HasIndex(om => new { om.DetectedObjectId, om.MaterialId })
               .IsUnique()
               .HasDatabaseName("uq_object_materials");

        builder.HasOne(om => om.DetectedObject)
               .WithMany(d => d.ObjectMaterials)
               .HasForeignKey(om => om.DetectedObjectId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(om => om.Material)
               .WithMany(m => m.ObjectMaterials)
               .HasForeignKey(om => om.MaterialId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
