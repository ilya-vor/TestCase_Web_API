using TestCase_Web_API.Core.Enums;
using TestCase_Web_API.Core.Models;

namespace TestCase_Web_API.Core.Interfaces;

public interface IProcessingStageExecutor
{
    Task<T> ExecuteAsync<T>(
        ImageRequest request,
        ProcessingStageEnum stage,
        Func<Task<T>> action);
}
