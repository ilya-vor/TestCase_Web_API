using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GigaChatImageApi.Core.Enums;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Data.Configurations;

public class ImageRequestConfiguration : IEntityTypeConfiguration<ImageRequest>
{
    public void Configure(EntityTypeBuilder<ImageRequest> builder)
    {
        builder.Property(x => x.ProcessingStageId)
               .HasDefaultValue(ProcessingStageEnum.Created)
               .ValueGeneratedOnAdd();

        builder.Property(x => x.ProcessingResultId)
               .HasDefaultValue(ProcessingResultEnum.Success)
               .ValueGeneratedOnAdd();

        builder.HasMany(ir => ir.DetectedObjects)
               .WithOne(d => d.ImageRequest)
               .HasForeignKey(d => d.ImageRequestId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ir => ir.NeuralResponses)
               .WithOne(n => n.ImageRequest)
               .HasForeignKey(n => n.ImageRequestId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
