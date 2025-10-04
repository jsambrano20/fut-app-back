using Futfinder.Domain.Dto;
using Futfinder.Domain.Entities;

public static class UsuarioExtensions
{
    public static UsuarioResponseDto ToResponseDto(this Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Provider = usuario.Provider,
            ProviderUserId = usuario.ProviderUserId,
            Email = usuario.Email,
            Nome = usuario.Nome,
            Ativo = usuario.Ativo
        };
    }

    public static Usuario ToEntity(this UsuarioRequestDto dto)
    {
        return new Usuario
        {
            Provider = dto.Provider,
            ProviderUserId = dto.ProviderUserId,
            Email = dto.Email,
            Nome = dto.Nome,
            Ativo = dto.Ativo
        };
    }
}
