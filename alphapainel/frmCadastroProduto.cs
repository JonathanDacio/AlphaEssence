using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmCadastroProduto : Form
    {
        private string _base64Image = string.Empty;

        public frmCadastroProduto()
        {
            InitializeComponent();
            CarregarCategorias();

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
                        // Add data URI prefix for web compatibility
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

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || cmbCategoria.SelectedValue == null || string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var p = new Produto
                {
                    Nome = txtNome.Text,
                    Categoria = cmbCategoria.Text,
                    Preco = decimal.Parse(txtPreco.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                    Estoque = int.TryParse(txtEstoque.Text, out var est) ? est : 0,
                    ImagemUrl = _base64Image
                };

                await ApiService.PostAsync<Produto>("produtos", p);

                MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
