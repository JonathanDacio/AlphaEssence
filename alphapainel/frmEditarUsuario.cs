using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmEditarUsuario : Form
    {
        private string _userId;
        private string _currentRoleId;

        public frmEditarUsuario(string userId)
        {
            InitializeComponent();
            _userId = userId;
            CarregarCargos();
            CarregarDadosUsuario();

            this.btnSalvar.Click += BtnSalvar_Click;
            this.btnCancelar.Click += (s, e) => this.Close();
        }

        private async void CarregarCargos()
        {
            try
            {
                var roles = await ApiService.GetAsync<List<string>>("usuarios/roles");
                cmbCargo.DataSource = roles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar cargos: " + ex.Message);
            }
        }

        private async void CarregarDadosUsuario()
        {
            if (string.IsNullOrEmpty(_userId))
            {
                lblTitulo.Text = "Novo Usuário";
                txtNome.Clear();
                txtEmail.Clear();
                cmbCargo.SelectedIndex = -1;
                return;
            }

            try
            {
                var user = await ApiService.GetAsync<UserDto>($"usuarios/{_userId}");

                if (user != null)
                {
                    txtNome.Text = user.Name;
                    txtEmail.Text = user.Email;
                    cmbCargo.SelectedItem = user.Role;
                }
                else
                {
                    MessageBox.Show("Usuário não encontrado.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do usuário: " + ex.Message);
            }
        }

        private void BtnToggleSenha_Click(object sender, EventArgs e)
        {
            if (txtSenha.PasswordChar == '●')
            {
                txtSenha.PasswordChar = '\0';
                btnToggleSenha.Text = "🔒";
            }
            else
            {
                txtSenha.PasswordChar = '●';
                btnToggleSenha.Text = "👁";
            }
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || cmbCargo.SelectedItem == null)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar senha se preenchida
            string? senhaToSend = null;
            if (!string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                var validationError = ValidatePassword(txtSenha.Text);
                if (validationError != null)
                {
                    MessageBox.Show(validationError, "Senha Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                senhaToSend = txtSenha.Text;
            }

            try
            {
                var userDto = new 
                {
                    Id = _userId,
                    Name = txtNome.Text,
                    Email = txtEmail.Text,
                    Role = cmbCargo.SelectedItem.ToString(),
                    Password = senhaToSend
                };

                if (string.IsNullOrEmpty(_userId))
                {
                    if (senhaToSend == null)
                    {
                        MessageBox.Show("A senha é obrigatória para novos usuários.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    await ApiService.PostAsync<UserDto>("usuarios", userDto);
                }
                else
                {
                    await ApiService.PutAsync($"usuarios/{_userId}", userDto);
                }

                var msg = senhaToSend != null ? "Usuário e senha salvos com sucesso!" : "Usuário salvo com sucesso!";
                MessageBox.Show(msg, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ValidatePassword(string password)
        {
            // Relaxed requirements to match Identity config in DependencyInjection.cs
            if (password.Length < 6)
            {
                return "A senha deve ter no mínimo 6 caracteres.";
            }

            return null; // Password is valid
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            // Simplified check: must contain '@' as requested by the user
            return email.Contains("@") && email.IndexOf("@") > 0 && email.IndexOf("@") < email.Length - 1;
        }
    }
}
