using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestCase_Web_API.Core.Models;

namespace TestCase_Web_API.Infrastructure.Data.Configurations;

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
