using System;

namespace Futfinder.Domain.Dto
{
    public class TimeResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Localidade { get; set; }
        public byte[] Escudo { get; set; }
        public Guid UsuarioId { get; set; }
        public string UsuarioEmail { get; set; }
        public string UsuarioNome { get; set; }
    }
}
