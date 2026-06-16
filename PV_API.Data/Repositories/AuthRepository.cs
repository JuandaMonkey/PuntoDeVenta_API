using System;
using System.Threading.Tasks;
using Npgsql;
using Dapper;
using PV_API.Data.Interface;
using PV_API.DTOs.Auth;
using PV_API.DTOs.Usuario;
using PV_API.Model;

namespace PV_API.Data.Repositories
{
    public class AuthRepository(
            PostgreSQLConfiguration connection,
            IJWTRepository jwt
        ) : IAuthRepository
    {
        private readonly PostgreSQLConfiguration _connection = connection;
        private readonly IJWTRepository _jwt = jwt;

        protected NpgsqlConnection DbConnection() => new(_connection.ConnectionString);

        public async Task<string> Login(LoginDTO login)
        {
            await using var database = DbConnection();
            await database.OpenAsync();

            string sqlquery = "select id, usuario, \"contrasenaEncriptada\", rol from fun_login(@usuario::text);";

            var usuario = await database.QuerySingleOrDefaultAsync<UsuarioModel>(
                sqlquery,
                new { usuario = login.usuario.ToLower() },
                commandTimeout: 300);

            if (usuario is null)
                throw new Exception("Usuario o contraseña incorrectos.");

            if (!BCrypt.Net.BCrypt.Verify(login.contraseña, usuario.contrasenaEncriptada))
                throw new Exception("Usuario o contraseña incorrectos.");

            var usuarioDTO = new UsuarioDTO
            {
                id = usuario.id,
                usuario = usuario.usuario,
                rol = usuario.rol
            };

            return _jwt.GenerarToken(usuarioDTO);
        }
    }
}