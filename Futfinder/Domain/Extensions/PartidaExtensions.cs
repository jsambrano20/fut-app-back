using Futfinder.Core.Entities;
using Futfinder.Domain.Dto;

namespace Futfinder.Domain.Extensions
{
    public static class PartidaExtensions
    {
        public static PartidaResponseDto ToResponseDto(this Partida partida)
        {
            return new PartidaResponseDto
            {
                Id = partida.Id,
                MandanteId = partida.MandanteId,
                VisitanteId = partida.VisitanteId,
                DataPartida = partida.DataPartida,
                Ocorreu = partida.Ocorreu,
                Local = partida.Local,
                PlacarMandante = partida.PlacarMandante,
                PlacarVisitante = partida.PlacarVisitante,
                MandanteNome = partida.Mandante?.Nome,
                VisitanteNome = partida.Visitante?.Nome
            };
        }

        public static Partida ToEntity(this PartidaRequestDto dto)
        {
            return new Partida
            {
                MandanteId = dto.MandanteId,
                VisitanteId = dto.VisitanteId,
                DataPartida = dto.DataPartida,
                Ocorreu = dto.Ocorreu,
                Local = dto.Local,
                PlacarMandante = dto.PlacarMandante,
                PlacarVisitante = dto.PlacarVisitante
            };
        }
    }
}
