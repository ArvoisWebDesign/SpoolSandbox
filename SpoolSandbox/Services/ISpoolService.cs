using SpoolSandbox.Data;

namespace SpoolSandbox.Services
{
    public interface ISpoolService
    {
        Task<Spool> GetSpoolAsync(int id);
        Task<List<Spool>> GetSpoolsAsync();
        Task AddSpoolAsync(Spool spool);
        Task UpdateSpoolAsync(Spool spool);
        Task DeleteSpoolAsync(int id);
        Task<Nature> GetNatureAsync(int id);
    }
}
