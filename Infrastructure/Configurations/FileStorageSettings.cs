namespace Infrastructure.Configurations
{
    public class FileStorageSettings
    {
        public string BaseUploadPath { get; set; } = "uploads";
        public string CatalogItemsPath { get; set; } = "catalog-items";
        public string AttachmentsPath { get; set; } = "attachments";
        public string DocumentsPath { get; set; } = "documents";
        public string TempPath { get; set; } = "temp";
        public int MaxFileSizeMB { get; set; } = 10;
        public string AllowedImageExtensions { get; set; } = ".jpg,.jpeg,.png,.gif,.webp";
        public string AllowedDocumentExtensions { get; set; } = ".pdf,.doc,.docx,.xls,.xlsx,.txt";
        public bool GenerateThumbnails { get; set; } = true;
        public int ThumbnailWidth { get; set; } = 200;
        public int ThumbnailHeight { get; set; } = 200;

        public string GetCatalogItemsFullPath(string baseDirectory)
        {
            return Path.Combine(baseDirectory, BaseUploadPath, CatalogItemsPath);
        }

        public string GetAttachmentsFullPath(string baseDirectory)
        {
            return Path.Combine(baseDirectory, BaseUploadPath, AttachmentsPath);
        }

        public string GetDocumentsFullPath(string baseDirectory)
        {
            return Path.Combine(baseDirectory, BaseUploadPath, DocumentsPath);
        }

        public string GetTempFullPath(string baseDirectory)
        {
            return Path.Combine(baseDirectory, BaseUploadPath, TempPath);
        }

        public string[] GetAllowedImageExtensionsArray()
        {
            return AllowedImageExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLowerInvariant())
                .ToArray();
        }

        public string[] GetAllowedDocumentExtensionsArray()
        {
            return AllowedDocumentExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLowerInvariant())
                .ToArray();
        }

        public long GetMaxFileSizeBytes()
        {
            return MaxFileSizeMB * 1024L * 1024L;
        }
    }
}

