namespace DosyaYonetimPortal.ViewModels
{
    public class FileItemViewModel
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string FolderName { get; set; } = "Ana Klasör";
        public long Size { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
