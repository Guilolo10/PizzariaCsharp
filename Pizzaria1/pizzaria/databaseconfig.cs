using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Pizzaria1.pizzaria
{
    public static class databaseconfig
    {
        public static String ConectionString = "server=localhost;user id=root;password=root;database=pizzaria;";


        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection conexao = new MySqlConnection(ConectionString);
                conexao.Open();
                return conexao;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("erro ao conectar no banco de dados: " + ex.Message);
                throw;
            }
        }
    }   
}
