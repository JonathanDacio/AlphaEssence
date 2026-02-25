namespace alphapainel
{
    partial class frmProdutos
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnVoltar = new Guna.UI2.WinForms.Guna2Button();
            lblTitulo = new Label();
            btnNovo = new Guna.UI2.WinForms.Guna2Button();
            dgvProdutos = new Guna.UI2.WinForms.Guna2DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colProduto = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colPreco = new DataGridViewTextBoxColumn();
            colSub = new DataGridViewButtonColumn();
            colEstoque = new DataGridViewTextBoxColumn();
            colAdd = new DataGridViewButtonColumn();
            colEditar = new DataGridViewButtonColumn();
            colExcluir = new DataGridViewButtonColumn();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            vScrollBar = new Guna.UI2.WinForms.Guna2VScrollBar();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // btnVoltar
            // 
            btnVoltar.BorderRadius = 5;
            btnVoltar.CustomizableEdges = customizableEdges1;
            btnVoltar.DisabledState.BorderColor = Color.DarkGray;
            btnVoltar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnVoltar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnVoltar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnVoltar.FillColor = Color.FromArgb(30, 32, 48);
            btnVoltar.Font = new Font("Segoe UI", 9F);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.Location = new Point(12, 12);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnVoltar.Size = new Size(80, 30);
            btnVoltar.TabIndex = 0;
            btnVoltar.Text = "← Voltar";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(12, 60);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(135, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Produtos";
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovo.BorderRadius = 5;
            btnNovo.CustomizableEdges = customizableEdges3;
            btnNovo.DisabledState.BorderColor = Color.DarkGray;
            btnNovo.DisabledState.CustomBorderColor = Color.DarkGray;
            btnNovo.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnNovo.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnNovo.FillColor = Color.FromArgb(40, 167, 69);
            btnNovo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(472, 67);
            btnNovo.Name = "btnNovo";
            btnNovo.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnNovo.Size = new Size(130, 35);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "+ Novo Produto";
            // 
            // dgvProdutos
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(28, 30, 43);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(138, 43, 226);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvProdutos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProdutos.BackgroundColor = Color.FromArgb(18, 20, 32);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 20, 32);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 20, 32);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvProdutos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProdutos.ColumnHeadersHeight = 35;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvProdutos.Columns.AddRange(new DataGridViewColumn[] { colId, colProduto, colCategoria, colPreco, colSub, colEstoque, colAdd, colEditar, colExcluir });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(28, 30, 43);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(138, 43, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvProdutos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvProdutos.GridColor = Color.FromArgb(44, 48, 65);
            dgvProdutos.Location = new Point(12, 120);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.RowTemplate.Height = 35;
            dgvProdutos.Size = new Size(590, 180);
            dgvProdutos.TabIndex = 3;
            dgvProdutos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(28, 30, 43);
            dgvProdutos.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvProdutos.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvProdutos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(138, 43, 226);
            dgvProdutos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvProdutos.ThemeStyle.BackColor = Color.FromArgb(18, 20, 32);
            dgvProdutos.ThemeStyle.GridColor = Color.FromArgb(44, 48, 65);
            dgvProdutos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 20, 32);
            dgvProdutos.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProdutos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvProdutos.ThemeStyle.HeaderStyle.ForeColor = Color.LightGray;
            dgvProdutos.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvProdutos.ThemeStyle.HeaderStyle.Height = 35;
            dgvProdutos.ThemeStyle.ReadOnly = false;
            dgvProdutos.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(28, 30, 43);
            dgvProdutos.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProdutos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvProdutos.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvProdutos.ThemeStyle.RowsStyle.Height = 35;
            dgvProdutos.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(138, 43, 226);
            dgvProdutos.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.Visible = false;
            // 
            // colProduto
            // 
            colProduto.HeaderText = "Produto";
            colProduto.Name = "colProduto";
            // 
            // colCategoria
            // 
            colCategoria.HeaderText = "Categoria";
            colCategoria.Name = "colCategoria";
            // 
            // colPreco
            // 
            colPreco.HeaderText = "Preço";
            colPreco.Name = "colPreco";
            // 
            // colSub
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            colSub.DefaultCellStyle = dataGridViewCellStyle4;
            colSub.FlatStyle = FlatStyle.Flat;
            colSub.HeaderText = "";
            colSub.Name = "colSub";
            colSub.Resizable = DataGridViewTriState.False;
            colSub.Text = "-";
            colSub.UseColumnTextForButtonValue = true;
            colSub.Width = 35;
            // 
            // colEstoque
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            colEstoque.DefaultCellStyle = dataGridViewCellStyle5;
            colEstoque.HeaderText = "Estoque";
            colEstoque.Name = "colEstoque";
            colEstoque.Width = 70;
            // 
            // colAdd
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.White;
            colAdd.DefaultCellStyle = dataGridViewCellStyle6;
            colAdd.FlatStyle = FlatStyle.Flat;
            colAdd.HeaderText = "";
            colAdd.Name = "colAdd";
            colAdd.Resizable = DataGridViewTriState.False;
            colAdd.Text = "+";
            colAdd.UseColumnTextForButtonValue = true;
            colAdd.Width = 35;
            // 
            // colEditar
            // 
            colEditar.FlatStyle = FlatStyle.Flat;
            colEditar.HeaderText = "";
            colEditar.Name = "colEditar";
            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            // 
            // colExcluir
            // 
            colExcluir.FlatStyle = FlatStyle.Flat;
            colExcluir.HeaderText = "";
            colExcluir.Name = "colExcluir";
            colExcluir.Text = "Excluir";
            colExcluir.UseColumnTextForButtonValue = true;
            // 
            // vScrollBar
            // 
            vScrollBar.BindingContainer = dgvProdutos;
            vScrollBar.InUpdate = false;
            vScrollBar.LargeChange = 10;
            vScrollBar.Location = new Point(600, 120); // Approx
            vScrollBar.Name = "vScrollBar";
            vScrollBar.ScrollbarSize = 18;
            vScrollBar.ThumbColor = Color.FromArgb(100, 88, 255); // Purple
            vScrollBar.FillColor = Color.FromArgb(11, 13, 23); // Dark Track
            vScrollBar.BorderRadius = 4;
            // 
            // frmProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 13, 23);
            ClientSize = new Size(614, 312);
            Controls.Add(vScrollBar);
            Controls.Add(dgvProdutos);
            Controls.Add(btnNovo);
            Controls.Add(lblTitulo);
            Controls.Add(btnVoltar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmProdutos";
            Text = "frmProdutos";
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnVoltar;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Button btnNovo;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProdutos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreco;
        private System.Windows.Forms.DataGridViewButtonColumn colSub;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstoque;
        private System.Windows.Forms.DataGridViewButtonColumn colAdd;
        private System.Windows.Forms.DataGridViewButtonColumn colEditar;
        private System.Windows.Forms.DataGridViewButtonColumn colExcluir;
        private Guna.UI2.WinForms.Guna2VScrollBar vScrollBar;
    }
}