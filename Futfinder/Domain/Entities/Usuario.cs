using Futfinder.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Futfinder.Domain.Entities
{
    [Table("usuarios")]
    public class Usuario : BaseEntity
    {
        [Required]
        [Column("provider", TypeName = "varchar(50)")]
        [StringLength(50)]
        public string Provider { get; set; } // ex: google, firebase, clerk

        [Required]
        [Column("provider_user_id", TypeName = "varchar(200)")]
        [StringLength(200)]
        public string ProviderUserId { get; set; } // id único do usuário no provedor

        [Required]
        [Column("email", TypeName = "varchar(150)")]
        [StringLength(150)]
        public string Email { get; set; }

        [Column("nome", TypeName = "varchar(150)")]
        [StringLength(150)]
        public string Nome { get; set; }

        [Column("ativo")]
        public bool Ativo { get; set; } = true;
    }
}
