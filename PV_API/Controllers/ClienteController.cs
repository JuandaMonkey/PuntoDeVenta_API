using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PV_API.Data.Interface;
using PV_API.DTOs.Cliente;
using PV_API.Model;

namespace PV_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "admin,empleado")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteController(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        [HttpGet("GetClientes")]
        public async Task<ActionResult<object>> GetClientes()
        {
            try
            {
                var clientes = await _clienteRepository.GetClientes();
                return Ok(new { exito = true, data = clientes, mensaje = "Clientes obtenidos correctamente.", total = clientes.Count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }

        [HttpGet("GetClientePorClave")]
        public async Task<ActionResult<object>> GetClientePorClave([FromQuery] ClienteFilterDTO filter)
        {
            try
            {
                var cliente = await _clienteRepository.GetClientePorClave(filter);
                return Ok(new { exito = true, data = cliente, mensaje = "Cliente obtenido correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }

        [HttpPost("PostCliente")]
        public async Task<ActionResult<object>> PostCliente([FromBody] ClienteCreateDTO cliente)
        {
            try
            {
                var nuevoCliente = await _clienteRepository.PostCliente(cliente);
                return Ok(new { exito = true, data = nuevoCliente, mensaje = "Cliente creado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }
        
        [HttpDelete("DeleteCliente")]
        public async Task<ActionResult<object>> DeleteCliente([FromBody] ClienteDeleteDTO cliente)
        {
            try
            {
                var clienteEliminado = await _clienteRepository.DeleteCliente(cliente);
                return Ok(new { exito = true, data = clienteEliminado, mensaje = "Cliente eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { exito = false, mensaje = ex.Message });
            }
        }
    }
}