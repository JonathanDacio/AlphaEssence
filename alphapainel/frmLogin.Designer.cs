
namespace alphapainel
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lblClose = new Label();
            pbLogo = new PictureBox();
            lblTitle = new Label();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            btnToggleSenha = new Button();
            pnlDivider1 = new Panel();
            btnEntrar = new Button();
            pnlDivider2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // lblClose
            // 
            lblClose.AutoSize = true;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblClose.ForeColor = Color.White;
            lblClose.Location = new Point(365, 9);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(20, 21);
            lblClose.TabIndex = 0;
            lblClose.Text = "X";
            lblClose.Click += lblClose_Click;
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.Transparent;
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(140, 40);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(120, 100);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 1;
            pbLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F);
            lblTitle.ForeColor = Color.WhiteSmoke;
            lblTitle.Location = new Point(115, 160);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(163, 19);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Entrar com email e senha";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.Gray;
            txtEmail.Location = new Point(40, 200);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 27);
            txtEmail.TabIndex = 3;
            txtEmail.Text = "Ex: exemplo@email.com";
            txtEmail.Enter += txtEmail_Enter;
            txtEmail.Leave += txtEmail_Leave;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 11F);
            txtSenha.ForeColor = Color.Gray;
            txtSenha.Location = new Point(40, 250);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(280, 27);
            txtSenha.TabIndex = 4;
            txtSenha.Text = "Adicione sua senha";
            txtSenha.Enter += txtSenha_Enter;
            txtSenha.Leave += txtSenha_Leave;
            // 
            // btnToggleSenha
            // 
            btnToggleSenha.BackColor = Color.FromArgb(25, 25, 25);
            btnToggleSenha.FlatStyle = FlatStyle.Flat;
            btnToggleSenha.FlatAppearance.BorderSize = 0;
            btnToggleSenha.Font = new Font("Segoe UI", 12F);
            btnToggleSenha.ForeColor = Color.Gray;
            btnToggleSenha.Location = new Point(325, 248);
            btnToggleSenha.Name = "btnToggleSenha";
            btnToggleSenha.Size = new Size(35, 30);
            btnToggleSenha.TabIndex = 9;
            btnToggleSenha.Text = "👁";
            btnToggleSenha.Cursor = Cursors.Hand;
            btnToggleSenha.Click += BtnToggleSenha_Click;
            // 
            // pnlDivider1
            // 
            pnlDivider1.BackColor = Color.Gray;
            pnlDivider1.Location = new Point(40, 300);
            pnlDivider1.Name = "pnlDivider1";
            pnlDivider1.Size = new Size(320, 1);
            pnlDivider1.TabIndex = 5;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.Black;
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderColor = Color.FromArgb(40, 40, 40);
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(40, 341);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(320, 45);
            btnEntrar.TabIndex = 7;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // pnlDivider2
            // 
            pnlDivider2.BackColor = Color.Gray;
            pnlDivider2.Location = new Point(40, 430);
            pnlDivider2.Name = "pnlDivider2";
            pnlDivider2.Size = new Size(320, 1);
            pnlDivider2.TabIndex = 8;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 25);
            ClientSize = new Size(400, 500);
            Controls.Add(pnlDivider2);
            Controls.Add(btnEntrar);
            Controls.Add(pnlDivider1);
            Controls.Add(btnToggleSenha);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(lblTitle);
            Controls.Add(pbLogo);
            Controls.Add(lblClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Panel pnlDivider1;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.Panel pnlDivider2;
        private System.Windows.Forms.Button btnToggleSenha;
    }
}
