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
        private readonly ListarUsuariosUseCase _listarUsuarios;

        public UsuarioController(
            RegistrarUsuarioUseCase registrarUsuario,
            LoginUsuarioUseCase loginUsuario,
            ActualizarPerfilUseCase actualizarPerfil,
            ListarUsuariosUseCase listarUsuarios)
        {
            _registrarUsuario = registrarUsuario;
            _loginUsuario = loginUsuario;
            _actualizarPerfil = actualizarPerfil;
            _listarUsuarios = listarUsuarios;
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
        public async Task<IActionResult> Actualizar(Guid id, [FromForm] string nombres, string apellidos, string email, string telefono, IFormFile? imagen)
        {
            await _actualizarPerfil.Ejecutar(id, nombres, apellidos, email, telefono, imagen);
            return Ok(new { mensaje = "Perfil actualizado correctamente" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _listarUsuarios.Ejecutar();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var usuario = await _listarUsuarios.EjecutarPorId(id);
            return Ok(usuario);
        }
    }
}
