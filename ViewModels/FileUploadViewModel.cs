using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DosyaYonetimPortal.ViewModels
{
    public class FileUploadViewModel
    {
        [Required(ErrorMessage = "Lütfen bir dosya seçin.")]
        public IFormFile? UploadedFile { get; set; }

        public int? FolderId { get; set; }

        public List<FolderOptionViewModel> Folders { get; set; } = new();
    }
}
