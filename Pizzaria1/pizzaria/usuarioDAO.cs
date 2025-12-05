using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Pizzaria1.pizzaria
{
    public class usuarioDAO
    {
        public usuario Login(string login, string senha)
        {
            try
            {
                MySqlConnection conexao = databaseconfig.GetConnection();

                string sql = "SELECT * FROM usuario WHERE Login = @login AND Senha = @senha";

                MySqlCommand comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@login", login);
                comando.Parameters.AddWithValue("@senha", senha);

                MySqlDataReader rdr = comando.ExecuteReader();

                usuario u = null;

                if (rdr.Read())
                {
                    u = new usuario();
                    u.id = rdr.GetInt32("id");
                    u.Login = rdr.GetString("Login");
                    u.Senha = rdr.GetString("Senha");
                }

                rdr.Close();
                conexao.Close();

                return u;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao realizar login: " + ex.Message);
                return null;
            }
        }


    }
}

