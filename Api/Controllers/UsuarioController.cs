using Aplicacion.DTOs.User;
using Aplicacion.UseCases.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly RegistrarUsuarioUseCase _registrarUsuario;
        private readonly LoginUsuarioUseCase _loginUsuario;
        private readonly ActualizarPerfilUseCase _actualizarPerfil;

        public UsuarioController(
            RegistrarUsuarioUseCase registrarUsuario,
            LoginUsuarioUseCase loginUsuario,
            ActualizarPerfilUseCase actualizarPerfil)
        {
            _registrarUsuario = registrarUsuario;
            _loginUsuario = loginUsuario;
            _actualizarPerfil = actualizarPerfil;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UserCreateDTO dto)
        {
            var result = await _registrarUsuario.Ejecutar(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            var token = await _loginUsuario.Ejecutar(dto);
            return Ok(new { Token = token });
        }

        [HttpPut("actualizar/{id}")]
        public async Task<IActionResult> Actualizar(Guid id, [FromForm] string nombreCompleto, IFormFile? imagen)
        {
            await _actualizarPerfil.Ejecutar(id, nombreCompleto, imagen);
            return Ok(new { mensaje = "Perfil actualizado correctamente" });
        }
    }
}
