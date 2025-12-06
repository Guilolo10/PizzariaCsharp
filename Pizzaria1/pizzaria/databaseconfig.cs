using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Pizzaria1.pizzaria
{
    using MySql.Data.MySqlClient;

    namespace PizzariaApp
    {
        public static class DatabaseConfig
        {
            public static string ConnectionString =
                "server=localhost;user id=root;password=root;database=pizzaria;";

            public static MySqlConnection GetConnection()
            {
                var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                return conn;
            }
        }
    }
}

