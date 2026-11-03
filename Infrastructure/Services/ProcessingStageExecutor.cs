using Microsoft.Extensions.Logging;
using GigaChatImageApi.Core.Enums;
using GigaChatImageApi.Core.Interfaces;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Infrastructure.Services;

public class ProcessingStageExecutor : IProcessingStageExecutor
{
    private readonly IDatabaseService _db;
    private readonly IProcessingLookupService _lookup;
    private readonly ILogger<ProcessingStageExecutor> _logger;

    public ProcessingStageExecutor(
        IDatabaseService db,
        IProcessingLookupService lookup,
        ILogger<ProcessingStageExecutor> logger)
    {
        _db = db;
        _lookup = lookup;
        _logger = logger;
    }

    public async Task<T> ExecuteAsync<T>(
        ImageRequest request,
        ProcessingStageEnum stage,
        Func<Task<T>> action)
    {
        request.ProcessingStageId = _lookup.GetStageId(stage);
        request.ProcessingResultId = _lookup.GetResultId(ProcessingResultEnum.Pending);

        try
        {
            var result = await action();

            request.ProcessingResultId = _lookup.GetResultId(ProcessingResultEnum.Success);

            return result;
        }
        catch (Exception ex)
        {
            request.ProcessingResultId = _lookup.GetResultId(ProcessingResultEnum.Failed);

            _logger.LogError(ex,
                "Ошибка на этапе {Stage} для запроса {RequestId}",
                stage,
                request.Id);

            throw;
        }
        finally
        {
            await _db.SaveChangesAsync();
        }
    }
}
