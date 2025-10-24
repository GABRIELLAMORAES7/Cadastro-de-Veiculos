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
    public partial class f_TelaCadastroVeiculos : Form
    {
        string linhaConexao = "server=localhost;database=concessionaria;uid=root;pwd=''";

        private string usuarioLogado;
        private string tipoUsuario;
        public f_TelaCadastroVeiculos(string nomeUsuario, string tipo)
        {
            InitializeComponent();
            TabelaVeiculos();

            usuarioLogado = nomeUsuario;
           tipoUsuario = tipo;
        }

        private void TabelaVeiculos()
        {
            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "SELECT * FROM t_veiculos ORDER BY modelo";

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

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            CadastroVeiculos();
        }

        private void CadastroVeiculos()
        {
            string modelo = txtModelo.Text.Trim();
            string marca = txtMarca.Text.Trim();
            string quantidadeDisponivel = txtQuantidadeDisponivel.Text.Trim();
            string quantidadeMinima = txtQuantidadeMinima.Text.Trim();

            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                MessageBox.Show("Preencha modelo e marca!");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "INSERT INTO t_veiculos (modelo, marca, quantidade_disponivel, quantidade_minima) " +
                     "VALUES (@modelo, @marca, @quantidade, @quantidade_minima)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@modelo", modelo);
                    cmd.Parameters.AddWithValue("@marca", marca);
                    cmd.Parameters.AddWithValue("@quantidade_disponivel", quantidadeDisponivel);
                    cmd.Parameters.AddWithValue("@quantidade_minima", quantidadeMinima);

                    conexao.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Veículo cadastrado com sucesso!");

                    txtModelo.Clear();
                    txtMarca.Clear();
                    txtQuantidadeDisponivel.Clear();
                    txtQuantidadeMinima.Clear();

                    TabelaVeiculos();
                }
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            f_TelaPrincipal principal = new f_TelaPrincipal(usuarioLogado, tipoUsuario);
            principal.Show();
            this.Hide();

        }
    }
}
