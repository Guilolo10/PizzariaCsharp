using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria1.pizzaria
{
    internal class menuForm : Form
    {
        private Label lblBemVindo;
        private usuario usuarioLogado;
        private Button btnPizzas;

        public menuForm(usuario usuario)
        {
            usuarioLogado = usuario;

            this.Text = "Menu Principal - Pizzaria";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Beige;

            lblBemVindo = new Label();
            lblBemVindo.Text = "Bem-vindo, " + usuarioLogado.Login + "!";
            lblBemVindo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBemVindo.Location = new Point(150, 50);
            lblBemVindo.AutoSize = true;

            this.Controls.Add(lblBemVindo);


            btnPizzas = new Button();
            btnPizzas.Text = "Gerenciar Pizzas";
            btnPizzas.Location = new Point(200, 150);
            btnPizzas.Width = 200;

            btnPizzas.Click += (s, e) =>
            {
                pizzaListaForm tela = new pizzaListaForm();
                tela.ShowDialog();
            };
            
            this.Controls.Add(btnPizzas);
        }
    }
}
