namespace GigaChatImageApi.Core.Interfaces;

public interface IGigaChatService
{
    Task<Guid> UploadFileAsync(byte[] imageBytes);
    Task<string> AnalyzeMainItemsAsync(Guid fileId);
    Task<string> AnalyzeMaterialsAsync(Guid fileId, List<string> itemNames);
}