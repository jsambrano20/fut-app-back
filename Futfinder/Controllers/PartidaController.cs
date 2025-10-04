using Futfinder.Domain.Dto;
using Futfinder.Core.Entities;
using Futfinder.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Futfinder.Domain.Extensions;

namespace Futfinder.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidaController : ControllerBase
    {
        private readonly IAppService<Partida, Guid> _appService;

        public PartidaController(IAppService<Partida, Guid> appService)
        {
            _appService = appService;
        }

        // GET: api/partida
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartidaResponseDto>>> GetPartidas()
        {
            var partidas = await _appService.GetAllAsync();
            var partidasDto = partidas.Select(p => p.ToResponseDto());
            return Ok(partidasDto);
        }

        // GET: api/partida/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PartidaResponseDto>> GetPartida(Guid id)
        {
            var partida = await _appService.GetByIdAsync(id);
            if (partida == null)
                return NotFound();

            return Ok(partida.ToResponseDto());
        }

        // POST: api/partida
        [HttpPost]
        public async Task<ActionResult<PartidaResponseDto>> AddPartida(PartidaRequestDto dto)
        {
            var partida = dto.ToEntity();
            await _appService.AddAsync(partida);
            return CreatedAtAction(nameof(GetPartida), new { id = partida.Id }, partida.ToResponseDto());
        }

        // PUT: api/partida/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePartida(Guid id, PartidaRequestDto dto)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            var partida = await _appService.GetByIdAsync(id);
            if (partida == null)
                return NotFound();

            // atualizar campos
            partida.MandanteId = dto.MandanteId;
            partida.VisitanteId = dto.VisitanteId;
            partida.DataPartida = dto.DataPartida;
            partida.Ocorreu = dto.Ocorreu;
            partida.Local = dto.Local;
            partida.PlacarMandante = dto.PlacarMandante;
            partida.PlacarVisitante = dto.PlacarVisitante;

            await _appService.UpdateAsync(partida);
            return NoContent();
        }

        // DELETE: api/partida/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePartida(Guid id)
        {
            var partida = await _appService.GetByIdAsync(id);
            if (partida == null)
                return NotFound();

            await _appService.DeleteAsync(id);
            return NoContent();
        }
    }
}
