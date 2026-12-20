
namespace DosyaYonetimPortal.ViewModels
{
    public class AdminUserItemViewModel
    {
        public string Id { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool EmailConfirmed { get; set; }
    }
}
