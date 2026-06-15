using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.DTOs.Cliente
{
    public class ClienteDTO
    {
        public int clave { get; set; }

        public string? nombreCompleto { get; set; }

        public int edad { get; set; }

        public DateOnly fechaNacimiento { get; set; }
    }
}
