using System;

namespace Futfinder.Domain.Dto
{
    public class PartidaResponseDto
    {
        public Guid Id { get; set; }
        public Guid MandanteId { get; set; }
        public Guid VisitanteId { get; set; }
        public DateTime DataPartida { get; set; }
        public bool Ocorreu { get; set; }
        public string Local { get; set; }
        public int? PlacarMandante { get; set; }
        public int? PlacarVisitante { get; set; }
        public string MandanteNome { get; set; }
        public string VisitanteNome { get; set; }
    }
}
