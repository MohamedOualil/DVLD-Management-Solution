namespace DVLD.WinForms.Shared.Controls
{
    partial class PageHeaderControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            headerCard = new Guna.UI2.WinForms.Guna2Panel();
            statusBadgePanel = new Guna.UI2.WinForms.Guna2Panel();
            statusDot = new Guna.UI2.WinForms.Guna2Panel();
            lblBadgeText = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnBack = new Guna.UI2.WinForms.Guna2Button();
            bottomHairline = new Panel();
            headerCard.SuspendLayout();
            statusBadgePanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerCard
            // 
            headerCard.BackColor = Color.Transparent;
            headerCard.BorderColor = Color.FromArgb(226, 232, 240);
            headerCard.BorderRadius = 10;
            headerCard.BorderThickness = 1;
            headerCard.Controls.Add(statusBadgePanel);
            headerCard.Controls.Add(lblTitle);
            headerCard.Controls.Add(lblSubtitle);
            headerCard.Controls.Add(btnBack);
            headerCard.Controls.Add(bottomHairline);
            headerCard.CustomizableEdges = customizableEdges1;
            headerCard.Dock = DockStyle.Fill;
            headerCard.FillColor = Color.White;
            headerCard.Location = new Point(0, 0);
            headerCard.Name = "headerCard";
            headerCard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            headerCard.Size = new Size(971, 68);
            headerCard.TabIndex = 0;
            // 
            // statusBadgePanel
            // 
            statusBadgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            statusBadgePanel.BackColor = Color.Transparent;
            statusBadgePanel.BorderColor = Color.FromArgb(153, 246, 228);
            statusBadgePanel.BorderRadius = 12;
            statusBadgePanel.BorderThickness = 1;
            statusBadgePanel.Controls.Add(statusDot);
            statusBadgePanel.Controls.Add(lblBadgeText);
            statusBadgePanel.CustomizableEdges = customizableEdges3;
            statusBadgePanel.FillColor = Color.FromArgb(240, 253, 250);
            statusBadgePanel.Location = new Point(206, 12);
            statusBadgePanel.Name = "statusBadgePanel";
            statusBadgePanel.ShadowDecoration.CustomizableEdges = customizableEdges4;
            statusBadgePanel.Size = new Size(114, 24);
            statusBadgePanel.TabIndex = 3;
            // 
            // statusDot
            // 
            statusDot.BackColor = Color.Transparent;
            statusDot.BorderRadius = 3;
            statusDot.CustomizableEdges = customizableEdges5;
            statusDot.FillColor = Color.FromArgb(13, 148, 136);
            statusDot.Location = new Point(9, 9);
            statusDot.Name = "statusDot";
            statusDot.ShadowDecoration.CustomizableEdges = customizableEdges6;
            statusDot.Size = new Size(6, 6);
            statusDot.TabIndex = 0;
            // 
            // lblBadgeText
            // 
            lblBadgeText.AutoEllipsis = true;
            lblBadgeText.BackColor = Color.Transparent;
            lblBadgeText.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblBadgeText.ForeColor = Color.FromArgb(15, 118, 110);
            lblBadgeText.Location = new Point(20, 0);
            lblBadgeText.Name = "lblBadgeText";
            lblBadgeText.Size = new Size(86, 24);
            lblBadgeText.TabIndex = 1;
            lblBadgeText.Text = "Active Record";
            lblBadgeText.TextAlign = ContentAlignment.MiddleLeft;
            lblBadgeText.UseMnemonic = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTitle.AutoEllipsis = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(180, 26);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Page Header Title";
            lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(19, 39);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(640, 18);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Manage and review details for this record";
            lblSubtitle.UseMnemonic = false;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBack.BackColor = Color.Transparent;
            btnBack.BorderColor = Color.FromArgb(226, 232, 240);
            btnBack.BorderRadius = 8;
            btnBack.BorderThickness = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.CustomizableEdges = customizableEdges7;
            btnBack.FillColor = Color.Transparent;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(100, 116, 139);
            btnBack.HoverState.FillColor = Color.FromArgb(241, 245, 249);
            btnBack.HoverState.ForeColor = Color.FromArgb(15, 23, 42);
            btnBack.Location = new Point(921, 18);
            btnBack.Name = "btnBack";
            btnBack.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnBack.Size = new Size(32, 32);
            btnBack.TabIndex = 4;
            btnBack.Text = "✕";
            // 
            // bottomHairline
            // 
            bottomHairline.BackColor = Color.FromArgb(226, 232, 240);
            bottomHairline.Dock = DockStyle.Bottom;
            bottomHairline.Location = new Point(0, 67);
            bottomHairline.Name = "bottomHairline";
            bottomHairline.Size = new Size(971, 1);
            bottomHairline.TabIndex = 5;
            bottomHairline.Visible = false;
            // 
            // PageHeaderControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(headerCard);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(560, 64);
            Name = "PageHeaderControl";
            Size = new Size(971, 68);
            headerCard.ResumeLayout(false);
            statusBadgePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel headerCard;
        private Guna.UI2.WinForms.Guna2Panel statusBadgePanel;
        private Guna.UI2.WinForms.Guna2Panel statusDot;
        private Label lblBadgeText;
        private Label lblTitle;
        private Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2Button btnBack;
        private Panel bottomHairline;
    }
}
