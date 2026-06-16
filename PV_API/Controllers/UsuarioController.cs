using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PV_API.Data.Interface;
using PV_API.DTOs.Usuario;

namespace PV_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "admin,empleado")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        [HttpPost("PostUsuario")]
        public async Task<ActionResult<object>> PostUsuario([FromBody] UsuarioCreateDTO usuario)
        {
            try
            {
                var nuevoUsuario = await _usuarioRepository.PostUsuario(usuario);
                return Ok(new { exito = true, mensaje = "Usuario creado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }

        [HttpPost("PostUsuarioCliente")]
        public async Task<ActionResult<object>> PostUsuarioCliente([FromBody] UsuarioCreateClienteDTO usuario)
        {
            try
            {
                var nuevoUsuario = await _usuarioRepository.PostUsuarioCliente(usuario);
                return Ok(new { exito = true, mensaje = "Usuario creado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }
    }
}