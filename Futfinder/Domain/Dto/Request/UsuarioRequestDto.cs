using System.ComponentModel.DataAnnotations;

namespace Futfinder.Domain.Dto
{
    public class UsuarioRequestDto
    {
        [Required]
        [StringLength(50)]
        public string Provider { get; set; }

        [Required]
        [StringLength(200)]
        public string ProviderUserId { get; set; }

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(150)]
        public string Nome { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
