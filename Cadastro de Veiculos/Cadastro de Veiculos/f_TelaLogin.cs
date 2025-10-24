using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Cadastro_de_Veiculos
{
    public partial class f_TelaLogin : Form
    {
        string linhaConexao = "server=localhost;database=concessionaria;uid=root;pwd=''";

        public f_TelaLogin()
        {
            InitializeComponent();
        }

        private void login()
        {
            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "SELECT nome, tipo FROM t_usuario WHERE login = @login AND senha = @senha";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);

                    conexao.Open();

                    using (MySqlDataReader leitor = cmd.ExecuteReader())
                    {
                        if (!leitor.HasRows)
                        {
                            MessageBox.Show("Login ou senha inválidos!");
                            return;
                        }
                        leitor.Read();

                        string nomeUsuario = leitor["nome"].ToString();
                        string tipoUsuario = leitor["tipo"].ToString();

                        MessageBox.Show("Seja Bem-vindo, " + nomeUsuario + "!");
                        this.Hide();

                        f_TelaPrincipal tp = new f_TelaPrincipal(nomeUsuario, tipoUsuario);
                        tp.Show();
                    }
                }
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            login();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void f_TelaLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
