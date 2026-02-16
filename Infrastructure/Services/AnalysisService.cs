using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using TestCase_Web_API.Core.DTOs;
using TestCase_Web_API.Core.Enums;
using TestCase_Web_API.Core.Interfaces;
using TestCase_Web_API.Core.Models;
using TestCase_Web_API.Infrastructure.Data;

namespace TestCase_Web_API.Infrastructure.Services;

public class AnalysisService : IAnalysisService
{
    private readonly IGigaChatService _gigaChatService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IGigaChatResponseParser _parser;
    private readonly IDatabaseService _db;
    private readonly IProcessingStageExecutor _stageExecutor;
    private readonly IImageDownloader _imageDownloader;

    public AnalysisService(
        IGigaChatService gigaChatService,
        IFileStorageService fileStorageService,
        IGigaChatResponseParser parser,
        IDatabaseService db,
        IProcessingStageExecutor stageExecutor,
        IImageDownloader imageDownloader,
        IHttpClientFactory httpClientFactory)
    {
        _gigaChatService = gigaChatService;
        _fileStorageService = fileStorageService;
        _parser = parser;
        _db = db;
        _stageExecutor = stageExecutor;
        _imageDownloader = imageDownloader;
    }

    public async Task<AnalysisResponseDto> AnalyzePhotoAsync(AnalysisRequestDto request)
    {
        var imageRequest = await _db.CreateImageRequestAsync(request.PhotoUrl);

        var imageBytes = await _stageExecutor.ExecuteAsync(
            imageRequest,
            ProcessingStageEnum.FileDownloaded,
            async () =>
            {
                var bytes = await _imageDownloader.DownloadAsync(request.PhotoUrl);
                var localPath = await _fileStorageService.SaveImageAsync(bytes, request.PhotoUrl);
                await _db.SaveLocalImagePath(imageRequest, localPath);
                return bytes;
            });

        var gigaChatFileId = await _stageExecutor.ExecuteAsync(
            imageRequest,
            ProcessingStageEnum.FileUploadedInGigaChat,
            async () =>
            {
                var gigaChatFileId = await _gigaChatService.UploadFileAsync(imageBytes);
                await _db.SaveGigaChatFileId(imageRequest, gigaChatFileId);
                return gigaChatFileId;
            });

        var detectedItems = await _stageExecutor.ExecuteAsync(
            imageRequest,
            ProcessingStageEnum.ObjectsDetected,
            async () =>
            {
                var gigaChatResponse = await _gigaChatService.AnalyzeMainItemsAsync(gigaChatFileId);
                await _db.SaveNeuralResponseAsync(imageRequest.Id, "objects", gigaChatResponse);

                var detectedItems = _parser.ParseMainItemsResponse(gigaChatResponse);
                await _db.SaveDetectedObjectsAsync(imageRequest, detectedItems);

                return detectedItems;
            });

        return new AnalysisResponseDto
        {
            Id = imageRequest.Id,
            MainItems = detectedItems
        };
    }

    public async Task<MaterialsResponseDto> ConfirmMaterialsAsync(MaterialsRequestDto request)
    {
        var imageRequest = await _db.GetImageRequestAsync(request.Id) ?? throw new Exception($"Запись {request.Id} не найдена");
        var gigaChatFileId = imageRequest.GigaChatFileId ?? throw new Exception($"ID загруженного изображения для запроса {request.Id} отсутствует");

        var items = await _stageExecutor.ExecuteAsync(
            imageRequest,
            ProcessingStageEnum.MaterialsDetected,
            async () =>
            {
                var response = await _gigaChatService.AnalyzeMaterialsAsync(gigaChatFileId, request.ItemNames);
                await _db.SaveNeuralResponseAsync(imageRequest.Id, "materials", response);

                var items = _parser.ParseMaterialsResponse(response);
                await _db.UpdateMaterialsAsync(imageRequest, items);

                return items;
            });

        return new MaterialsResponseDto
        {
            Id = imageRequest.Id,
            Items = items
        };
    }
}
