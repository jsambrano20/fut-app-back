using Futfinder.Domain.Entities;
using Futfinder.Infra.Data;
using Futfinder.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Futfinder.Services
{
    public class UsuarioAppService : AppService<Usuario, Guid>, IUsuarioAppService
    {
        public UsuarioAppService(AppDbContext context) : base(context)
        {
        }

        public override async Task AddAsync(Usuario entity)
        {
            var existe = await _dbSet.AsNoTracking()
                                     .AnyAsync(u => u.Email == entity.Email);
            if (existe)
                throw new InvalidOperationException("Já existe um usuário com esse e-mail.");

            await base.AddAsync(entity);
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> AtivarUsuarioAsync(Guid id)
        {
            var usuario = await _dbSet.FindAsync(id);
            if (usuario == null) return false;

            usuario.Ativo = true;
            _dbSet.Update(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DesativarUsuarioAsync(Guid id)
        {
            var usuario = await _dbSet.FindAsync(id);
            if (usuario == null) return false;

            usuario.Ativo = false;
            _dbSet.Update(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Usuario?> AutenticarAsync(string email, string providerId)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.Email == email && u.ProviderUserId == providerId);
        }
    }
}
