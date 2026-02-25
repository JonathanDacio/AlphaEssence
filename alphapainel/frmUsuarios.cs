using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
            CarregarUsuariosBanco();
            this.btnNovo.Click += BtnNovo_Click;
            this.cmbFiltro.SelectedIndexChanged += (s, e) => CarregarUsuariosBanco();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            using (var frm = new frmEditarUsuario(null)) // null ID implies creating new
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CarregarUsuariosBanco();
                }
            }
        }

        private async void CarregarUsuariosBanco()
        {
            try
            {
                bool isDeleted = cmbFiltro.SelectedIndex == 1;
                var users = await ApiService.GetAsync<List<UserDto>>($"usuarios?isDeleted={isDeleted}");

                flowLayoutPanelUsers.Controls.Clear();

                foreach (var user in users)
                {
                    ucUsuario card = new ucUsuario();
                    card.SetData(user.Id, user.Name, user.Email, user.Role, user.CreatedAt.ToShortDateString(), user.IsDeleted);
                    card.OnEditRequest += Card_OnEditRequest;
                    card.OnDeleteRequest += Card_OnDeleteRequest;
                    card.OnRestoreRequest += Card_OnRestoreRequest;
                    card.Margin = new Padding(10);
                    flowLayoutPanelUsers.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar usuários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Card_OnEditRequest(object sender, string userId)
        {
            using (var frm = new frmEditarUsuario(userId))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CarregarUsuariosBanco(); // Refresh list
                }
            }
        }

        private async void Card_OnDeleteRequest(object sender, string userId)
        {
            ucUsuario card = sender as ucUsuario;
            
            // Regra: Gerente não pode excluir Administrador
            if (UserSession.CurrentUserRole != null && UserSession.CurrentUserRole.Equals("Gerente", StringComparison.OrdinalIgnoreCase))
            {
                if (card != null && card.UserRole != null && (card.UserRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase) || card.UserRole.Equals("Administrador", StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Usuário com cargo de Gerente não tem permissão para excluir Administradores.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }

            if (MessageBox.Show("Tem certeza que deseja excluir este usuário? Esta ação não pode ser desfeita.", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await ApiService.DeleteAsync($"usuarios/{userId}");
                    MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CarregarUsuariosBanco(); // Refresh list
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void Card_OnRestoreRequest(object sender, string userId)
        {
            if (MessageBox.Show("Deseja reativar este usuário?", "Confirmar Reativação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await ApiService.PatchAsync($"usuarios/{userId}/restore");
                    MessageBox.Show("Usuário reativado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CarregarUsuariosBanco();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao reativar usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
