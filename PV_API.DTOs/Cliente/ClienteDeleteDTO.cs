using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.DTOs.Cliente
{
    public class ClienteDeleteDTO
    {
        [Required(ErrorMessage = "El campo clave es obligatorio.")]
        public int clave { get; set; }
    }
}
