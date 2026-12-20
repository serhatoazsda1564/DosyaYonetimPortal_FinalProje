using System;
using System.ComponentModel.DataAnnotations;

namespace DosyaYonetimPortal.Models
{
    public class StoredFile
    {
        public int Id { get; set; }
        [Required]
        public string OriginalFileName { get; set; } = string.Empty;
        [Required]
        public string StoredFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long Size { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        public int? FolderId { get; set; }
        public Folder? Folder { get; set; }
    }
}