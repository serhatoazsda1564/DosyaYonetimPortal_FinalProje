
using DosyaYonetimPortal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DosyaYonetimPortal.Repositories.Interfaces
{
    public interface IFileRepository
    {
        
        Task<List<StoredFile>> GetUserFilesAsync(string userId);

        Task<List<StoredFile>> GetAllFilesAsync();

        Task<StoredFile?> GetByIdAsync(int id, string userId);

        Task<StoredFile?> GetByIdForAdminAsync(int id);

        Task AddAsync(StoredFile file);
        Task DeleteAsync(StoredFile file);
        Task SaveChangesAsync();
    }

    public interface IFolderRepository
    {
        Task<List<Folder>> GetUserFoldersAsync(string userId);
        Task<Folder?> GetByIdAsync(int id, string userId);
        Task AddAsync(Folder folder);
        Task DeleteAsync(Folder folder);
        Task SaveChangesAsync();
    }
}
