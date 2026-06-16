using PV_API.DTOs.Usuario;

namespace PV_API.Data.Interface
{
    public interface IJWTRepository
    {
        string GenerarToken(UsuarioDTO usuario);
    }
}