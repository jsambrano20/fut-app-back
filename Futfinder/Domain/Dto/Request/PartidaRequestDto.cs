using System;
using System.ComponentModel.DataAnnotations;

namespace Futfinder.Domain.Dto
{
    public class PartidaRequestDto
    {
        [Required]
        public Guid MandanteId { get; set; }

        [Required]
        public Guid VisitanteId { get; set; }

        [Required]
        public DateTime DataPartida { get; set; }

        public bool Ocorreu { get; set; } = false;

        [StringLength(150)]
        public string Local { get; set; }

        public int? PlacarMandante { get; set; }
        public int? PlacarVisitante { get; set; }
    }
}
