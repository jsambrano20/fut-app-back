using System;
using System.ComponentModel.DataAnnotations;

namespace Futfinder.Domain.Dto
{
    public class TimeRequestDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required]
        [StringLength(150)]
        public string Localidade { get; set; }

        public byte[] Escudo { get; set; }

        [Required]
        public Guid UsuarioId { get; set; }
    }
}
