using Futfinder.Domain.Dto;
using Futfinder.Domain.Entities;
using Futfinder.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Futfinder.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioAppService _usuarioAppService;

        public UsuarioController(IUsuarioAppService usuarioAppService)
        {
            _usuarioAppService = usuarioAppService;
        }

        // GET: api/usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetUsuarios()
        {
            var usuarios = await _usuarioAppService.GetAllAsync();
            var usuariosDto = usuarios.Select(u => u.ToResponseDto());
            return Ok(usuariosDto);
        }

        // GET: api/usuario/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetUsuario(Guid id)
        {
            var usuario = await _usuarioAppService.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            return Ok(usuario.ToResponseDto());
        }

        // POST: api/usuario
        [HttpPost]
        public async Task<ActionResult<UsuarioResponseDto>> AddUsuario(UsuarioRequestDto dto)
        {
            var usuario = dto.ToEntity();
            await _usuarioAppService.AddAsync(usuario);
            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, usuario.ToResponseDto());
        }

        // PUT: api/usuario/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUsuario(Guid id, UsuarioRequestDto dto)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            var usuario = await _usuarioAppService.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            // atualizar campos
            usuario.Provider = dto.Provider;
            usuario.ProviderUserId = dto.ProviderUserId;
            usuario.Email = dto.Email;
            usuario.Nome = dto.Nome;
            usuario.Ativo = dto.Ativo;

            await _usuarioAppService.UpdateAsync(usuario);
            return NoContent();
        }

        // DELETE: api/usuario/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(Guid id)
        {
            var usuario = await _usuarioAppService.GetByIdAsync(id);
            if (usuario == null)
                return NotFound();

            await _usuarioAppService.DeleteAsync(id);
            return NoContent();
        }

        // GET: api/usuario/email/{email}
        [HttpGet("email/{email}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetByEmail(string email)
        {
            var usuario = await _usuarioAppService.GetByEmailAsync(email);
            if (usuario == null) return NotFound();
            return Ok(usuario.ToResponseDto());
        }

        [HttpPost("{id}/ativar")]
        public async Task<IActionResult> AtivarUsuario(Guid id)
        {
            var sucesso = await _usuarioAppService.AtivarUsuarioAsync(id);
            return sucesso ? Ok() : NotFound();
        }

        [HttpPost("{id}/desativar")]
        public async Task<IActionResult> DesativarUsuario(Guid id)
        {
            var sucesso = await _usuarioAppService.DesativarUsuarioAsync(id);
            return sucesso ? Ok() : NotFound();
        }

        [HttpPost("login")]
        public async Task<ActionResult<UsuarioResponseDto>> Login(string email, string providerId)
        {
            var usuario = await _usuarioAppService.AutenticarAsync(email, providerId);
            if (usuario == null) return Unauthorized();
            return Ok(usuario.ToResponseDto());
        }
    }
}
