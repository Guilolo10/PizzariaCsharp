using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria1.pizzaria
{
    public class loginForm : Form
   
    {
        private Label lblTitulo;
        private Label lblLogin;
        private Label lblSenha;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button btnEntrar;

        public loginForm()
        {
            this.Text = "Login - Sistema da Pizzaria";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitulo = new Label();
            lblTitulo.Text = "Pizzaria Login";
            lblTitulo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulo.Location = new Point(90, 20);
            lblTitulo.AutoSize = true;

            lblLogin = new Label();
            lblLogin.Text = "Login:";
            lblLogin.Location = new Point(50, 100);
            lblLogin.AutoSize = true;

            txtLogin = new TextBox();
            txtLogin.Location = new Point(120, 100);
            txtLogin.Width = 200;

            lblSenha = new Label();
            lblSenha.Text = "Senha:";
            lblSenha.Location = new Point(50, 150);
            lblSenha.AutoSize = true;

            txtSenha = new TextBox();
            txtSenha.Location = new Point(120, 150);
            txtSenha.Width = 200;
            txtSenha.PasswordChar = '*';

            btnEntrar = new Button();
            btnEntrar.Text = "Entrar";
            btnEntrar.Location = new Point(120, 210);
            btnEntrar.Width = 200;

            btnEntrar.Click += BtnEntrar_Click;

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEntrar);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                usuarioDAO dao = new usuarioDAO();
                usuario usuario = dao.Login(txtLogin.Text, txtSenha.Text);

                if (usuario != null)
                {
                    MessageBox.Show("Login realizado com sucesso!");

                    menuForm tela = new menuForm(usuario);
                    tela.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login ou senha inválidos.");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao logar: " + erro.Message);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // loginForm
            // 
            this.ClientSize = new System.Drawing.Size(485, 261);
            this.Name = "loginForm";
            this.ResumeLayout(false);

        }
    }
}