using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Data.Configurations;

public class ProcessingResultConfiguration : IEntityTypeConfiguration<ProcessingResult>
{
    public void Configure(EntityTypeBuilder<ProcessingResult> builder)
    {
        builder.HasMany(r => r.ImageRequests)
               .WithOne(i => i.ProcessingResult)
               .HasForeignKey(i => i.ProcessingResultId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
