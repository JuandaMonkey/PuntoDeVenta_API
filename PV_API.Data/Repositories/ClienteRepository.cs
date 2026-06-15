using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Dapper;
using PV_API.Data.Interface;
using PV_API.DTOs.Cliente;
using PV_API.Model;

namespace PV_API.Data.Repositories
{
    public class ClienteRepository(
            PostgreSQLConfiguration connection
        ) : IClienteRepository
    {
        private readonly PostgreSQLConfiguration _connection = connection;

        protected NpgsqlConnection DbConnection() => new(_connection.ConnectionString);
        
        public async Task<List<ClienteDTO>> GetClientes()
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                string sqlquery = "select * from fun_getClientes();";

                var clientes = (await database.QueryAsync<ClienteModel>(
                    sqlquery,
                    commandTimeout: 300)).ToList();

                var clientesDTO = clientes.Select(c => new ClienteDTO
                {
                    clave = c.clave,
                    nombreCompleto = c.nombreCompleto,
                    edad = c.edad,
                    fechaNacimiento = c.fechaNacimiento
                }).ToList();

                return clientesDTO;
            }
            catch (Exception)
            {
                throw new Exception($"Error al obtener los clientes.");
            }
        }

        public async Task<ClienteDTO> GetClientePorClave(ClienteFilterDTO filter)
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                string sqlquery = "select * from fun_getClientePorClave(@clave::int);";

                var cliente = await database.QueryFirstOrDefaultAsync<ClienteModel>(
                    sqlquery,
                    new { clave = filter.clave },
                    commandTimeout: 300);

                if (cliente == null)
                    throw new Exception($"Cliente con clave {filter.clave} no encontrado.");

                return new ClienteDTO
                {
                    clave = cliente.clave,
                    nombreCompleto = cliente.nombreCompleto,
                    edad = cliente.edad,
                    fechaNacimiento = cliente.fechaNacimiento
                };
            }
            catch (Exception)
            {
                throw new Exception($"Error al obtener el cliente por clave.");
            }
        }

        public async Task<ClienteDTO> PostCliente(ClienteCreateDTO cliente)
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                string sqlquery = "select * from fun_postCliente(@nombreCompleto::text, @edad::int, @fechaNacimiento::date);";

                var clave = (await database.QuerySingleAsync<int>(
                    sqlquery,
                    new { 
                        nombreCompleto = cliente.nombre + " " + cliente.apellido, 
                        edad = cliente.edad, 
                        fechaNacimiento = cliente.fechaNacimiento.ToDateTime(TimeOnly.MinValue)
                    },
                    commandTimeout: 300));

                var filterDTO = new ClienteFilterDTO { clave = clave };
                return await GetClientePorClave(filterDTO);
            }
            catch (Exception)
            {
                throw new Exception($"Error al crear el cliente.");
            }
        }
        
        public async Task<ClienteDTO> DeleteCliente(ClienteDeleteDTO cliente)
        {
            try
            {
                await using var database = DbConnection();
                await database.OpenAsync();

                var filterDTO = new ClienteFilterDTO { clave = cliente.clave };
                var clienteExistente = await GetClientePorClave(filterDTO);

                if (clienteExistente == null)
                    throw new Exception($"Cliente con clave {cliente.clave} no encontrado.");

                string sqlquery = "select * from fun_deleteCliente(@clave::int);";

                var claveEliminada = (await database.QuerySingleAsync<int>(
                    sqlquery,
                    new { clave = cliente.clave },
                    commandTimeout: 300));

                return clienteExistente;
            }
            catch (Exception)
            {
                throw new Exception($"Error al eliminar el cliente.");
            }
        }
    }
}
