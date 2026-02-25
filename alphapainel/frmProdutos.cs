using System.Windows.Forms;
using System.Collections.Generic;
using alphapainel.Models;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmProdutos : Form
    {
        public frmProdutos()
        {
            InitializeComponent();
            CarregarDadosExemplo();
            
            // Event handlers
            this.btnVoltar.Click += BtnVoltar_Click;
            this.btnNovo.Click += BtnNovo_Click;
            this.dgvProdutos.CellContentClick += DgvProdutos_CellContentClick;
        }

        private async void CarregarDadosExemplo()
        {
            try
            {
                var produtos = await ApiService.GetAsync<List<Produto>>("produtos");

                dgvProdutos.Rows.Clear();

                foreach (var p in produtos)
                {
                    dgvProdutos.Rows.Add(
                        p.Id,
                        p.Nome,
                        p.Categoria,
                        $"R$ {p.Preco:F2}",
                        "-",
                        p.Estoque.ToString(),
                        "+",
                        "Editar",
                        "Excluir"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar produtos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvProdutos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProdutos.Rows[e.RowIndex].IsNewRow) return;

            string colName = dgvProdutos.Columns[e.ColumnIndex].Name;
            int productId = Convert.ToInt32(dgvProdutos.Rows[e.RowIndex].Cells["colId"].Value);

            if (colName == "colEditar")
            {
                using (var form = new frmEditarProduto(productId))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        CarregarDadosExemplo();
                    }
                }
            }
            else if (colName == "colExcluir")
            {
                if (MessageBox.Show("Tem certeza que deseja excluir este produto?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        await ApiService.DeleteAsync($"produtos/{productId}");
                        CarregarDadosExemplo();
                        MessageBox.Show("Produto excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (colName == "colAdd" || colName == "colSub")
            {
                try
                {
                    int delta = (colName == "colAdd") ? 1 : -1;
                    await ApiService.PatchAsync($"produtos/{productId}/stock", new { Delta = delta });
                    CarregarDadosExemplo();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar estoque: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            using (var form = new frmCadastroProduto())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    CarregarDadosExemplo();
                }
            }
        }
    }
}
