using Futfinder.Domain.Common;
using Futfinder.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Futfinder.Core.Entities
{
    [Table("times")]
    public class Time : BaseEntity
    {
        [Required]
        [StringLength(100)]
        [Column("nome", TypeName = "varchar(100)")]
        public string Nome { get; set; }

        [Required]
        [StringLength(150)]
        [Column("localidade", TypeName = "varchar(150)")]
        public string Localidade { get; set; }

        [Column("escudo", TypeName = "bytea")]
        public byte[] Escudo { get; set; }

        [Required]
        [Column("usuario_id")]
        public Guid UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario Usuario { get; set; }
    }
}
