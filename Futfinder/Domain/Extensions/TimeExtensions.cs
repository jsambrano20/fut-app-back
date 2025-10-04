using Futfinder.Core.Entities;
using Futfinder.Domain.Entities;
using Futfinder.Domain.Dto;

namespace Futfinder.Domain.Extensions
{
    public static class TimeExtensions
    {
        public static TimeResponseDto ToResponseDto(this Time time)
        {
            return new TimeResponseDto
            {
                Id = time.Id,
                Nome = time.Nome,
                Localidade = time.Localidade,
                Escudo = time.Escudo,
                UsuarioId = time.UsuarioId,
                UsuarioEmail = time.Usuario?.Email,
                UsuarioNome = time.Usuario?.Nome
            };
        }

        public static Time ToEntity(this TimeRequestDto dto)
        {
            return new Time
            {
                Nome = dto.Nome,
                Localidade = dto.Localidade,
                Escudo = dto.Escudo,
                UsuarioId = dto.UsuarioId
            };
        }
    }
}
