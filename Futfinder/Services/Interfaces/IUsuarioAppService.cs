using Futfinder.Domain.Entities;

namespace Futfinder.Services.Interfaces
{
    public interface IUsuarioAppService : IAppService<Usuario, Guid>
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<bool> AtivarUsuarioAsync(Guid id);
        Task<bool> DesativarUsuarioAsync(Guid id);
        Task<Usuario?> AutenticarAsync(string email, string providerId);
    }
}
