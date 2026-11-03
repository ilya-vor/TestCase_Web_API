using GigaChatImageApi.Core.Enums;

namespace GigaChatImageApi.Core.Interfaces;

public interface IProcessingLookupService
{
    int GetStageId(ProcessingStageEnum stage);
    int GetResultId(ProcessingResultEnum stage);
}
