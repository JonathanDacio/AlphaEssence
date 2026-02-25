using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace alphapainel
{
    partial class frmVendas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVendas;
        private System.Windows.Forms.Panel panelFilters;
        private Guna.UI2.WinForms.Guna2Button btnDia;
        private Guna.UI2.WinForms.Guna2Button btnMes;
        private Guna.UI2.WinForms.Guna2Button btnAno;
        private System.Windows.Forms.Label lblTitulo;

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
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series seriesVendas = new Series();
            Series seriesCusto = new Series();

            this.chartVendas = new Chart();
            this.panelFilters = new Panel();
            this.btnDia = new Guna.UI2.WinForms.Guna2Button();
            this.btnMes = new Guna.UI2.WinForms.Guna2Button();
            this.btnAno = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartVendas)).BeginInit();
            this.panelFilters.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(200, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Vendas e Custo";

            // 
            // panelFilters
            // 
            this.panelFilters.Controls.Add(this.btnAno);
            this.panelFilters.Controls.Add(this.btnMes);
            this.panelFilters.Controls.Add(this.btnDia);
            this.panelFilters.Location = new Point(350, 9);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new Size(250, 40);
            this.panelFilters.TabIndex = 2;

            // 
            // btnDia
            // 
            this.btnDia.BorderRadius = 15;
            this.btnDia.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDia.CheckedState.FillColor = Color.FromArgb(100, 88, 255);
            this.btnDia.CheckedState.ForeColor = Color.White;
            this.btnDia.DisabledState.BorderColor = Color.DarkGray;
            this.btnDia.DisabledState.CustomBorderColor = Color.DarkGray;
            this.btnDia.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            this.btnDia.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            this.btnDia.FillColor = Color.FromArgb(30, 32, 48);
            this.btnDia.Font = new Font("Segoe UI", 9F);
            this.btnDia.ForeColor = Color.White;
            this.btnDia.Location = new Point(3, 3);
            this.btnDia.Name = "btnDia";
            this.btnDia.Size = new Size(70, 30);
            this.btnDia.TabIndex = 0;
            this.btnDia.Text = "Hoje";

            // 
            // btnMes
            // 
            this.btnMes.BorderRadius = 15;
            this.btnMes.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnMes.Checked = true; // Default
            this.btnMes.CheckedState.FillColor = Color.FromArgb(100, 88, 255);
            this.btnMes.CheckedState.ForeColor = Color.White;
            this.btnMes.DisabledState.BorderColor = Color.DarkGray;
            this.btnMes.DisabledState.CustomBorderColor = Color.DarkGray;
            this.btnMes.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            this.btnMes.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            this.btnMes.FillColor = Color.FromArgb(30, 32, 48);
            this.btnMes.Font = new Font("Segoe UI", 9F);
            this.btnMes.ForeColor = Color.White;
            this.btnMes.Location = new Point(79, 3);
            this.btnMes.Name = "btnMes";
            this.btnMes.Size = new Size(70, 30);
            this.btnMes.TabIndex = 1;
            this.btnMes.Text = "Mês";

            // 
            // btnAno
            // 
            this.btnAno.BorderRadius = 15;
            this.btnAno.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnAno.CheckedState.FillColor = Color.FromArgb(100, 88, 255);
            this.btnAno.CheckedState.ForeColor = Color.White;
            this.btnAno.DisabledState.BorderColor = Color.DarkGray;
            this.btnAno.DisabledState.CustomBorderColor = Color.DarkGray;
            this.btnAno.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            this.btnAno.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            this.btnAno.FillColor = Color.FromArgb(30, 32, 48);
            this.btnAno.Font = new Font("Segoe UI", 9F);
            this.btnAno.ForeColor = Color.White;
            this.btnAno.Location = new Point(155, 3);
            this.btnAno.Name = "btnAno";
            this.btnAno.Size = new Size(70, 30);
            this.btnAno.TabIndex = 2;
            this.btnAno.Text = "Ano";

            // 
            // chartVendas
            // 
            this.chartVendas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.chartVendas.BackColor = Color.Transparent;
            chartArea1.BackColor = Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chartVendas.ChartAreas.Add(chartArea1);
            
            legend1.BackColor = Color.Transparent;
            legend1.ForeColor = Color.White;
            legend1.Name = "Legend1";
            legend1.Alignment = StringAlignment.Center;
            legend1.Docking = Docking.Top;
            this.chartVendas.Legends.Add(legend1);
            
            this.chartVendas.Location = new Point(12, 50);
            this.chartVendas.Name = "chartVendas";
            
            seriesVendas.ChartArea = "ChartArea1";
            seriesVendas.ChartType = SeriesChartType.Column;
            seriesVendas.Name = "Vendas (R$)";
            seriesVendas.Legend = "Legend1";

            seriesCusto.ChartArea = "ChartArea1";
            seriesCusto.ChartType = SeriesChartType.Column;
            seriesCusto.Name = "Custo (R$)";
            seriesCusto.Legend = "Legend1";

            this.chartVendas.Series.Add(seriesVendas);
            this.chartVendas.Series.Add(seriesCusto);
            this.chartVendas.Size = new Size(590, 250);
            this.chartVendas.TabIndex = 1;
            this.chartVendas.Text = "chartVendas";

            // 
            // frmVendas
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(11, 13, 23); // Same theme
            this.ClientSize = new Size(614, 312);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.chartVendas);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmVendas";
            this.Text = "frmVendas";
            ((System.ComponentModel.ISupportInitialize)(this.chartVendas)).EndInit();
            this.panelFilters.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
