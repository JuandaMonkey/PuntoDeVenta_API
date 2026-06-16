using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.DTOs.Auth
{
    public class LoginDTO
    {
        public required string usuario { get; set; }

        public required string contraseña { get; set; }
    }
}
