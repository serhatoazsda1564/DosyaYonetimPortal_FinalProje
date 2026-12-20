using DosyaYonetimPortal.Data;
using DosyaYonetimPortal.Models;
using DosyaYonetimPortal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortal.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        private readonly ApplicationDbContext _context;

        public FolderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Folder>> GetUserFoldersAsync(string userId)
        {
            return await _context.Folders
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

        public async Task<Folder?> GetByIdAsync(int id, string userId)
        {
            return await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        }

        public async Task AddAsync(Folder folder)
        {
            await _context.Folders.AddAsync(folder);
        }

        public async Task DeleteAsync(Folder folder)
        {
            _context.Folders.Remove(folder);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}