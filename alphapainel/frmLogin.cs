using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using alphapainel.Models;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmLogin : Form
    {
        // Placeholder texts
        private const string EMAIL_PLACEHOLDER = "Ex: exemplo@email.com";
        private const string SENHA_PLACEHOLDER = "Adicione sua senha";

        // For dragging the borderless form
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public frmLogin()
        {
            InitializeComponent();
            SetupPlaceholders();
            
            // Abrir o site automaticamente ao iniciar o Painel
            try 
            { 
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("http://localhost:5169") { UseShellExecute = true }); 
            } 
            catch { }

            // Allow dragging form
            this.MouseDown += FrmLogin_MouseDown;
            
            SetAppIcon();
        }

        private void SetAppIcon()
        {
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_icon.png");
                if (File.Exists(iconPath))
                {
                    using (var bmp = new Bitmap(iconPath))
                    {
                        this.Icon = Icon.FromHandle(bmp.GetHicon());
                    }
                }
            }
            catch { }
        }

        private void FrmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void SetupPlaceholders()
        {
            // Initial setup for placeholders
            txtEmail.Text = EMAIL_PLACEHOLDER;
            txtEmail.ForeColor = Color.Gray;

            txtSenha.Text = SENHA_PLACEHOLDER;
            txtSenha.ForeColor = Color.Gray;
            txtSenha.PasswordChar = '\0'; // Show text initially
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == EMAIL_PLACEHOLDER)
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = EMAIL_PLACEHOLDER;
                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void txtSenha_Enter(object sender, EventArgs e)
        {
            if (txtSenha.Text == SENHA_PLACEHOLDER)
            {
                txtSenha.Text = "";
                txtSenha.ForeColor = Color.Black;
                txtSenha.PasswordChar = '*'; // Mask characters
            }
        }

        private void txtSenha_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                txtSenha.Text = SENHA_PLACEHOLDER;
                txtSenha.ForeColor = Color.Gray;
                txtSenha.PasswordChar = '\0'; // Show text again
                _senhaVisible = false;
            }
        }

        private bool _senhaVisible = false;

        private void BtnToggleSenha_Click(object sender, EventArgs e)
        {
            if (txtSenha.Text == SENHA_PLACEHOLDER) return;

            _senhaVisible = !_senhaVisible;
            txtSenha.PasswordChar = _senhaVisible ? '\0' : '*';
            btnToggleSenha.Text = _senhaVisible ? "🔒" : "👁";
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string senha = txtSenha.Text;

            if (email == EMAIL_PLACEHOLDER || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Por favor, informe o email.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (senha == SENHA_PLACEHOLDER || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Por favor, informe a senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var loginDto = new { Email = email, Password = senha };
                var user = await ApiService.PostAsync<UserDto>("usuarios/login", loginDto);

                if (user != null)
                {
                    // Restrição de Acesso: Apenas Administrador ou Gerente no Desktop
                    if (user.Role == "Usuario")
                    {
                        MessageBox.Show("Acesso negado. Apenas Administradores e Gerentes podem acessar o painel desktop.", "Restrição de Acesso", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    UserSession.CurrentUserId = user.Id;
                    UserSession.CurrentUserName = user.Name;
                    UserSession.CurrentUserRole = user.Role;
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Email ou senha incorretos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao autenticar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
