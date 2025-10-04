using Futfinder.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Futfinder.Core.Entities
{
    [Table("partidas")]
    public class Partida : BaseEntity
    {
        [Required]
        [Column("mandante_id")]
        public Guid MandanteId { get; set; }

        [Required]
        [Column("visitante_id")]
        public Guid VisitanteId { get; set; }

        [Required]
        [Column("data_partida")]
        public DateTime DataPartida { get; set; }

        [Required]
        [Column("ocorreu")]
        public bool Ocorreu { get; set; } = false;

        [Column("local", TypeName = "varchar(150)")]
        [StringLength(150)]
        public string Local { get; set; }

        [Column("placar_mandante")]
        public int? PlacarMandante { get; set; }

        [Column("placar_visitante")]
        public int? PlacarVisitante { get; set; }

        [ForeignKey(nameof(MandanteId))]
        public Time Mandante { get; set; }

        [ForeignKey(nameof(VisitanteId))]
        public Time Visitante { get; set; }
    }
}
