using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Data.Configurations;

public class ProcessingStageConfiguration : IEntityTypeConfiguration<ProcessingStage>
{
    public void Configure(EntityTypeBuilder<ProcessingStage> builder)
    {
        builder.HasMany(s => s.ImageRequests)
               .WithOne(r => r.ProcessingStage)
               .HasForeignKey(r => r.ProcessingStageId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
