using GigaChatImageApi.Core.Enums;
using GigaChatImageApi.Core.Models;

namespace GigaChatImageApi.Core.Interfaces;

public interface IProcessingStageExecutor
{
    Task<T> ExecuteAsync<T>(
        ImageRequest request,
        ProcessingStageEnum stage,
        Func<Task<T>> action);
}
