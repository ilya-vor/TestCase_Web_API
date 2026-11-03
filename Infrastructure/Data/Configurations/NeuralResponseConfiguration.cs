using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Data.Configurations;

public class NeuralResponseConfiguration : IEntityTypeConfiguration<NeuralResponse>
{
    public void Configure(EntityTypeBuilder<NeuralResponse> builder)
    {
        builder.HasIndex(n => n.ImageRequestId)
               .HasDatabaseName("ix_neural_responses_image_request_id");

        builder.HasOne(n => n.ImageRequest)
               .WithMany(ir => ir.NeuralResponses)
               .HasForeignKey(n => n.ImageRequestId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
