using System.ComponentModel;

namespace alphapainel
{
    partial class ucUsuario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlInitials = new System.Windows.Forms.Panel();
            this.lblInitials = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblCargo = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.btnOptions = new System.Windows.Forms.Label(); // Using Label as a simple button for "..."
            this.pnlInitials.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlInitials
            // 
            this.pnlInitials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(250))))); // Lavender
            this.pnlInitials.Controls.Add(this.lblInitials);
            this.pnlInitials.Location = new System.Drawing.Point(15, 15);
            this.pnlInitials.Name = "pnlInitials";
            this.pnlInitials.Size = new System.Drawing.Size(50, 50);
            this.pnlInitials.TabIndex = 0;
            // 
            // lblInitials
            // 
            this.lblInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInitials.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblInitials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(50)))), ((int)(((byte)(150))))); // Purple
            this.lblInitials.Location = new System.Drawing.Point(0, 0);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(50, 50);
            this.lblInitials.TabIndex = 0;
            this.lblInitials.Text = "MO";
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNome.ForeColor = System.Drawing.Color.Black;
            this.lblNome.Location = new System.Drawing.Point(15, 75);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(103, 20);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "Maria Oliveira";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEmail.ForeColor = System.Drawing.Color.Gray;
            this.lblEmail.Location = new System.Drawing.Point(15, 98);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(98, 15);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "maria@email.com";
            // 
            // lblCargo
            // 
            this.lblCargo.AutoSize = true;
            this.lblCargo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCargo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCargo.Location = new System.Drawing.Point(15, 130);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(44, 15);
            this.lblCargo.TabIndex = 3;
            this.lblCargo.Text = "Cliente";
            // 
            // lblData
            // 
            this.lblData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblData.AutoSize = true;
            this.lblData.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblData.ForeColor = System.Drawing.Color.Silver;
            this.lblData.Location = new System.Drawing.Point(110, 132);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(126, 13);
            this.lblData.TabIndex = 4;
            this.lblData.Text = "Membro desde 12/01/2026";
            // 
            // btnOptions
            // 
            this.btnOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOptions.AutoSize = true;
            this.btnOptions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOptions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnOptions.ForeColor = System.Drawing.Color.Gray;
            this.btnOptions.Location = new System.Drawing.Point(220, 10);
            this.btnOptions.Name = "btnOptions";
            this.btnOptions.Size = new System.Drawing.Size(22, 21);
            this.btnOptions.TabIndex = 5;
            this.btnOptions.Text = "⋮";
            // 
            // ucUsuario
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnOptions);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblCargo);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.pnlInitials);
            this.Name = "ucUsuario";
            this.Size = new System.Drawing.Size(250, 160);
            this.pnlInitials.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlInitials;
        private System.Windows.Forms.Label lblInitials;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label btnOptions;
    }
}
