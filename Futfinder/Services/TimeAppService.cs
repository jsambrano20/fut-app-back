using Futfinder.Core.Entities;
using Futfinder.Domain.Entities;
using Futfinder.Infra.Data;
using Futfinder.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Futfinder.Services
{
    public class TimeAppService : AppService<Time, Guid>, ITimeAppService
    {
        public TimeAppService(AppDbContext context) : base(context)
        {
        }

    }
}
