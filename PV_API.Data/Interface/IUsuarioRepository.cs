using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PV_API.DTOs.Usuario;

namespace PV_API.Data.Interface
{
    public interface IUsuarioRepository
    {
        public Task<int> PostUsuario(UsuarioCreateDTO usuario);

        public Task<int> PostUsuarioCliente(UsuarioCreateClienteDTO usuario);
    }
}
