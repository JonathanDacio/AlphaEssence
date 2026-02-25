using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmEditarCategoria : Form
    {
        private int? _categoryId;
        private string _base64Image = null;
        private Categoria _categoriaOriginal;

        public frmEditarCategoria(int? categoryId = null)
        {
            InitializeComponent();
            _categoryId = categoryId;

            if (_categoryId.HasValue)
            {
                this.lblTitulo.Text = "Editar Categoria";
                CarregarDados();
            }
            else
            {
                this.lblTitulo.Text = "Nova Categoria";
                _categoriaOriginal = new Categoria();
            }

            this.btnSelecionarImagem.Click += BtnSelecionarImagem_Click;
            this.btnSalvar.Click += BtnSalvar_Click;
            this.btnCancelar.Click += (s, e) => this.Close();
        }

        private async void CarregarDados()
        {
            try
            {
                _categoriaOriginal = await ApiService.GetAsync<Categoria>($"categorias/{_categoryId}");

                if (_categoriaOriginal != null)
                {
                    txtNome.Text = _categoriaOriginal.Nome;
                    
                    if (!string.IsNullOrEmpty(_categoriaOriginal.Imagem))
                    {
                        _base64Image = _categoriaOriginal.Imagem;
                        picImagem.Image = Base64ToImage(_base64Image);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categoria: " + ex.Message);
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
                        byte[] imageBytes = File.ReadAllBytes(ofd.FileName);
                        _base64Image = Convert.ToBase64String(imageBytes);
                        
                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            picImagem.Image = Image.FromStream(ms);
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
            if (string.IsNullOrWhiteSpace(txtNome.Text) || _categoriaOriginal == null)
            {
                MessageBox.Show("Por favor, insira o nome da categoria.");
                return;
            }

            try
            {
                _categoriaOriginal.Nome = txtNome.Text;
                _categoriaOriginal.Imagem = _base64Image;

                if (_categoryId.HasValue)
                {
                    await ApiService.PutAsync($"categorias/{_categoryId}", _categoriaOriginal);
                }
                else
                {
                    await ApiService.PostAsync<Categoria>("categorias", _categoriaOriginal);
                }

                MessageBox.Show("Categoria salva com sucesso!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar categoria: " + ex.Message);
            }
        }

        private Image Base64ToImage(string base64String)
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
