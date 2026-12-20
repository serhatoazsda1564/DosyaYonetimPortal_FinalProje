
using System;
using System.Collections.Generic;

namespace DosyaYonetimPortal.ViewModels
{
    public class AdminAllFilesViewModel
    {
        public int TotalFiles { get; set; }

        public List<AdminFileItemViewModel> Files { get; set; }
            = new List<AdminFileItemViewModel>();
    }

    public class AdminFileItemViewModel
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FolderName { get; set; } = string.Empty;
        public long Size { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
