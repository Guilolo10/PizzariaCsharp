using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria1.pizzaria
{
    public class pizzaListaForm : Form
    {
        private DataGridView tabela;
        private Button btnNova;


        public pizzaListaForm()
        {
            this.Text = "Lista de Pizzas";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabela = new DataGridView();
            tabela.Location = new Point(20, 60);
            tabela.Size = new Size(540, 260);
            tabela.ReadOnly = true;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnNova = new Button();
            btnNova.Text = "Nova Pizza";
            btnNova.Location = new Point(20, 20);
            btnNova.Click += BtnNova_Click;

            tabela.DoubleClick += Tabela_DoubleClick;

            this.Controls.Add(tabela);
            this.Controls.Add(btnNova);

            CarregarTabela();
        }

        private void BtnNova_Click(object sender, EventArgs e)
        {
            pizzaFORM form = new pizzaFORM();
            form.FormClosed += (s, args) => CarregarTabela();
            form.ShowDialog();
            // nao entendi
        }

        private void Tabela_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(tabela.CurrentRow.Cells["id"].Value.ToString());
                                    //nao peguei tbm
                string sabor = tabela.CurrentRow.Cells["sabor"].Value.ToString();
                double preco = double.Parse(tabela.CurrentRow.Cells["preco"].Value.ToString());

                pizzaFORM form = new pizzaFORM(id, sabor, preco);
                form.FormClosed += (s, args) => CarregarTabela();
                form.ShowDialog();
            }
            catch
            {
                Console.WriteLine("Selecione uma pizza válida.");
                throw;
            }
        }

        private void CarregarTabela()
        {
            try
            {
                MySqlConnection cn = databaseconfig.GetConnection();
                string sql = "SELECT * FROM pizzas";

                MySqlCommand cmd = new MySqlCommand(sql, cn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                da.Fill(dt);

                tabela.DataSource = dt;
            }
            catch (Exception erro)
            {
                Console.WriteLine("Erro ao carregar lista: " + erro.Message);
                throw;
            }
        }
    }
}

