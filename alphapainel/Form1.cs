using System;
using System.Windows.Forms;

namespace alphapainel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            


            this.btnProdutos.Click += new System.EventHandler(this.btnProdutos_Click);
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            this.btnCategorias.Click += new System.EventHandler(this.btnCategorias_Click);
            this.btnVendas.Click += new System.EventHandler(this.btnVendas_Click);
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            
            SetAppIcon();
        }

        private void SetAppIcon()
        {
            try
            {
                string iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_icon.png");
                if (System.IO.File.Exists(iconPath))
                {
                    using (var bmp = new System.Drawing.Bitmap(iconPath))
                    {
                        this.Icon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
                    }
                }
            }
            catch { }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            frmUsuarios frm = new frmUsuarios();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Size = flowLayoutPanel1.ClientSize;
            flowLayoutPanel1.Controls.Add(frm);
            frm.Show();
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            frmProdutos frm = new frmProdutos();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            // frm.Dock = DockStyle.Fill; // Causava problema no FlowLayoutPanel
            frm.Size = flowLayoutPanel1.ClientSize; // Define o tamanho igual ao do painel
            flowLayoutPanel1.Controls.Add(frm);
            frm.Show();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                frmCategorias frm = new frmCategorias();
                frm.TopLevel = false;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Size = flowLayoutPanel1.ClientSize;
                flowLayoutPanel1.Controls.Add(frm);
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir Categorias: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                frmVendas frm = new frmVendas();
                frm.TopLevel = false;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Size = flowLayoutPanel1.ClientSize;
                flowLayoutPanel1.Controls.Add(frm);
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir Vendas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            var dialog = new Guna.UI2.WinForms.Guna2MessageDialog
            {
                Parent = this,
                Text = "Deseja realmente sair?",
                Caption = "Confirmar saída",
                Buttons = Guna.UI2.WinForms.MessageDialogButtons.YesNo,
                Icon = Guna.UI2.WinForms.MessageDialogIcon.Question,
                Style = Guna.UI2.WinForms.MessageDialogStyle.Dark
            };

            var resposta = dialog.Show(); // retorna DialogResult

            if (resposta == DialogResult.Yes)
            {
                System.Windows.Forms.Application.Exit();
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            var dialog = new Guna.UI2.WinForms.Guna2MessageDialog
            {
                Parent = this,
                Text = "Deseja realmente fazer log out?",
                Caption = "Confirmar Log out",
                Buttons = Guna.UI2.WinForms.MessageDialogButtons.YesNo,
                Icon = Guna.UI2.WinForms.MessageDialogIcon.Question,
                Style = Guna.UI2.WinForms.MessageDialogStyle.Dark
            };

            if (dialog.Show() == DialogResult.Yes)
            {
                this.Tag = "Logout";
                this.Close();
            }
        }
    }
}
