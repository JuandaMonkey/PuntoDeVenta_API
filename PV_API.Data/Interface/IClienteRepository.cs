using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PV_API.DTOs.Cliente;

namespace PV_API.Data.Interface
{
    public interface IClienteRepository
    {
        public Task<List<ClienteDTO>> GetClientes();

        public Task<ClienteDTO> GetClientePorClave(ClienteFilterDTO filter);

        public Task<ClienteDTO> PostCliente(ClienteCreateDTO cliente);

        public Task<ClienteDTO> DeleteCliente(ClienteDeleteDTO cliente);
    }
}
