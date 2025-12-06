using MySql.Data.MySqlClient;
using Pizzaria1.pizzaria;
using Pizzaria1.pizzaria.PizzariaApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace PizzariaApp
{
    public class PizzaDAO
    {
        public List<Pizza> Listar()
        {
            List<Pizza> lista = new List<Pizza>();

            using (var conn = DatabaseConfig.GetConnection())
            {
                string sql = "SELECT * FROM pizzas";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                MySqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    lista.Add(new Pizza()
                    {
                        Id = rdr.GetInt32("id"),
                        Sabor = rdr.GetString("sabor"),
                        Preco = rdr.GetDouble("preco")
                    });
                }
            }

            return lista;
        }

        public void Criar(Pizza p)
        {
            using (var conn = DatabaseConfig.GetConnection())
            {
                string sql = "INSERT INTO pizzas(sabor, preco) VALUES (@sabor, @preco)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sabor", p.Sabor);
                cmd.Parameters.AddWithValue("@preco", p.Preco);

                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Pizza p)
        {
            using (var conn = DatabaseConfig.GetConnection())
            {
                string sql = "UPDATE pizzas SET sabor=@sabor, preco=@preco WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@sabor", p.Sabor);
                cmd.Parameters.AddWithValue("@preco", p.Preco);
                cmd.Parameters.AddWithValue("@id", p.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public Pizza Buscar(int id)
        {
            using (var conn = DatabaseConfig.GetConnection())
            {
                string sql = "SELECT * FROM pizzas WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    return new Pizza()
                    {
                        Id = rdr.GetInt32("id"),
                        Sabor = rdr.GetString("sabor"),
                        Preco = rdr.GetDouble("preco")
                    };
                }

                return null;
            }
        }
    }
}

