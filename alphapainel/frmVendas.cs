using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmVendas : Form
    {
        public frmVendas()
        {
            InitializeComponent();
            this.Load += FrmVendas_Load;
            
            // Wire up events
            this.btnDia.Click += (s, e) => LoadChart("Dia");
            this.btnMes.Click += (s, e) => LoadChart("Mes");
            this.btnAno.Click += (s, e) => LoadChart("Ano");
        }

        private void FrmVendas_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            LoadChart("Mes"); // Default view
        }

        private void ApplyTheme()
        {
            Color textColor = Color.WhiteSmoke;
            Color gridColor = Color.FromArgb(50, 50, 50);
            Font axisFont = new Font("Segoe UI", 7F); // Reduced font size

            // Configure Chart Area
            if (chartVendas.ChartAreas.Count > 0)
            {
                var ca = chartVendas.ChartAreas[0];
                ca.BackColor = Color.Transparent;

                ca.AxisX.LabelStyle.ForeColor = textColor;
                ca.AxisX.LabelStyle.Font = axisFont;
                ca.AxisX.LineColor = Color.Gray;
                ca.AxisX.MajorGrid.LineColor = Color.Transparent;
                
                // Fix truncated labels - General Settings
                ca.AxisX.Interval = 1;
                ca.AxisX.IsLabelAutoFit = false;
                ca.AxisX.LabelStyle.Angle = 0; // Horizontal
                ca.AxisX.LabelStyle.IsEndLabelVisible = true; // Show end labels

                ca.AxisY.LabelStyle.ForeColor = textColor;
                ca.AxisY.LabelStyle.Font = axisFont;
                ca.AxisY.LineColor = Color.Transparent;
                ca.AxisY.MajorGrid.LineColor = gridColor;
                ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
                ca.AxisY.LabelStyle.Format = "C0"; // Currency format
                ca.AxisY.Minimum = 0; // Prevent -0 or negative labels
            }
            
            // Series Styling
            chartVendas.Series["Vendas (R$)"].Color = Color.FromArgb(100, 88, 255); // Purple
            chartVendas.Series["Vendas (R$)"].LabelForeColor = Color.White;
            chartVendas.Series["Vendas (R$)"].SetCustomProperty("PointWidth", "0.6"); // Slightly wider to fill space
            
            chartVendas.Series["Custo (R$)"].Color = Color.FromArgb(43, 196, 138); // Teal/Green
            chartVendas.Series["Custo (R$)"].LabelForeColor = Color.White;
            chartVendas.Series["Custo (R$)"].SetCustomProperty("PointWidth", "0.6");
        }

        private async void LoadChart(string periodo)
        {
            chartVendas.Series["Vendas (R$)"].Points.Clear();
            chartVendas.Series["Custo (R$)"].Points.Clear();

            try
            {
                var stats = await ApiService.GetAsync<List<SaleStatDto>>($"vendas/stats?period={periodo}");

                if (periodo == "Mes")
                {
                    var vendasPorDia = new Dictionary<int, decimal>();
                    var custoPorDia = new Dictionary<int, decimal>();

                    foreach (var stat in stats)
                    {
                        vendasPorDia[stat.Period] = stat.Vendas;
                        custoPorDia[stat.Period] = stat.Custo;
                    }

                    int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);

                    for (int i = 1; i <= daysInMonth; i++)
                    {
                        string label = i.ToString("D2");
                        decimal v = vendasPorDia.ContainsKey(i) ? vendasPorDia[i] : 0;
                        decimal c = custoPorDia.ContainsKey(i) ? custoPorDia[i] : 0;

                        chartVendas.Series["Vendas (R$)"].Points.AddXY(label, v);
                        chartVendas.Series["Custo (R$)"].Points.AddXY(label, c);
                    }
                }
                else if (periodo == "Ano")
                {
                    string[] mesesPt = { "", "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" };

                    var vMes = new Dictionary<int, decimal>();
                    var cMes = new Dictionary<int, decimal>();

                    foreach (var stat in stats)
                    {
                        vMes[stat.Period] = stat.Vendas;
                        cMes[stat.Period] = stat.Custo;
                    }

                    int lastMonthToShow = (DateTime.Now.Month == 12) ? 12 : DateTime.Now.Month;

                    for (int i = 1; i <= lastMonthToShow; i++)
                    {
                        decimal v = vMes.ContainsKey(i) ? vMes[i] : 0;
                        decimal c = cMes.ContainsKey(i) ? cMes[i] : 0;
                        chartVendas.Series["Vendas (R$)"].Points.AddXY(mesesPt[i], v);
                        chartVendas.Series["Custo (R$)"].Points.AddXY(mesesPt[i], c);
                    }
                }
                else if (periodo == "Dia")
                {
                    var vendasPorHora = new Dictionary<int, decimal>();
                    var custoPorHora = new Dictionary<int, decimal>();

                    foreach (var stat in stats)
                    {
                        vendasPorHora[stat.Period] = stat.Vendas;
                        custoPorHora[stat.Period] = stat.Custo;
                    }

                    for (int i = 0; i <= 23; i++)
                    {
                        string label = $"{i:D2}h";
                        decimal v = vendasPorHora.ContainsKey(i) ? vendasPorHora[i] : 0;
                        decimal c = custoPorHora.ContainsKey(i) ? custoPorHora[i] : 0;

                        chartVendas.Series["Vendas (R$)"].Points.AddXY(label, v);
                        chartVendas.Series["Custo (R$)"].Points.AddXY(label, c);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do gráfico: " + ex.Message);
            }
        }
    }
}
