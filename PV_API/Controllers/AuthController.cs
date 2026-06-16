using Microsoft.AspNetCore.Mvc;
using PV_API.Data.Interface;
using PV_API.DTOs.Auth;

namespace PV_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthRepository authRepository) : ControllerBase
    {
        private readonly IAuthRepository _authRepository = authRepository;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { exito = false, mensaje = "Datos inválidos." });

            try
            {
                var token = await _authRepository.Login(login);

                return Ok(new { exito = true, mensaje = "Inicio de sesión exitoso.", token });
            }
            catch (Exception)
            {
                return Unauthorized(new { exito = false, mensaje = "Usuario o contraseña incorrectos." });
            }
        }
    }
}