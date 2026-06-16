using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.DTOs.Usuario
{
    public class UsuarioDTO
    {
        public int id { get; set; }

        public string? usuario { get; set; }

        public string? contraseña { get; set; }

        public string? rol { get; set; }
    }
}
