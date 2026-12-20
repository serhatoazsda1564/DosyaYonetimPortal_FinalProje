
using DosyaYonetimPortal.Data;
using DosyaYonetimPortal.Models;
using DosyaYonetimPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortal.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly ApplicationDbContext _context;

        public FileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Sadece ilgili kullanıcının dosyalarını getirir.
        public async Task<List<StoredFile>> GetUserFilesAsync(string userId)
        {
            return await _context.StoredFiles
                .Include(f => f.Folder)
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }


        public async Task<List<StoredFile>> GetAllFilesAsync()
        {
            return await _context.StoredFiles
                .Include(f => f.User)
                .Include(f => f.Folder)
                .OrderByDescending(f => f.UploadedAt)
                .ToListAsync();
        }

        public async Task<StoredFile?> GetByIdAsync(int id, string userId)
        {
            return await _context.StoredFiles
                .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        }

        
        public async Task<StoredFile?> GetByIdForAdminAsync(int id)
        {
            return await _context.StoredFiles
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddAsync(StoredFile file)
        {
            await _context.StoredFiles.AddAsync(file);
        }

        public async Task DeleteAsync(StoredFile file)
        {
            _context.StoredFiles.Remove(file);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
