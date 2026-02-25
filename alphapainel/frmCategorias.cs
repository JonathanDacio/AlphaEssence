using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmCategorias : Form
    {
        public frmCategorias()
        {
            try
            {
                InitializeComponent();
                this.Load += FrmCategorias_Load;
                this.btnNovo.Click += BtnNovo_Click;
                this.btnToggleView.Click += BtnToggleView_Click;
                this.dgvCategorias.CellContentClick += DgvCategorias_CellContentClick;
                ConfigurarGrid();
            }
            catch (Exception ex)
            {
                 MessageBox.Show($"Erro no construtor de frmCategorias: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyTheme();
                LoadChartData();
                CarregarCategorias();
            }
            catch (Exception ex)
            {
                 MessageBox.Show($"Erro no Load de frmCategorias: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme()
        {
            // Dark Theme Colors
            Color backColor = Color.FromArgb(30, 30, 30);
            // Slightly lighter for the chart area if desired, or keep transparent
            Color chartAreaColor = Color.Transparent; 
            Color textColor = Color.WhiteSmoke;

            this.BackColor = backColor;
            
            // Chart Styling
            chartCategories.BackColor = backColor;
            
            // Use a nice palette
            chartCategories.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            
            if (chartCategories.ChartAreas.Count > 0)
            {
                 var ca = chartCategories.ChartAreas[0];
                 ca.BackColor = chartAreaColor;
                 
                 // Clean up axes
                 ca.AxisX.LabelStyle.ForeColor = textColor;
                 ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
                 ca.AxisX.LineColor = Color.Gray;
                 ca.AxisX.MajorGrid.Enabled = false;
                 
                 // Fix truncated labels
                 ca.AxisX.Interval = 1;
                 ca.AxisX.IsLabelAutoFit = true;
                 ca.AxisX.LabelAutoFitStyle = System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.LabelsAngleStep45 
                                            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.WordWrap;
                 ca.AxisX.LabelStyle.IsEndLabelVisible = true;

                 ca.AxisY.LabelStyle.ForeColor = textColor;
                 ca.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
                 ca.AxisY.LineColor = Color.Transparent; // Hide Y axis line
                 ca.AxisY.MajorGrid.LineColor = Color.FromArgb(50, 50, 50); // Subtle horizontal grid
                 ca.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;

                 // Add some padding to the chart area to prevent touching edges
                 ca.Position.Auto = true;
                 ca.InnerPlotPosition.Auto = true;
            }

            // Legend Styling
            if (chartCategories.Legends.Count > 0)
            {
                chartCategories.Legends[0].Enabled = false; // Hide legend for bar charts if labels are clear
                // If you want it:
                // chartCategories.Legends[0].BackColor = backColor;
                // chartCategories.Legends[0].ForeColor = textColor;
                // chartCategories.Legends[0].Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            }

            // Title
            chartCategories.Titles.Clear();
            var title = chartCategories.Titles.Add("Produtos por Categoria");
            title.ForeColor = textColor;
            title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            title.Alignment = ContentAlignment.TopLeft;
        }

        private void ConfigurarGrid()
        {
            dgvCategorias.Columns.Clear();
            dgvCategorias.Columns.Add("colId", "ID");
            dgvCategorias.Columns["colId"].Visible = false;

            var colImg = new DataGridViewImageColumn();
            colImg.Name = "colImagem";
            colImg.HeaderText = "Ícone";
            colImg.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgvCategorias.Columns.Add(colImg);
            dgvCategorias.Columns["colImagem"].Width = 60;

            dgvCategorias.Columns.Add("colNome", "Nome");
            dgvCategorias.Columns["colNome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var colEdit = new DataGridViewButtonColumn();
            colEdit.Name = "colEditar";
            colEdit.HeaderText = "";
            colEdit.Text = "Editar";
            colEdit.UseColumnTextForButtonValue = true;
            dgvCategorias.Columns.Add(colEdit);
            dgvCategorias.Columns["colEditar"].Width = 80;

            var colDel = new DataGridViewButtonColumn();
            colDel.Name = "colExcluir";
            colDel.HeaderText = "";
            colDel.Text = "Excluir";
            colDel.UseColumnTextForButtonValue = true;
            dgvCategorias.Columns.Add(colDel);
            dgvCategorias.Columns["colExcluir"].Width = 80;
        }

        private void BtnToggleView_Click(object sender, EventArgs e)
        {
            bool isShowingGrid = dgvCategorias.Visible;
            
            dgvCategorias.Visible = !isShowingGrid;
            chartCategories.Visible = isShowingGrid;

            btnToggleView.Text = isShowingGrid ? "Ver Lista" : "Ver Gráfico";
        }

        private async void CarregarCategorias()
        {
            try
            {
                var categorias = await ApiService.GetAsync<List<Categoria>>("categorias");

                dgvCategorias.Rows.Clear();

                foreach (var cat in categorias)
                {
                    Image icon = null;
                    if (!string.IsNullOrEmpty(cat.Imagem))
                    {
                        icon = Base64ToImage(cat.Imagem);
                    }

                    dgvCategorias.Rows.Add(
                        cat.Id,
                        icon,
                        cat.Nome,
                        "Editar",
                        "Excluir"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar lista de categorias: " + ex.Message);
            }
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            using (var frm = new frmEditarCategoria())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CarregarCategorias();
                    LoadChartData();
                }
            }
        }

        private async void DgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvCategorias.Columns[e.ColumnIndex].Name;
            int categoryId = Convert.ToInt32(dgvCategorias.Rows[e.RowIndex].Cells["colId"].Value);

            if (colName == "colEditar")
            {
                using (var frm = new frmEditarCategoria(categoryId))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CarregarCategorias();
                        LoadChartData();
                    }
                }
            }
            else if (colName == "colExcluir")
            {
                if (MessageBox.Show("Deseja excluir esta categoria? Isso pode afetar produtos vinculados.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        await ApiService.DeleteAsync($"categorias/{categoryId}");
                        
                        CarregarCategorias();
                        LoadChartData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir: " + ex.Message);
                    }
                }
            }
        }

        private Image Base64ToImage(string base64String)
        {
            if (string.IsNullOrEmpty(base64String)) return null;
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                using (var ms = new MemoryStream(imageBytes))
                {
                    // Clone the image so it doesn't depend on the stream
                    return (Image)Image.FromStream(ms).Clone();
                }
            }
            catch { return null; }
        }

        private async void LoadChartData()
        {
            try
            {
                var stats = await ApiService.GetAsync<List<CategoryStatDto>>("categorias/stats");

                if (chartCategories.Series.IndexOf("Categorias") != -1)
                {
                    chartCategories.Series["Categorias"].Points.Clear();
                    chartCategories.Series["Categorias"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column; 
                    
                    // Set custom properties for cleaner look
                    chartCategories.Series["Categorias"]["PointWidth"] = "0.6"; // Bars take 60% of available space
                    chartCategories.Series["Categorias"]["PixelPointWidth"] = "40"; // Max 40px width if it would be larger

                    foreach (var stat in stats)
                    {
                        string category = !string.IsNullOrEmpty(stat.Categoria) ? stat.Categoria : "Sem Categoria";
                        int qty = stat.Qty;

                        int pointIndex = chartCategories.Series["Categorias"].Points.AddXY(category, qty);
                        
                        chartCategories.Series["Categorias"].Points[pointIndex].Label = "#VALY"; 
                        chartCategories.Series["Categorias"].Points[pointIndex].LabelForeColor = Color.White;
                        chartCategories.Series["Categorias"].Points[pointIndex].Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                        chartCategories.Series["Categorias"].Points[pointIndex].Color = Color.FromArgb(100, 88, 255); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar gráfico: " + ex.Message);
            }
        }
    }
}
