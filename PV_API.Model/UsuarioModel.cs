using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.Model
{
    public class UsuarioModel
    {
        public int id { get; set; }

        public string? usuario { get; set; }

        public string? contrasenaEncriptada { get; set; }

        public string? rol { get; set; }
    }
}
