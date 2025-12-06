using MySql.Data.MySqlClient;
using Pizzaria1.pizzaria;
using Pizzaria1.pizzaria.PizzariaApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzariaApp
{
    public static class ConsoleInterface
    {
        public static void Start()
        {
            Console.WriteLine("SISTEMA PIZZARIA");

            if (!FazerLogin())
            {
                Console.WriteLine("Login inválido. Encerrando.");
                return;
            }

            while (true)
            {
                Console.WriteLine("\n1 - Listar pizzas");
                Console.WriteLine("2 - Criar pizza");
                Console.WriteLine("3 - Editar pizza");
                Console.WriteLine("4 - Sair");
                Console.Write("Opção: ");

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

        private static bool FazerLogin()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            UsuarioDAO dao = new UsuarioDAO();
            Usuario u = dao.Login(login, senha);

            return u != null;
        }

        private static void ListarPizzas()
        {
            PizzaDAO dao = new PizzaDAO();
            List<Pizza> lista = dao.Listar();

            Console.WriteLine("\nID\tSabor\t\tPreço");

            foreach (var p in lista)
                Console.WriteLine($"{p.Id}\t{p.Sabor}\t{p.Preco}");
        }

        private static void CriarPizza()
        {
            Pizza p = new Pizza();

            Console.Write("Sabor: ");
            p.Sabor = Console.ReadLine();

            Console.Write("Preço: ");
            p.Preco = double.Parse(Console.ReadLine());

            PizzaDAO dao = new PizzaDAO();
            dao.Criar(p);

            Console.WriteLine("Pizza criada com sucesso!");
        }

        private static void EditarPizza()
        {
            Console.Write("ID da pizza: ");
            int id = int.Parse(Console.ReadLine());

            PizzaDAO dao = new PizzaDAO();
            Pizza atual = dao.Buscar(id);

            if (atual == null)
            {
                Console.WriteLine("Pizza não encontrada.");
                return;
            }

            Console.Write($"Novo sabor ({atual.Sabor}): ");
            string sabor = Console.ReadLine();
            if (sabor != "") atual.Sabor = sabor;

            Console.Write($"Novo preço ({atual.Preco}): ");
            string preco = Console.ReadLine();
            if (preco != "") atual.Preco = double.Parse(preco);

            dao.Editar(atual);

            Console.WriteLine("Pizza atualizada!");
        }
    }
}
