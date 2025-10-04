using Futfinder.Domain.Dto;
using Futfinder.Domain.Entities;
using Futfinder.Domain.Extensions;
using Futfinder.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Futfinder.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        private readonly ITimeAppService _timeService;

        public TimeController(ITimeAppService timeService)
        {
            _timeService = timeService;
        }

        // GET: api/time
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TimeResponseDto>>> GetTimes()
        {
            var times = await _timeService.GetAllAsync();
            var timesDto = times.Select(t => t.ToResponseDto());
            return Ok(timesDto);
        }

        // GET: api/time/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TimeResponseDto>> GetTime(Guid id)
        {
            var time = await _timeService.GetByIdAsync(id);
            if (time == null)
                return NotFound();

            return Ok(time.ToResponseDto());
        }

        // POST: api/time
        [HttpPost]
        public async Task<ActionResult<TimeResponseDto>> AddTime(TimeRequestDto dto)
        {
            var time = dto.ToEntity();
            await _timeService.AddAsync(time);
            return CreatedAtAction(nameof(GetTime), new { id = time.Id }, time.ToResponseDto());
        }

        // PUT: api/time/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTime(Guid id, TimeRequestDto dto)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            var time = await _timeService.GetByIdAsync(id);
            if (time == null)
                return NotFound();

            // atualizar campos
            time.Nome = dto.Nome;
            time.Localidade = dto.Localidade;
            time.Escudo = dto.Escudo;
            time.UsuarioId = dto.UsuarioId;

            await _timeService.UpdateAsync(time);
            return NoContent();
        }

        // DELETE: api/time/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTime(Guid id)
        {
            var time = await _timeService.GetByIdAsync(id);
            if (time == null)
                return NotFound();

            await _timeService.DeleteAsync(id);
            return NoContent();
        }
    }
}
