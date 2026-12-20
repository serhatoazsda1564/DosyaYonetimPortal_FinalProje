
namespace DosyaYonetimPortal.ViewModels
{
    public class AdminUsersViewModel
    {
        public string? SearchTerm { get; set; }

        public int TotalUsers { get; set; }

        public List<AdminUserItemViewModel> Users { get; set; }
            = new List<AdminUserItemViewModel>();
    }
}
