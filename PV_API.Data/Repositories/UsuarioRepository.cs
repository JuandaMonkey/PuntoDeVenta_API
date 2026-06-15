using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Dapper;
using BCrypt.Net;
using PV_API.Data.Interface;
using PV_API.DTOs.Usuario;
using PV_API.Model;

namespace PV_API.Data.Repositories
{
    public class UsuarioRepository(
            PostgreSQLConfiguration connection
        ) : IUsuarioRepository
    {
        private readonly PostgreSQLConfiguration _connection = connection;

        protected NpgsqlConnection DbConnection() => new(_connection.ConnectionString);
        
        public async Task<int> PostUsuario(UsuarioCreateDTO usuario)
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                string sqlquery = "select * from fun_registerUsuario(@usuario::text, @contrasenaEncriptada::text, @rol::text, @claveReferencia::int, @tipoReferencia::text);";

                var clave = (await database.QuerySingleAsync<int>(
                    sqlquery,
                    new { 
                        usuario = usuario.usuario.ToLower(),
                        contrasenaEncriptada = BCrypt.Net.BCrypt.HashPassword(usuario.contraseña.ToLower()),
                        rol = usuario.Rol.ToString().ToLower(), 
                        claveReferencia = usuario.claveReferencia,
                        tipoReferencia = usuario.TipoReferencia.ToString().ToLower()
                    },
                    commandTimeout: 300));

                return clave;
            }
            catch (Exception)
            {
                throw new Exception($"Error al crear el usuario.");
            }
        }

        public async Task<int> PostUsuarioCliente(UsuarioCreateClienteDTO usuario)
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                string sqlquery = "select * from fun_registerUsuarioCliente(@usuario::text, @contrasenaEncriptada::text, @claveReferencia::int);";

                var clave = (await database.QuerySingleAsync<int>(
                    sqlquery,
                    new { 
                        usuario = usuario.usuario.ToLower(),
                        contrasenaEncriptada = BCrypt.Net.BCrypt.HashPassword(usuario.contraseña.ToLower()),
                        claveReferencia = usuario.claveReferencia
                    },
                    commandTimeout: 300));

                return clave;
            }
            catch (Exception)
            {
                throw new Exception($"Error al crear el usuario.");
            }
        }
    }
}
