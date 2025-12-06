using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzaria1.pizzaria
{
    using global::PizzariaApp;
    using MySql.Data.MySqlClient;

    namespace PizzariaApp
    {
        public class UsuarioDAO
        {
            public Usuario Login(string login, string senha)
            {
                using (var conn = DatabaseConfig.GetConnection())
                {
                    string sql = "SELECT * FROM usuario WHERE Login=@login AND Senha=@senha";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);

                    MySqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.Read())
                    {
                        return new Usuario()
                        {
                            Id = rdr.GetInt32("id"),
                            Login = rdr.GetString("Login"),
                            Senha = rdr.GetString("Senha")
                        };
                    }

                    return null;
                }
            }
        }
    }
}


