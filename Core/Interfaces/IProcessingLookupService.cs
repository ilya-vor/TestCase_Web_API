using TestCase_Web_API.Core.Enums;

namespace TestCase_Web_API.Core.Interfaces;

public interface IProcessingLookupService
{
    int GetStageId(ProcessingStageEnum stage);
    int GetResultId(ProcessingResultEnum stage);
}
