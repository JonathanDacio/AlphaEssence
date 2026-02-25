using System;
using System.Windows.Forms;

namespace alphapainel
{
    public partial class ucUsuario : UserControl
    {
        public string UserId { get; private set; } = string.Empty;
        public string UserRole { get; private set; } = string.Empty;
        public bool IsDeleted { get; private set; }
        public event EventHandler<string>? OnEditRequest;
        public event EventHandler<string>? OnDeleteRequest;
        public event EventHandler<string>? OnRestoreRequest;

        public ucUsuario()
        {
            InitializeComponent();
            this.btnOptions.Click += BtnOptions_Click;
        }

        private void BtnOptions_Click(object sender, EventArgs e)
        {
            ContextMenuStrip cms = new ContextMenuStrip();
            
            if (!IsDeleted)
            {
                ToolStripMenuItem editItem = new ToolStripMenuItem("Editar Usuário");
                editItem.Click += (s, args) => OnEditRequest?.Invoke(this, this.UserId);
                cms.Items.Add(editItem);
                
                ToolStripMenuItem deleteItem = new ToolStripMenuItem("Excluir Usuário");
                deleteItem.ForeColor = System.Drawing.Color.Red;
                deleteItem.Click += (s, args) => OnDeleteRequest?.Invoke(this, this.UserId);
                cms.Items.Add(deleteItem);
            }
            else
            {
                ToolStripMenuItem restoreItem = new ToolStripMenuItem("Reativar Usuário");
                restoreItem.ForeColor = System.Drawing.Color.Green;
                restoreItem.Click += (s, args) => OnRestoreRequest?.Invoke(this, this.UserId);
                cms.Items.Add(restoreItem);
            }
            
            cms.Show(this.btnOptions, new System.Drawing.Point(0, btnOptions.Height));
        }

        public void SetData(string id, string nome, string email, string cargo, string dataEntrada, bool isDeleted)
        {
            this.UserId = id;
            this.UserRole = cargo;
            this.IsDeleted = isDeleted;
            this.lblNome.Text = nome;
            this.lblEmail.Text = email;
            this.lblCargo.Text = cargo;
            this.lblData.Text = $"Membro desde {dataEntrada}";

            // Initials
            string[] parts = nome.Split(' ');
            if (parts.Length >= 2)
            {
                this.lblInitials.Text = $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
            else if (parts.Length == 1 && parts[0].Length > 0)
            {
                this.lblInitials.Text = parts[0][0].ToString().ToUpper();
            }
        }
    }
}
