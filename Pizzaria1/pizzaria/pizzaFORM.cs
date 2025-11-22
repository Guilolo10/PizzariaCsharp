using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria1.pizzaria
{
    internal class pizzaFORM : Form
    {
        private Label lblTitulo;
        private Label lblSabor;
        private Label lblPreco;
        private TextBox txtSabor;
        private TextBox txtPreco;
        private Button btnSalvar;

        private int pizzaId = 0;

        
        public pizzaFORM(int id = 0, string sabor = "", double preco = 0)
        {
            pizzaId = id;

            this.Text = "Cadastro de Pizza";
            this.Size = new Size(400, 340);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitulo = new Label();
            lblTitulo.Text = pizzaId == 0 ? "Cadastrar Pizza" : "Editar Pizza";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.Location = new Point(80, 20);
            lblTitulo.AutoSize = true;

           
            lblSabor = new Label();
            lblSabor.Text = "Sabor:";
            lblSabor.Location = new Point(40, 100);
            lblSabor.AutoSize = true;

           
            txtSabor = new TextBox();
            txtSabor.Location = new Point(120, 100);
            txtSabor.Width = 200;
            txtSabor.Text = sabor;

            
            lblPreco = new Label();
            lblPreco.Text = "Preço:";
            lblPreco.Location = new Point(40, 150);
            lblPreco.AutoSize = true;

            
            txtPreco = new TextBox();
            txtPreco.Location = new Point(120, 150);
            txtPreco.Width = 200;
            txtPreco.Text = preco.ToString();

           
            btnSalvar = new Button();
            btnSalvar.Text = "Salvar";
            btnSalvar.Location = new Point(120, 220);
            btnSalvar.Width = 160;
            btnSalvar.Click += BtnSalvar_Click;

            
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblSabor);
            this.Controls.Add(txtSabor);
            this.Controls.Add(lblPreco);
            this.Controls.Add(txtPreco);
            this.Controls.Add(btnSalvar);
        }

        
        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection cn = databaseconfig.GetConnection();

                string sql;

                if (pizzaId == 0)
                {
                    sql = "INSERT INTO pizzas (sabor, preco) VALUES (@sabor, @preco)";
                }
                else
                {
                    sql = "UPDATE pizzas SET sabor=@sabor, preco=@preco WHERE id=@id";
                }

                MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@sabor", txtSabor.Text);
                cmd.Parameters.AddWithValue("@preco", double.Parse(txtPreco.Text));

                if (pizzaId != 0)
                {
                    cmd.Parameters.AddWithValue("@id", pizzaId);
                }

                cmd.ExecuteNonQuery();

                MessageBox.Show("Pizza salva");
                this.Close();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao salvar pizza: " + erro.Message);
            }
        }
    }
}
