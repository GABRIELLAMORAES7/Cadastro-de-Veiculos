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
    public partial class f_TelaPrincipal : Form
    {
        string linhaConexao = "server=localhost;database=concessionaria;uid=root;pwd=''";
        public string usuarioLogado;
        public string tipoUsuario;
        public f_TelaPrincipal(string n, string t)
        {
            InitializeComponent();
            CarregarDados();

            lblNome.Text = n;
            lblTipo.Text = t;
        }


        private void CarregarDados()
        {

            lblNome.Text = "Usuário: " + usuarioLogado;


            if (tipoUsuario == "U")
            {
                btnCadastrarUsuarios.Enabled = false;
            }

            EstoqueVeiculos();
        }

        private void EstoqueVeiculos()
        {
            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = @"SELECT modelo, marca, quantidade_disponivel, quantidade_minima 
                              FROM t_veiculos 
                              WHERE quantidade_disponivel <= quantidade_minima 
                              ORDER BY quantidade_disponivel ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    conexao.Open();

                    DataTable dt = new DataTable();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnCadastrarUsuarios_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastroVeiculos_Click(object sender, EventArgs e)
        {
            f_TelaCadastroVeiculos tp = new f_TelaCadastroVeiculos(usuarioLogado, tipoUsuario);
            tp.Show();
            this.Hide();
        }

        private void btnGestaoVeiculos_Click(object sender, EventArgs e)
        {
            f_TelaDeGestao tp = new f_TelaDeGestao();
            tp.Show();
            this.Hide();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            f_TelaLogin tp = new f_TelaLogin();
            tp.Show();
            this.Hide();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {

            f_TelaLogin tp = new f_TelaLogin();
            tp.Show();
            this.Hide();
        }
    }
}
