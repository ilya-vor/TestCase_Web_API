using Microsoft.EntityFrameworkCore;
using Polly;
using TestCase_Web_API.Core.Interfaces;
using TestCase_Web_API.Infrastructure.Data;
using TestCase_Web_API.Infrastructure.Services;

namespace TestCase_Web_API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddHttpClient();

        builder.Services.AddSingleton<IProcessingLookupService, ProcessingLookupService>();

        builder.Services.AddScoped<IFileStorageService, FileStorageService>();
        builder.Services.AddScoped<IImageDownloader, ImageDownloader>();
        builder.Services.AddScoped<IProcessingStageExecutor, ProcessingStageExecutor>();
        builder.Services.AddScoped<IAnalysisService, AnalysisService>();
        builder.Services.AddScoped<IDatabaseService, DatabaseService>();
        builder.Services.AddScoped<IGigaChatResponseParser, GigaChatResponseParser>();

        builder.Services.AddHttpClient<IGigaChatService, GigaChatService>()
            .AddTransientHttpErrorPolicy(policy =>
                policy.WaitAndRetryAsync(3, retry =>
                    TimeSpan.FromSeconds(Math.Pow(2, retry))));

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        using (var scope = app.Services.CreateScope())
        {
            var fileStorage = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
            var imagesDir = fileStorage.GetImagesDirectory();
            Console.WriteLine($"Директория для изображений: {imagesDir}");
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
