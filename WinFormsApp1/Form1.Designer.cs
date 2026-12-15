namespace WinFormsApp1
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSenha = new TextBox();
            txtUser = new TextBox();
            btnEntrar = new Button();
            lblTitulo = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 15F);
            txtSenha.ForeColor = SystemColors.WindowText;
            txtSenha.Location = new Point(349, 184);
            txtSenha.Multiline = true;
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.PlaceholderText = "Senha:";
            txtSenha.Size = new Size(296, 44);
            txtSenha.TabIndex = 7;
            txtSenha.TextChanged += txtSenha_TextChanged;
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 15F);
            txtUser.Location = new Point(349, 134);
            txtUser.Multiline = true;
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Usuário:";
            txtUser.Size = new Size(296, 44);
            txtUser.TabIndex = 6;
            txtUser.TextChanged += txtUser_TextChanged;
            // 
            // btnEntrar
            // 
            btnEntrar.AutoSize = true;
            btnEntrar.BackColor = Color.Transparent;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(349, 245);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(296, 51);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += button1_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(349, 72);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(296, 59);
            lblTitulo.TabIndex = 16;
            lblTitulo.Text = "Login";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.LOGO_menor;
            pictureBox1.Location = new Point(54, 72);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(247, 250);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(686, 385);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitulo);
            Controls.Add(txtSenha);
            Controls.Add(txtUser);
            Controls.Add(btnEntrar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSenha;
        private TextBox txtUser;
        private Label lblTitulo;
        private PictureBox pictureBox1;
        public Button btnEntrar;
    }
}
