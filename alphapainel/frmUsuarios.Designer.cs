namespace alphapainel
{
    partial class frmUsuarios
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

        #region Windows Form Designer generated code

        private Guna.UI2.WinForms.Guna2Button btnNovo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelUsers;
        private Guna.UI2.WinForms.Guna2VScrollBar vScrollBar;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFiltro;

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            flowLayoutPanelUsers = new FlowLayoutPanel();
            btnNovo = new Guna.UI2.WinForms.Guna2Button();
            vScrollBar = new Guna.UI2.WinForms.Guna2VScrollBar();
            cmbFiltro = new Guna.UI2.WinForms.Guna2ComboBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(237, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Usuários Cadastrados";
            
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovo.BorderRadius = 5;
            btnNovo.DisabledState.BorderColor = Color.DarkGray;
            btnNovo.DisabledState.CustomBorderColor = Color.DarkGray;
            btnNovo.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnNovo.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnNovo.FillColor = Color.FromArgb(100, 88, 255); // Purple
            btnNovo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(444, 9);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(150, 35);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "Novo Usuário";
            btnNovo.Cursor = Cursors.Hand;

            // 
            // flowLayoutPanelUsers
            // 
            flowLayoutPanelUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelUsers.AutoScroll = true;
            flowLayoutPanelUsers.BackColor = Color.FromArgb(18, 20, 32);
            flowLayoutPanelUsers.Location = new Point(20, 70);
            flowLayoutPanelUsers.Name = "flowLayoutPanelUsers";
            flowLayoutPanelUsers.Size = new Size(574, 222);
            flowLayoutPanelUsers.TabIndex = 1;
            // 
            // vScrollBar
            // 
            vScrollBar.BindingContainer = flowLayoutPanelUsers;
            vScrollBar.InUpdate = false;
            vScrollBar.LargeChange = 10;
            vScrollBar.Location = new Point(594, 70); // Right of panel? No, BindingContainer handles it usually, but let's set simpler properties.
            vScrollBar.Name = "vScrollBar";
            vScrollBar.ScrollbarSize = 18;
            vScrollBar.ThumbColor = Color.FromArgb(100, 88, 255); // Purple
            vScrollBar.FillColor = Color.FromArgb(11, 13, 23); // Dark Track
            vScrollBar.BorderRadius = 4;
            // 
            // cmbFiltro
            // 
            cmbFiltro.BackColor = Color.Transparent;
            cmbFiltro.BorderRadius = 5;
            cmbFiltro.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltro.FillColor = Color.FromArgb(30, 32, 45);
            cmbFiltro.Font = new Font("Segoe UI", 10F);
            cmbFiltro.ForeColor = Color.White;
            cmbFiltro.ItemHeight = 30;
            cmbFiltro.Items.AddRange(new object[] { "Ativos", "Desativados" });
            cmbFiltro.Location = new Point(270, 9);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(160, 36);
            cmbFiltro.TabIndex = 3;
            cmbFiltro.StartIndex = 0;

            // 
            // frmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 13, 23);
            ClientSize = new Size(614, 312);
            Controls.Add(cmbFiltro);
            Controls.Add(vScrollBar); // Add ScrollBar to form
            Controls.Add(btnNovo);
            Controls.Add(flowLayoutPanelUsers);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmUsuarios";
            Text = "frmUsuarios";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
    }
}