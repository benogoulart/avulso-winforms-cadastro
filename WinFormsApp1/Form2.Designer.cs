namespace WinFormsApp1
{
    partial class frmCadastro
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
            lblTitulo = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNome = new TextBox();
            txtNasc = new MaskedTextBox();
            txtModalidade = new MaskedTextBox();
            btnCadastrar = new Button();
            txtEspecie = new TextBox();
            label4 = new Label();
            txtSexo = new TextBox();
            label5 = new Label();
            btnConsulta = new Button();
            textBox1 = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(256, 45);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(180, 72);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cadastro";
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(193, 136);
            label1.Name = "label1";
            label1.Size = new Size(66, 23);
            label1.TabIndex = 1;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(141, 242);
            label2.Name = "label2";
            label2.Size = new Size(118, 45);
            label2.TabIndex = 2;
            label2.Text = "Data de Nascimento:";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(466, 186);
            label3.Name = "label3";
            label3.Size = new Size(83, 34);
            label3.TabIndex = 3;
            label3.Text = "Contato:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(265, 136);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 4;
            // 
            // txtNasc
            // 
            txtNasc.Location = new Point(265, 264);
            txtNasc.Mask = "00/00/0000";
            txtNasc.Name = "txtNasc";
            txtNasc.Size = new Size(100, 23);
            txtNasc.TabIndex = 7;
            txtNasc.ValidatingType = typeof(DateTime);
            // 
            // txtModalidade
            // 
            txtModalidade.Location = new Point(555, 186);
            txtModalidade.Mask = "(99) 00000-0000";
            txtModalidade.Name = "txtModalidade";
            txtModalidade.Size = new Size(100, 23);
            txtModalidade.TabIndex = 8;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(471, 336);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(172, 51);
            btnCadastrar.TabIndex = 9;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtEspecie
            // 
            txtEspecie.Location = new Point(265, 176);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(100, 23);
            txtEspecie.TabIndex = 11;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(145, 174);
            label4.Name = "label4";
            label4.Size = new Size(114, 33);
            label4.TabIndex = 10;
            label4.Text = "Modalidade:";
            // 
            // txtSexo
            // 
            txtSexo.Location = new Point(554, 136);
            txtSexo.Name = "txtSexo";
            txtSexo.Size = new Size(100, 23);
            txtSexo.TabIndex = 13;
            txtSexo.TextChanged += txtSexo_TextChanged;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(484, 139);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 12;
            label5.Text = "Sexo:";
            // 
            // btnConsulta
            // 
            btnConsulta.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsulta.Location = new Point(256, 336);
            btnConsulta.Name = "btnConsulta";
            btnConsulta.Size = new Size(172, 51);
            btnConsulta.TabIndex = 14;
            btnConsulta.Text = "Consultar";
            btnConsulta.UseVisualStyleBackColor = true;
            btnConsulta.Click += btnConsulta_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(265, 209);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 16;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(164, 209);
            label6.Name = "label6";
            label6.Size = new Size(95, 33);
            label6.TabIndex = 15;
            label6.Text = "Endereco:";
            // 
            // frmCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(btnConsulta);
            Controls.Add(txtSexo);
            Controls.Add(label5);
            Controls.Add(txtEspecie);
            Controls.Add(label4);
            Controls.Add(btnCadastrar);
            Controls.Add(txtModalidade);
            Controls.Add(txtNasc);
            Controls.Add(txtNome);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitulo);
            Name = "frmCadastro";
            Text = "Cadastro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNome;
        private MaskedTextBox txtNasc;
        private MaskedTextBox txtModalidade;
        private Button btnCadastrar;
        private TextBox txtEspecie;
        private Label label4;
        private TextBox txtSexo;
        private Label label5;
        private Button btnConsulta;
        private TextBox textBox1;
        private Label label6;
    }
}