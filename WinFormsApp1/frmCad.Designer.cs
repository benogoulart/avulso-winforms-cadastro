namespace WinFormsApp1
{
    partial class frmCad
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
            txtEndereco = new TextBox();
            label6 = new Label();
            btnConsulta = new Button();
            txtSexo = new TextBox();
            label5 = new Label();
            label4 = new Label();
            btnCadastrar = new Button();
            txtContato = new MaskedTextBox();
            txtNasc = new MaskedTextBox();
            txtNome = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblTitulo = new Label();
            txtModalidade = new ComboBox();
            SuspendLayout();
            // 
            // txtEndereco
            // 
            txtEndereco.Location = new Point(136, 189);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(100, 23);
            txtEndereco.TabIndex = 31;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(35, 189);
            label6.Name = "label6";
            label6.Size = new Size(95, 33);
            label6.TabIndex = 30;
            label6.Text = "Endereco:";
            // 
            // btnConsulta
            // 
            btnConsulta.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsulta.Location = new Point(337, 316);
            btnConsulta.Name = "btnConsulta";
            btnConsulta.Size = new Size(172, 51);
            btnConsulta.TabIndex = 29;
            btnConsulta.Text = "Consultar";
            btnConsulta.UseVisualStyleBackColor = true;
            // 
            // txtSexo
            // 
            txtSexo.Location = new Point(425, 116);
            txtSexo.Name = "txtSexo";
            txtSexo.Size = new Size(100, 23);
            txtSexo.TabIndex = 28;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(355, 119);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 27;
            label5.Text = "Sexo:";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(16, 154);
            label4.Name = "label4";
            label4.Size = new Size(114, 33);
            label4.TabIndex = 25;
            label4.Text = "Modalidade:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(136, 316);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(172, 51);
            btnCadastrar.TabIndex = 24;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtContato
            // 
            txtContato.Location = new Point(426, 166);
            txtContato.Mask = "(99) 00000-0000";
            txtContato.Name = "txtContato";
            txtContato.Size = new Size(100, 23);
            txtContato.TabIndex = 23;
            // 
            // txtNasc
            // 
            txtNasc.Location = new Point(136, 244);
            txtNasc.Mask = "00/00/0000";
            txtNasc.Name = "txtNasc";
            txtNasc.Size = new Size(100, 23);
            txtNasc.TabIndex = 22;
            txtNasc.ValidatingType = typeof(DateTime);
            // 
            // txtNome
            // 
            txtNome.Location = new Point(136, 116);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(172, 23);
            txtNome.TabIndex = 21;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(337, 166);
            label3.Name = "label3";
            label3.Size = new Size(83, 34);
            label3.TabIndex = 20;
            label3.Text = "Contato:";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 222);
            label2.Name = "label2";
            label2.Size = new Size(118, 45);
            label2.TabIndex = 19;
            label2.Text = "Data de Nascimento:";
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(64, 116);
            label1.Name = "label1";
            label1.Size = new Size(66, 23);
            label1.TabIndex = 18;
            label1.Text = "Nome:";
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(191, 41);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(180, 72);
            lblTitulo.TabIndex = 17;
            lblTitulo.Text = "Cadastro";
            // 
            // txtModalidade
            // 
            txtModalidade.FormattingEnabled = true;
            txtModalidade.Items.AddRange(new object[] { "fut", "vol", "nata" });
            txtModalidade.Location = new Point(136, 156);
            txtModalidade.Name = "txtModalidade";
            txtModalidade.Size = new Size(172, 23);
            txtModalidade.TabIndex = 32;
            // 
            // frmCad
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(538, 392);
            Controls.Add(txtModalidade);
            Controls.Add(txtEndereco);
            Controls.Add(label6);
            Controls.Add(btnConsulta);
            Controls.Add(txtSexo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnCadastrar);
            Controls.Add(txtContato);
            Controls.Add(txtNasc);
            Controls.Add(txtNome);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitulo);
            Name = "frmCad";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCad";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEndereco;
        private Label label6;
        private Button btnConsulta;
        private TextBox txtSexo;
        private Label label5;
        private Label label4;
        private Button btnCadastrar;
        private MaskedTextBox txtContato;
        private MaskedTextBox txtNasc;
        private TextBox txtNome;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblTitulo;
        private ComboBox txtModalidade;
    }
}