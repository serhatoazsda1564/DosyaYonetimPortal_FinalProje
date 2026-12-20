    using DosyaYonetimPortal.Hubs;
    using DosyaYonetimPortal.Models;
    using DosyaYonetimPortal.ViewModels;
    using DosyaYonetimPortal.Repositories.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;

    namespace DosyaYonetimPortal.Controllers
    {
        [Authorize]
        public class FilesController : Controller
        {
            private readonly IFileRepository _fileRepository;
            private readonly IFolderRepository _folderRepository;
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly IWebHostEnvironment _environment;
            private readonly IHubContext<AdminHub> _hubContext;

            public FilesController(
                IFileRepository fileRepository,
                IFolderRepository folderRepository,
                UserManager<ApplicationUser> userManager,
                IWebHostEnvironment environment,
                IHubContext<AdminHub> hubContext)
            {
                _fileRepository = fileRepository;
                _folderRepository = folderRepository;
                _userManager = userManager;
                _environment = environment;
                _hubContext = hubContext;
            }

            public async Task<IActionResult> Index()
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var files = await _fileRepository.GetUserFilesAsync(userId);
                var model = new FileListViewModel
                {
                    Files = files.Select(file => new FileItemViewModel
                    {
                        Id = file.Id,
                        OriginalFileName = file.OriginalFileName,
                        FolderName = file.Folder?.Name ?? "Ana Klasör",
                        Size = file.Size,
                        UploadedAt = file.UploadedAt
                    }).ToList()
                };

                return View(model);
            }

            [HttpGet]
            public async Task<IActionResult> Search(string term = "")
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var files = await _fileRepository.GetUserFilesAsync(userId);

                var results = files
                    .Where(f => string.IsNullOrWhiteSpace(term) ||
                        f.OriginalFileName.Contains(
                            term,
                            StringComparison.OrdinalIgnoreCase))
                    .Select(f => new
                    {
                        f.Id,
                        f.OriginalFileName,
                        FolderName = f.Folder?.Name ?? "Ana Klasör",
                        f.Size,
                        UploadedAt = f.UploadedAt.ToString("dd.MM.yyyy HH:mm")
                    })
                    .ToList();

                return Json(results);
            }

            [HttpGet]
            public async Task<IActionResult> Upload()
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var folders = await _folderRepository.GetUserFoldersAsync(userId);
                var model = new FileUploadViewModel
                {
                    Folders = folders.Select(folder => new FolderOptionViewModel
                    {
                        Id = folder.Id,
                        Name = folder.Name
                    }).ToList()
                };

                return View(model);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Upload(FileUploadViewModel model)
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var userFolders = await _folderRepository.GetUserFoldersAsync(userId);
                model.Folders = userFolders.Select(folder => new FolderOptionViewModel
                {
                    Id = folder.Id,
                    Name = folder.Name
                }).ToList();

                if (model.UploadedFile == null || model.UploadedFile.Length == 0)
                {
                    ModelState.AddModelError(nameof(model.UploadedFile), "Lütfen bir dosya seçin.");
                    return View(model);
                }

                if (model.UploadedFile.Length > 50 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.UploadedFile), "Dosya boyutu en fazla 50 MB olabilir.");
                    return View(model);
                }

                if (!ModelState.IsValid)
                    return View(model);

                if (model.FolderId.HasValue)
                {
                    var selectedFolder = await _folderRepository.GetByIdAsync(
                        model.FolderId.Value, userId);

                    if (selectedFolder == null)
                    {
                        ModelState.AddModelError("", "Geçersiz klasör seçimi.");
                        return View(model);
                    }
                }

                var uploadedFile = model.UploadedFile;
                var originalFileName = Path.GetFileName(uploadedFile.FileName);
                var storedFileName = Guid.NewGuid().ToString("N");

                var uploadFolder = Path.Combine(
                    _environment.ContentRootPath,
                    "App_Data",
                    "Uploads");

                Directory.CreateDirectory(uploadFolder);

                var filePath = Path.Combine(uploadFolder, storedFileName);

                await using (var stream = new FileStream(filePath, FileMode.CreateNew))
                {
                    await uploadedFile.CopyToAsync(stream);
                }

                var file = new StoredFile
                {
                    OriginalFileName = originalFileName,
                    StoredFileName = storedFileName,
                    ContentType = string.IsNullOrWhiteSpace(uploadedFile.ContentType)
                        ? "application/octet-stream"
                        : uploadedFile.ContentType,
                    Size = uploadedFile.Length,
                    UserId = userId,
                    FolderId = model.FolderId
                };

                await _fileRepository.AddAsync(file);
                await _fileRepository.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync(
                    "FileUploaded",
                    new
                    {
                        UserName = User.Identity?.Name,
                        FileName = originalFileName,
                        UploadedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
                    });

                return RedirectToAction(nameof(Index));
            }

            public async Task<IActionResult> Download(int id)
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var file = await _fileRepository.GetByIdAsync(id, userId);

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

                return PhysicalFile(filePath, contentType, file.OriginalFileName);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Delete(int id)
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                var file = await _fileRepository.GetByIdAsync(id, userId);

                if (file == null)
                    return NotFound();

                await _fileRepository.DeleteAsync(file);
                await _fileRepository.SaveChangesAsync();

                var uploadFolder = Path.Combine(
                    _environment.ContentRootPath,
                    "App_Data",
                    "Uploads");

                var safeStoredFileName = Path.GetFileName(file.StoredFileName);
                var filePath = Path.Combine(uploadFolder, safeStoredFileName);

                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                return RedirectToAction(nameof(Index));
            }
        }
    }