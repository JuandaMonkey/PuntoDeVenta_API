using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace PV_API.Data
{
    public class PostgreSQLConnection
    {
        public PostgreSQLConnection(string connectionString) => ConnectionString = connectionString;
        public string ConnectionString { get; set; }
    }

    public class PostgreSQLConfiguration
    {
        public PostgreSQLConfiguration(string? connectionString) => ConnectionString = connectionString;
        public string? ConnectionString { get; set; }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}
