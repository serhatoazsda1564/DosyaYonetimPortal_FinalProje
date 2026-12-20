using DosyaYonetimPortal.Models;
using DosyaYonetimPortal.ViewModels;
using DosyaYonetimPortal.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetimPortal.Controllers
{
    [Authorize]
    public class FoldersController : Controller
    {
        private readonly IFolderRepository _folderRepository;
        private readonly IFileRepository _fileRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public FoldersController(
            IFolderRepository folderRepository,
            IFileRepository fileRepository,
            UserManager<ApplicationUser> userManager)
        {
            _folderRepository = folderRepository;
            _fileRepository = fileRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var folders = await _folderRepository.GetUserFoldersAsync(userId);
            var model = new FolderListViewModel
            {
                Folders = folders.Select(folder => new FolderItemViewModel
                {
                    Id = folder.Id,
                    Name = folder.Name,
                    CreatedAt = folder.CreatedAt
                }).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FolderCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var newFolder = new Folder
            {
                Name = model.Name,
                UserId = userId
            };

            await _folderRepository.AddAsync(newFolder);
            await _folderRepository.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var folder = await _folderRepository.GetByIdAsync(id, userId);

            if (folder == null)
                return NotFound();

            var folders = await _folderRepository.GetUserFoldersAsync(userId);
            var files = await _fileRepository.GetUserFilesAsync(userId);

            bool hasSubFolders = folders.Any(f => f.ParentFolderId == id);
            bool hasFiles = files.Any(f => f.FolderId == id);

            if (hasSubFolders || hasFiles)
            {
                TempData["FolderError"] = "İçinde dosya veya alt klasör bulunan klasör silinemez.";
                return RedirectToAction(nameof(Index));
            }

            await _folderRepository.DeleteAsync(folder);
            await _folderRepository.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}