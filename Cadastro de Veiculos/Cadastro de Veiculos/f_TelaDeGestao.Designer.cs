namespace Cadastro_de_Veiculos
{
    partial class f_TelaDeGestao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblQuantidadeDisponivel = new System.Windows.Forms.Label();
            this.lblQuantidadeMinima = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtQuantidadeMinima = new System.Windows.Forms.TextBox();
            this.txtQuantidadeDisponivel = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.ProcurarVeiculo = new System.Windows.Forms.GroupBox();
            this.rdbMarca = new System.Windows.Forms.RadioButton();
            this.rdbModelo = new System.Windows.Forms.RadioButton();
            this.rdbCodigo = new System.Windows.Forms.RadioButton();
            this.lblProcurarVeiculo = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.ProcurarVeiculo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(764, 81);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 461);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 25;
            this.dataGridView1.Size = new System.Drawing.Size(764, 150);
            this.dataGridView1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(0, 203);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(780, 1);
            this.panel2.TabIndex = 2;
            // 
            // lblQuantidadeDisponivel
            // 
            this.lblQuantidadeDisponivel.AutoSize = true;
            this.lblQuantidadeDisponivel.Location = new System.Drawing.Point(12, 315);
            this.lblQuantidadeDisponivel.Name = "lblQuantidadeDisponivel";
            this.lblQuantidadeDisponivel.Size = new System.Drawing.Size(127, 15);
            this.lblQuantidadeDisponivel.TabIndex = 18;
            this.lblQuantidadeDisponivel.Text = "Quantidade Disponivel";
            // 
            // lblQuantidadeMinima
            // 
            this.lblQuantidadeMinima.AutoSize = true;
            this.lblQuantidadeMinima.Location = new System.Drawing.Point(444, 315);
            this.lblQuantidadeMinima.Name = "lblQuantidadeMinima";
            this.lblQuantidadeMinima.Size = new System.Drawing.Size(113, 15);
            this.lblQuantidadeMinima.TabIndex = 17;
            this.lblQuantidadeMinima.Text = "Quantidade Minima";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(12, 234);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(40, 15);
            this.lblMarca.TabIndex = 16;
            this.lblMarca.Text = "Marca";
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(444, 234);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(48, 15);
            this.lblModelo.TabIndex = 15;
            this.lblModelo.Text = "Modelo";
            // 
            // txtQuantidadeMinima
            // 
            this.txtQuantidadeMinima.Location = new System.Drawing.Point(444, 333);
            this.txtQuantidadeMinima.Name = "txtQuantidadeMinima";
            this.txtQuantidadeMinima.Size = new System.Drawing.Size(168, 23);
            this.txtQuantidadeMinima.TabIndex = 14;
            // 
            // txtQuantidadeDisponivel
            // 
            this.txtQuantidadeDisponivel.Location = new System.Drawing.Point(12, 333);
            this.txtQuantidadeDisponivel.Name = "txtQuantidadeDisponivel";
            this.txtQuantidadeDisponivel.Size = new System.Drawing.Size(168, 23);
            this.txtQuantidadeDisponivel.TabIndex = 13;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(12, 252);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(214, 23);
            this.txtMarca.TabIndex = 11;
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(444, 252);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(214, 23);
            this.txtModelo.TabIndex = 12;
            // 
            // ProcurarVeiculo
            // 
            this.ProcurarVeiculo.Controls.Add(this.rdbCodigo);
            this.ProcurarVeiculo.Controls.Add(this.rdbModelo);
            this.ProcurarVeiculo.Controls.Add(this.rdbMarca);
            this.ProcurarVeiculo.Location = new System.Drawing.Point(53, 97);
            this.ProcurarVeiculo.Name = "ProcurarVeiculo";
            this.ProcurarVeiculo.Size = new System.Drawing.Size(213, 100);
            this.ProcurarVeiculo.TabIndex = 19;
            this.ProcurarVeiculo.TabStop = false;
            this.ProcurarVeiculo.Text = "Procurar veículo por:";
            // 
            // rdbMarca
            // 
            this.rdbMarca.AutoSize = true;
            this.rdbMarca.Location = new System.Drawing.Point(23, 33);
            this.rdbMarca.Name = "rdbMarca";
            this.rdbMarca.Size = new System.Drawing.Size(58, 19);
            this.rdbMarca.TabIndex = 0;
            this.rdbMarca.TabStop = true;
            this.rdbMarca.Text = "Marca";
            this.rdbMarca.UseVisualStyleBackColor = true;
            // 
            // rdbModelo
            // 
            this.rdbModelo.AutoSize = true;
            this.rdbModelo.Location = new System.Drawing.Point(23, 67);
            this.rdbModelo.Name = "rdbModelo";
            this.rdbModelo.Size = new System.Drawing.Size(66, 19);
            this.rdbModelo.TabIndex = 1;
            this.rdbModelo.TabStop = true;
            this.rdbModelo.Text = "Modelo";
            this.rdbModelo.UseVisualStyleBackColor = true;
            // 
            // rdbCodigo
            // 
            this.rdbCodigo.AutoSize = true;
            this.rdbCodigo.Location = new System.Drawing.Point(109, 33);
            this.rdbCodigo.Name = "rdbCodigo";
            this.rdbCodigo.Size = new System.Drawing.Size(64, 19);
            this.rdbCodigo.TabIndex = 2;
            this.rdbCodigo.TabStop = true;
            this.rdbCodigo.Text = "Código";
            this.rdbCodigo.UseVisualStyleBackColor = true;
            // 
            // lblProcurarVeiculo
            // 
            this.lblProcurarVeiculo.AutoSize = true;
            this.lblProcurarVeiculo.Location = new System.Drawing.Point(463, 92);
            this.lblProcurarVeiculo.Name = "lblProcurarVeiculo";
            this.lblProcurarVeiculo.Size = new System.Drawing.Size(93, 15);
            this.lblProcurarVeiculo.TabIndex = 20;
            this.lblProcurarVeiculo.Text = "Procurar veiculo";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(463, 110);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(195, 23);
            this.textBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(600, 164);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 23);
            this.button1.TabIndex = 21;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // f_TelaDeGestao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(764, 611);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblProcurarVeiculo);
            this.Controls.Add(this.ProcurarVeiculo);
            this.Controls.Add(this.lblQuantidadeDisponivel);
            this.Controls.Add(this.lblQuantidadeMinima);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.lblModelo);
            this.Controls.Add(this.txtQuantidadeMinima);
            this.Controls.Add(this.txtQuantidadeDisponivel);
            this.Controls.Add(this.txtMarca);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "f_TelaDeGestao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "f_TelaDeGestao";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ProcurarVeiculo.ResumeLayout(false);
            this.ProcurarVeiculo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Label lblQuantidadeDisponivel;
        private Label lblQuantidadeMinima;
        private Label lblMarca;
        private Label lblModelo;
        private TextBox txtQuantidadeMinima;
        private TextBox txtQuantidadeDisponivel;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private GroupBox ProcurarVeiculo;
        private RadioButton rdbCodigo;
        private RadioButton rdbModelo;
        private RadioButton rdbMarca;
        private Label lblProcurarVeiculo;
        private TextBox textBox1;
        private Button button1;
    }
}