using System;

namespace Futfinder.Domain.Dto
{
    public class UsuarioResponseDto
    {
        public Guid Id { get; set; }
        public string Provider { get; set; }
        public string ProviderUserId { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public bool Ativo { get; set; }
    }
}
