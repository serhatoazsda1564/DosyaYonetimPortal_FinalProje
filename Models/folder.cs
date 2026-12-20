using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DosyaYonetimPortal.Models
{
    public class Folder
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public int? ParentFolderId { get; set; }

        [ForeignKey("ParentFolderId")]
        public Folder? ParentFolder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}