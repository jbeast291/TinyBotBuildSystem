
using Core;
using Microsoft.Extensions.Options;
using SharpSevenZip;

namespace GaryBotServer.Steps;

public sealed class CompressFolderStep(IOptions<PathOptions> pathOptions, IOptions<UploadOptions> uploadOptions, WorkspaceManager workspace) : IBuildStep
{
    public string Name => "Compress folders";
    
    public async Task ExecuteAsync(BuildRequest request, CancellationToken ct)
    {
        request.Status = "Compressing folders";
        foreach (var folder in uploadOptions.Value.FolderNames)
        {
            ct.ThrowIfCancellationRequested();

            var fullFolderPath = Path.Combine(pathOptions.Value.BuildOutputPath, folder);
            var zipFilePath = workspace.CompressFilePath(folder, request, out string fileName);

            request.Status = $"Compressing folder: {folder}";
            Console.WriteLine($"Compressing folder '{folder}' ({fullFolderPath})");

            var compressor = new SharpSevenZipCompressor
            {
                ArchiveFormat = OutArchiveFormat.SevenZip,
                CompressionMethod = CompressionMethod.Lzma2,
                CompressionLevel = CompressionLevel.Fast
            };
            compressor.CustomParameters.Add("mt", "on");
            await compressor.CompressDirectoryAsync(fullFolderPath, zipFilePath);

            request.UploadLinkUrls.Add(uploadOptions.Value.uploadUrl + "/" + fileName);
        }

    }
}