using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace Pizzaria1.pizzaria
{
    public static class ConsoleInterface
    {
        public static void Start()
        {
            Console.WriteLine("Sistema Pizzaria");
         
            if (!Login())
            {
                Console.WriteLine("Falha no login. Encerrando.");
                return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Listar pizzas");
                Console.WriteLine("2 - Nova pizza");
                Console.WriteLine("3 - Editar pizza");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha: ");
                string op = Console.ReadLine();

                switch (op)
                {
                    case "1": ListarPizzas(); break;
                    case "2": CriarPizza(); break;
                    case "3": EditarPizza(); break;
                    case "4": return;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
        }

        private static bool Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();
            Console.Write("Senha: ");
            string senha = ReadPassword();

            usuarioDAO dao = new usuarioDAO();
            usuario u = dao.Login(login, senha);

            if (u != null)
            {
                Console.WriteLine("Login realizado com sucesso." + u.Login);
                return true;
            }

            Console.WriteLine("Login ou senha inválidos.");
            return false;
        }

        private static string ReadPassword()
        {
            
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine();
            }

            try
            {
                var sb = new StringBuilder();
                while (true)
                {
                    var key = Console.ReadKey(true); 
                    if (key.Key == ConsoleKey.Enter)
                        break;

                    if (key.Key == ConsoleKey.Backspace)
                    {
                        if (sb.Length > 0)
                        {
                            sb.Length -= 1;
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        sb.Append(key.KeyChar);
                        Console.Write("*");
                    }
                }

                Console.WriteLine();
                return sb.ToString();
            }
            catch (InvalidOperationException)
            {
                return Console.ReadLine();
            }
        }

        private static void ListarPizzas()
        {
            try
            {
                MySqlConnection cn = databaseconfig.GetConnection();
                string sql = "SELECT * FROM pizzas";
                MySqlCommand cmd = new MySqlCommand(sql, cn);
                MySqlDataReader rdr = cmd.ExecuteReader();

                Console.WriteLine("ID\tSabor\tPreço");
                while (rdr.Read())
                {
                    Console.WriteLine($"{rdr.GetInt32("id")}\t{rdr.GetString("sabor")}\t{rdr.GetDouble("preco")}");
                }
                rdr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao listar pizzas: " + ex.Message);
            }
        }

        private static void CriarPizza()
        {
            Console.Write("Sabor: ");
            string sabor = Console.ReadLine();
            Console.Write("Preço: ");
            string precoStr = Console.ReadLine();
            double preco;
            if (!double.TryParse(precoStr, out preco))
            {
                Console.WriteLine("Preço inválido.");
                return;
            }

            try
            {
                MySqlConnection cn = databaseconfig.GetConnection();
                string sql = "INSERT INTO pizzas (sabor, preco) VALUES (@sabor, @preco)";
                MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@sabor", sabor);
                cmd.Parameters.AddWithValue("@preco", preco);
                cmd.ExecuteNonQuery();
                cn.Close();
                Console.WriteLine("Pizza criada com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar pizza: " + ex.Message);
            }
        }

        private static void EditarPizza()
        {
            Console.Write("pizza a editar: ");
            string idStr = Console.ReadLine();
            int id;
            if (!int.TryParse(idStr, out id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            try
            {
                MySqlConnection cn = databaseconfig.GetConnection();
                string sqlSelect = "SELECT * FROM pizzas WHERE id = @id";
                MySqlCommand cmdSelect = new MySqlCommand(sqlSelect, cn);
                cmdSelect.Parameters.AddWithValue("@id", id);
                MySqlDataReader rdr = cmdSelect.ExecuteReader();

                if (!rdr.Read())
                {
                    Console.WriteLine("Pizza não encontrada.");
                    rdr.Close();
                    cn.Close();
                    return;
                }

                string sabor = rdr.GetString("sabor");
                double preco = rdr.GetDouble("preco");
                rdr.Close();

                Console.WriteLine($"Sabor atual: {sabor}");
                Console.Write("Novo sabor (enter para manter): ");
                string novoSabor = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(novoSabor))
                {
                    novoSabor = sabor;
                }
                else
                {
                    novoSabor = novoSabor.Trim();
                }

                Console.WriteLine($"Preço atual: {preco}");
                Console.Write("Novo preço (enter para manter): ");
                string novoPrecoStr = Console.ReadLine();
                double novoPreco;
                if (string.IsNullOrWhiteSpace(novoPrecoStr)) novoPreco = preco;
                else if (!double.TryParse(novoPrecoStr, out novoPreco))
                {
                    Console.WriteLine("Preço inválido.");
                    cn.Close();
                    return;
                }

                string sqlUpdate = "UPDATE pizzas SET sabor=@sabor, preco=@preco WHERE id=@id";
                MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, cn);
                cmdUpdate.Parameters.AddWithValue("@sabor", novoSabor);
                cmdUpdate.Parameters.AddWithValue("@preco", novoPreco);
                cmdUpdate.Parameters.AddWithValue("@id", id);
                cmdUpdate.ExecuteNonQuery();
                cn.Close();

                Console.WriteLine("Pizza atualizada com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao editar pizza: " + ex.Message);
            }
        }
    }
}
