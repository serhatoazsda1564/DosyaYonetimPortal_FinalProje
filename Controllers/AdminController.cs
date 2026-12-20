
using DosyaYonetimPortal.Data;
using DosyaYonetimPortal.Models;
using DosyaYonetimPortal.ViewModels;
using DosyaYonetimPortal.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileRepository _fileRepository;
        private readonly IWebHostEnvironment _environment;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IFileRepository fileRepository,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _fileRepository = fileRepository;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                UserCount = await _userManager.Users.CountAsync(),
                FileCount = await _context.StoredFiles.CountAsync(),
                FolderCount = await _context.Folders.CountAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Users(string? searchTerm)
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.UserName)
                .ToListAsync();

            var userList = new List<AdminUserItemViewModel>();

            foreach (var user in users)
            {
                if (!string.IsNullOrWhiteSpace(searchTerm) &&
                    !(user.UserName ?? "").Contains(
                        searchTerm, StringComparison.OrdinalIgnoreCase) &&
                    !(user.Email ?? "").Contains(
                        searchTerm, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var roles = await _userManager.GetRolesAsync(user);

                userList.Add(new AdminUserItemViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? "",
                    Role = roles.Count > 0
                        ? string.Join(", ", roles)
                        : "User",
                    EmailConfirmed = user.EmailConfirmed
                });
            }

            var model = new AdminUsersViewModel
            {
                SearchTerm = searchTerm,
                TotalUsers = await _userManager.Users.CountAsync(),
                Users = userList
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Geçersiz kullanıcı bilgisi.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                TempData["ErrorMessage"] = "Silinecek kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Users), new { searchTerm });
            }

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "Kendi yönetici hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Users), new { searchTerm });
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                TempData["ErrorMessage"] =
                    "Yönetici hesapları bu ekrandan silinemez.";

                return RedirectToAction(nameof(Users), new { searchTerm });
            }

            var hasFiles = await _context.StoredFiles
                .AnyAsync(f => f.UserId == id);

            var hasFolders = await _context.Folders
                .AnyAsync(f => f.UserId == id);

            if (hasFiles || hasFolders)
            {
                TempData["ErrorMessage"] =
                    "Bu kullanıcıya ait dosya veya klasörler bulunduğu için kullanıcı silinemedi. Önce kullanıcıya ait verileri yönetmelisiniz.";

                return RedirectToAction(nameof(Users), new { searchTerm });
            }

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    result.Errors.Select(e => e.Description)
                );
            }

            return RedirectToAction(nameof(Users), new { searchTerm });
        }

       
        public async Task<IActionResult> AllFiles(string? searchTerm)
        {
            var files = await _fileRepository.GetAllFilesAsync();

            var filteredFiles = files
                .Where(f =>
                    string.IsNullOrWhiteSpace(searchTerm) ||
                    f.OriginalFileName.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase) ||
                    (f.User?.UserName ?? "").Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase))
                .Select(f => new AdminFileItemViewModel
                {
                    Id = f.Id,
                    OriginalFileName = f.OriginalFileName,
                    UserName = f.User?.UserName ?? "Bilinmeyen kullanıcı",
                    FolderName = f.Folder?.Name ?? "Ana Klasör",
                    Size = f.Size,
                    UploadedAt = f.UploadedAt
                })
                .ToList();

            var model = new AdminAllFilesViewModel
            {
                TotalFiles = files.Count,
                Files = filteredFiles
            };

            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }

       
        public async Task<IActionResult> DownloadFile(int id)
        {
            var file = await _fileRepository.GetByIdForAdminAsync(id);

            if (file == null)
                return NotFound();

            var uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Uploads");

            var safeStoredFileName = Path.GetFileName(file.StoredFileName);
            var filePath = Path.Combine(uploadFolder, safeStoredFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;

            return PhysicalFile(
                filePath,
                contentType,
                file.OriginalFileName);
        }
    }
}
