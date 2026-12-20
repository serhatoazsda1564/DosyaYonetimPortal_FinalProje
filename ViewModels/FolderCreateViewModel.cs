using System.ComponentModel.DataAnnotations;

namespace DosyaYonetimPortal.ViewModels
{
    public class FolderCreateViewModel
    {
        [Required(ErrorMessage = "Klasör adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Klasör adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
    }
}
