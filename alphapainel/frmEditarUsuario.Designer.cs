namespace alphapainel
{
    partial class frmEditarUsuario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblTitulo = new Label();
            txtNome = new Guna.UI2.WinForms.Guna2TextBox();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            cmbCargo = new Guna.UI2.WinForms.Guna2ComboBox();
            txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            btnToggleSenha = new Button();
            lblPasswordHint = new Label();
            btnSalvar = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(160, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editar Usuário";
            // 
            // txtNome
            // 
            txtNome.BorderRadius = 5;
            txtNome.CustomizableEdges = customizableEdges1;
            txtNome.DefaultText = "";
            txtNome.FillColor = Color.FromArgb(28, 30, 43);
            txtNome.Font = new Font("Segoe UI", 9F);
            txtNome.ForeColor = Color.White;
            txtNome.Location = new Point(25, 70);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome do Usuário";
            txtNome.SelectedText = "";
            txtNome.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtNome.Size = new Size(350, 36);
            txtNome.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.BorderRadius = 5;
            txtEmail.CustomizableEdges = customizableEdges3;
            txtEmail.DefaultText = "";
            txtEmail.FillColor = Color.FromArgb(28, 30, 43);
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(25, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtEmail.Size = new Size(350, 36);
            txtEmail.TabIndex = 2;
            // 
            // cmbCargo
            // 
            cmbCargo.BackColor = Color.Transparent;
            cmbCargo.BorderRadius = 5;
            cmbCargo.CustomizableEdges = customizableEdges5;
            cmbCargo.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCargo.FillColor = Color.FromArgb(28, 30, 43);
            cmbCargo.FocusedColor = Color.Empty;
            cmbCargo.Font = new Font("Segoe UI", 10F);
            cmbCargo.ForeColor = Color.White;
            cmbCargo.ItemHeight = 30;
            cmbCargo.Location = new Point(25, 170);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cmbCargo.Size = new Size(350, 36);
            cmbCargo.TabIndex = 3;
            // 
            // txtSenha
            // 
            txtSenha.BorderRadius = 5;
            txtSenha.CustomizableEdges = customizableEdges7;
            txtSenha.DefaultText = "";
            txtSenha.FillColor = Color.FromArgb(28, 30, 43);
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.ForeColor = Color.White;
            txtSenha.Location = new Point(25, 220);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '●';
            txtSenha.PlaceholderText = "Nova Senha (deixe vazio para manter)";
            txtSenha.SelectedText = "";
            txtSenha.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtSenha.Size = new Size(310, 36);
            txtSenha.TabIndex = 4;
            // 
            // btnToggleSenha
            // 
            btnToggleSenha.BackColor = Color.FromArgb(28, 30, 43);
            btnToggleSenha.FlatStyle = FlatStyle.Flat;
            btnToggleSenha.FlatAppearance.BorderSize = 0;
            btnToggleSenha.Font = new Font("Segoe UI", 12F);
            btnToggleSenha.ForeColor = Color.Gray;
            btnToggleSenha.Location = new Point(340, 220);
            btnToggleSenha.Name = "btnToggleSenha";
            btnToggleSenha.Size = new Size(35, 36);
            btnToggleSenha.TabIndex = 8;
            btnToggleSenha.Text = "👁";
            btnToggleSenha.Cursor = Cursors.Hand;
            btnToggleSenha.Click += BtnToggleSenha_Click;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.Font = new Font("Segoe UI", 7.5F);
            lblPasswordHint.ForeColor = Color.FromArgb(150, 150, 150);
            lblPasswordHint.Location = new Point(25, 259);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new Size(244, 24);
            lblPasswordHint.TabIndex = 7;
            lblPasswordHint.Text = "Requisitos: Mín. 6 caracteres, 1 maiúscula, 1 minúscula,\r\n número e  caractere especial (!@#$%^&*)";
            // 
            // btnSalvar
            // 
            btnSalvar.BorderRadius = 5;
            btnSalvar.CustomizableEdges = customizableEdges9;
            btnSalvar.FillColor = Color.FromArgb(40, 167, 69);
            btnSalvar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(205, 295);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnSalvar.Size = new Size(170, 40);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "Salvar";
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 5;
            btnCancelar.CustomizableEdges = customizableEdges11;
            btnCancelar.FillColor = Color.FromArgb(220, 53, 69);
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(25, 295);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnCancelar.Size = new Size(170, 40);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            // 
            // frmEditarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 13, 23);
            ClientSize = new Size(400, 365);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(lblPasswordHint);
            Controls.Add(btnToggleSenha);
            Controls.Add(txtSenha);
            Controls.Add(cmbCargo);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmEditarUsuario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Usuário";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2TextBox txtNome;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCargo;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private System.Windows.Forms.Button btnToggleSenha;
        private System.Windows.Forms.Label lblPasswordHint;
        private Guna.UI2.WinForms.Guna2Button btnSalvar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
    }
}
