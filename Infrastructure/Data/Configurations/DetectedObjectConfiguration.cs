using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestCase_Web_API.Core.Models;

namespace TestCase_Web_API.Infrastructure.Data.Configurations;

public class DetectedObjectConfiguration : IEntityTypeConfiguration<DetectedObject>
{
    public void Configure(EntityTypeBuilder<DetectedObject> builder)
    {
        builder.HasIndex(d => d.ImageRequestId)
               .HasDatabaseName("ix_detected_objects_image_request_id");

        builder.HasOne(d => d.ImageRequest)
               .WithMany(ir => ir.DetectedObjects)
               .HasForeignKey(d => d.ImageRequestId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.ObjectMaterials)
               .WithOne(om => om.DetectedObject)
               .HasForeignKey(om => om.DetectedObjectId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
