using Microsoft.EntityFrameworkCore;
using GigaChatImageApi.Core.Models;
using GigaChatImageApi.Infrastructure.Data.Configurations;

namespace GigaChatImageApi.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<ProcessingResult> ProcessingResults { get; set; }
    public DbSet<ProcessingStage> ProcessingStages { get; set; }
    public DbSet<ImageRequest> ImageRequests { get; set; }
    public DbSet<DetectedObject> DetectedObjects { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<ObjectMaterial> ObjectMaterials { get; set; }
    public DbSet<NeuralResponse> NeuralResponses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ProcessingResultConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessingStageConfiguration());
        modelBuilder.ApplyConfiguration(new ImageRequestConfiguration());
        modelBuilder.ApplyConfiguration(new DetectedObjectConfiguration());
        modelBuilder.ApplyConfiguration(new MaterialConfiguration());
        modelBuilder.ApplyConfiguration(new ObjectMaterialConfiguration());
        modelBuilder.ApplyConfiguration(new NeuralResponseConfiguration());
    }
}
