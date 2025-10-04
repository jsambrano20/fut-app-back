using Futfinder.Core.Entities;
using Futfinder.Domain.Entities;
using Futfinder.Infra.Data;
using Futfinder.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Futfinder.Services
{
    public class PartidaAppService : AppService<Partida, Guid>, IPartidaAppService
    {
        public PartidaAppService(AppDbContext context) : base(context)
        {
        }

    }
}
