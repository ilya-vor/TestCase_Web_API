using Microsoft.EntityFrameworkCore;
using GigaChatImageApi.Core.Enums;
using GigaChatImageApi.Core.Interfaces;
using GigaChatImageApi.Core.Models;
using GigaChatImageApi.Infrastructure.Data;

namespace GigaChatImageApi.Infrastructure.Services;

public class ProcessingLookupService : IProcessingLookupService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private Dictionary<ProcessingStageEnum, int> _stages;
    private Dictionary<ProcessingResultEnum, int> _results;

    public ProcessingLookupService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        EnsureLoaded();
    }

    public int GetStageId(ProcessingStageEnum stage)
    {
        if (!_stages.TryGetValue(stage, out var id))
            throw new InvalidOperationException($"Стадия '{stage}' не найдена.");

        return id;
    }

    public int GetResultId(ProcessingResultEnum result)
    {
        if (!_results.TryGetValue(result, out var id))
            throw new InvalidOperationException($"Результат '{result}' не найден.");

        return id;
    }

    private void EnsureLoaded()
    {
        if (_stages != null && _results != null)
            return;

        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        _stages = context.ProcessingStages
            .AsNoTracking()
            .ToDictionary(
                x => Enum.Parse<ProcessingStageEnum>(x.Name),
                x => x.Id);

        _results = context.ProcessingResults
            .AsNoTracking()
            .ToDictionary(
                x => Enum.Parse<ProcessingResultEnum>(x.Name),
                x => x.Id);
    }
}
