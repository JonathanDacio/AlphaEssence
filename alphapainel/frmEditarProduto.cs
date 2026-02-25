using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmEditarProduto : Form
    {
        private int _productId;
        private Produto? _produtoOriginal;
        private string _base64Image = string.Empty;

        public frmEditarProduto(int productId)
        {
            InitializeComponent();
            _productId = productId;
            CarregarCategorias();
            CarregarDadosProduto();

            this.btnSelecionarImagem.Click += BtnSelecionarImagem_Click;
            this.btnSalvar.Click += BtnSalvar_Click;
            this.btnCancelar.Click += (s, e) => this.Close();
        }

        private async void CarregarCategorias()
        {
            try
            {
                var categorias = await ApiService.GetAsync<List<Categoria>>("categorias");

                cmbCategoria.DataSource = categorias;
                cmbCategoria.DisplayMember = "Nome";
                cmbCategoria.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message);
            }
        }

        private async void CarregarDadosProduto()
        {
            try
            {
                _produtoOriginal = await ApiService.GetAsync<Produto>($"produtos/{_productId}");

                if (_produtoOriginal != null)
                {
                    txtNome.Text = _produtoOriginal.Nome;
                    txtPreco.Text = _produtoOriginal.Preco.ToString("F2");
                    txtEstoque.Text = _produtoOriginal.Estoque.ToString();
                    
                    if (!string.IsNullOrEmpty(_produtoOriginal.ImagemUrl))
                    {
                        _base64Image = _produtoOriginal.ImagemUrl;
                        ExibirImagem(_base64Image);
                    }

                    // Selecionar categoria pelo nome
                    for (int i = 0; i < cmbCategoria.Items.Count; i++)
                    {
                        if (cmbCategoria.Items[i] is Categoria cat && cat.Nome == _produtoOriginal.Categoria)
                        {
                            cmbCategoria.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Produto não encontrado.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do produto: " + ex.Message);
            }
        }

        private void BtnSelecionarImagem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] imageBytes = System.IO.File.ReadAllBytes(ofd.FileName);
                        string extension = System.IO.Path.GetExtension(ofd.FileName).Replace(".", "").ToLower();
                        if (extension == "jpg") extension = "jpeg";

                        _base64Image = $"data:image/{extension};base64," + Convert.ToBase64String(imageBytes);
                        
                        using (var ms = new System.IO.MemoryStream(imageBytes))
                        {
                            picImagem.Image = System.Drawing.Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar imagem: " + ex.Message);
                    }
                }
            }
        }

        private void ExibirImagem(string base64)
        {
            try
            {
                if (base64.StartsWith("data:image"))
                {
                    string data = base64.Substring(base64.IndexOf(",") + 1);
                    byte[] imageBytes = Convert.FromBase64String(data);
                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        picImagem.Image = System.Drawing.Image.FromStream(ms);
                    }
                }
                else if (base64.StartsWith("http"))
                {
                    picImagem.ImageLocation = base64;
                }
                else if (base64.StartsWith("/"))
                {
                    picImagem.ImageLocation = "http://localhost:5169" + base64;
                }
            }
            catch { /* Ignora erro de carregamento de preview */ }
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || cmbCategoria.SelectedValue == null || string.IsNullOrWhiteSpace(txtPreco.Text) || _produtoOriginal == null)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Update properties of the original object
                _produtoOriginal.Nome = txtNome.Text;
                _produtoOriginal.Categoria = cmbCategoria.Text;
                _produtoOriginal.Preco = decimal.Parse(txtPreco.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                _produtoOriginal.Estoque = int.TryParse(txtEstoque.Text, out var est) ? est : 0;
                _produtoOriginal.ImagemUrl = _base64Image;

                await ApiService.PutAsync($"produtos/{_productId}", _produtoOriginal);

                MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
