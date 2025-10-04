using Futfinder.Core.Entities;
using Futfinder.Domain.Entities;
using Futfinder.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Futfinder.Infra.Data.Configurations;

namespace Futfinder.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Time> Times { get; set; }
        public DbSet<Partida> Partidas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration<Time>(new DbEntitiesConfiguration());
            modelBuilder.ApplyConfiguration<Partida>(new DbEntitiesConfiguration());
            modelBuilder.ApplyConfiguration<Usuario>(new DbEntitiesConfiguration());
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreatedAt = DateTime.UtcNow;

                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
