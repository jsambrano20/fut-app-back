using Futfinder.Core.Entities;
using Futfinder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Futfinder.Infra.Data.Configurations
{
    public class DbEntitiesConfiguration : IEntityTypeConfiguration<Time>,
                                           IEntityTypeConfiguration<Partida>,
                                           IEntityTypeConfiguration<Usuario>
    {
        // Configuração da entidade Time
        void IEntityTypeConfiguration<Time>.Configure(EntityTypeBuilder<Time> builder)
        {
            builder.ToTable("time");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Nome).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Localidade).IsRequired().HasMaxLength(150);
            builder.Property(t => t.Escudo).HasColumnType("text"); // Base64 grande
        }

        // Configuração da entidade Partida
        void IEntityTypeConfiguration<Partida>.Configure(EntityTypeBuilder<Partida> builder)
        {
            builder.ToTable("partida");
            builder.HasKey(p => p.Id);

            builder.HasOne(p => p.Mandante)
                   .WithMany()
                   .HasForeignKey(p => p.MandanteId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Visitante)
                   .WithMany()
                   .HasForeignKey(p => p.VisitanteId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.DataPartida).IsRequired();
            builder.Property(p => p.Ocorreu).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.Local).HasMaxLength(150);
            builder.Property(p => p.PlacarMandante);
            builder.Property(p => p.PlacarVisitante);
        }

        // Configuração da entidade Usuario
        void IEntityTypeConfiguration<Usuario>.Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuario");
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Provider).IsRequired().HasMaxLength(50);
            builder.Property(u => u.ProviderUserId).IsRequired().HasMaxLength(200);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
            builder.Property(u => u.Nome).HasMaxLength(150);
            builder.Property(u => u.Ativo).IsRequired().HasDefaultValue(true);
        }
    }
}
