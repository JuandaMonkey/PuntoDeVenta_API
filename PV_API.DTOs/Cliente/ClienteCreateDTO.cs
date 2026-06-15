using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PV_API.DTOs.Cliente
{
    public class ClienteCreateDTO
    {
        [Required(ErrorMessage = "El campo nombre es obligatorio.")]
        [MinLength(2, ErrorMessage = "El campo nombre debe tener al menos 2 caracteres.")]
        [StringLength(60, ErrorMessage = "El campo nombre no puede tener más de 60 caracteres.")]
        public required string nombre { get; set; }

        [Required(ErrorMessage = "El campo apellido es obligatorio.")]
        [MinLength(2, ErrorMessage = "El campo apellido debe tener al menos 2 caracteres.")]
        [StringLength(60, ErrorMessage = "El campo apellido no puede tener más de 60 caracteres.")]
        public required string apellido { get; set; }

        [Required(ErrorMessage = "El campo edad es obligatorio.")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "El campo edad debe ser un número entero.")]
        [Range(0, 150, ErrorMessage = "El campo edad debe ser un número entre 0 y 150.")]
        public int edad { get; set; }

        [Required(ErrorMessage = "El campo fecha de nacimiento es obligatorio.")]
        [DataType(DataType.Date, ErrorMessage = "El campo fecha de nacimiento debe ser una fecha válida.")]
        public DateOnly fechaNacimiento { get; set; }
    }
}
