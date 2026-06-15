using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace PV_API.DTOs.Usuario
{
    public class UsuarioCreateDTO
    {
        [Required(ErrorMessage = "El campo usuario es obligatorio.")]
        [MinLength(8, ErrorMessage = "El campo usuario debe tener al menos 8 caracteres.")]
        [StringLength(15, ErrorMessage = "El campo usuario no puede tener más de 15 caracteres.")]
        [RegularExpression(@"^[a-z]{8,15}$", ErrorMessage = "El campo usuario debe contener solo letras minúsculas, sin espacios ni caracteres especiales.")]
        public required string usuario { get; set; }

        [Required(ErrorMessage = "El campo contraseña es obligatorio.")]
        [MinLength(8, ErrorMessage = "El campo contraseña debe tener al menos 8 caracteres.")]
        [StringLength(12, ErrorMessage = "El campo contraseña no puede tener más de 12 caracteres.")]
        [RegularExpression(@"^[a-z0-9]{8,12}$", ErrorMessage = "El campo contraseña debe contener solo letras minúsculas y números.")]
        public required string contraseña { get; set; }

        [Required(ErrorMessage = "El campo rol es obligatorio.")]
        public Rol Rol { get; set; }

        [Required(ErrorMessage = "El campo clave de referencia es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El campo clave de referencia debe ser un número positivo.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El campo clave de referencia debe contener solo números.")]
        public int claveReferencia { get; set; }

        [Required(ErrorMessage = "El campo tipo de referencia es obligatorio.")]
        public TipoReferencia TipoReferencia { get; set; }
    }

    public enum Rol
    {
        [EnumMember(Value = "admin")]
        Admin,
        [EnumMember(Value = "empleado")]
        Empleado,
        [EnumMember(Value = "cliente")]
        Cliente
    }

    public enum TipoReferencia
    {
        [EnumMember(Value = "empleado")]
        Empleado,
        [EnumMember(Value = "cliente")]
        Cliente
    }
}
