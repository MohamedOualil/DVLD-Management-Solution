namespace DVLD.WinForms.Shared.Notifications
{
    partial class NotificationControl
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            cardPanel = new Guna.UI2.WinForms.Guna2Panel();
            accentBar = new Guna.UI2.WinForms.Guna2Panel();
            iconBadge = new Guna.UI2.WinForms.Guna2Panel();
            lblIcon = new Label();
            lblTitle = new Label();
            lblMessage = new Label();
            btnClose = new Guna.UI2.WinForms.Guna2Button();
            hideTimer = new System.Windows.Forms.Timer(components);
            cardPanel.SuspendLayout();
            iconBadge.SuspendLayout();
            SuspendLayout();
            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.Transparent;
            cardPanel.BorderColor = Color.FromArgb(134, 239, 172);
            cardPanel.BorderRadius = 12;
            cardPanel.BorderThickness = 1;
            cardPanel.Controls.Add(btnClose);
            cardPanel.Controls.Add(lblMessage);
            cardPanel.Controls.Add(lblTitle);
            cardPanel.Controls.Add(iconBadge);
            cardPanel.Controls.Add(accentBar);
            cardPanel.Cursor = Cursors.Hand;
            cardPanel.CustomizableEdges = customizableEdges1;
            cardPanel.Dock = DockStyle.Fill;
            cardPanel.FillColor = Color.FromArgb(240, 253, 244);
            cardPanel.Location = new Point(0, 0);
            cardPanel.Name = "cardPanel";
            cardPanel.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cardPanel.Size = new Size(368, 82);
            cardPanel.TabIndex = 0;
            // 
            // accentBar
            // 
            accentBar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            accentBar.BackColor = Color.Transparent;
            accentBar.BorderRadius = 2;
            accentBar.CustomizableEdges = customizableEdges3;
            accentBar.FillColor = Color.FromArgb(22, 163, 74);
            accentBar.Location = new Point(10, 12);
            accentBar.Name = "accentBar";
            accentBar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            accentBar.Size = new Size(4, 58);
            accentBar.TabIndex = 0;
            // 
            // iconBadge
            // 
            iconBadge.BackColor = Color.Transparent;
            iconBadge.BorderRadius = 16;
            iconBadge.Controls.Add(lblIcon);
            iconBadge.CustomizableEdges = customizableEdges5;
            iconBadge.FillColor = Color.FromArgb(22, 163, 74);
            iconBadge.Location = new Point(24, 15);
            iconBadge.Name = "iconBadge";
            iconBadge.ShadowDecoration.CustomizableEdges = customizableEdges6;
            iconBadge.Size = new Size(32, 32);
            iconBadge.TabIndex = 1;
            // 
            // lblIcon
            // 
            lblIcon.BackColor = Color.Transparent;
            lblIcon.Cursor = Cursors.Hand;
            lblIcon.Dock = DockStyle.Fill;
            lblIcon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(0, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(32, 32);
            lblIcon.TabIndex = 0;
            lblIcon.Text = "✓";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblIcon.UseMnemonic = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoEllipsis = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Cursor = Cursors.Hand;
            lblTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 83, 45);
            lblTitle.Location = new Point(66, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(258, 20);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Success";
            lblTitle.UseMnemonic = false;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblMessage.AutoEllipsis = true;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.Cursor = Cursors.Hand;
            lblMessage.Font = new Font("Segoe UI", 8.75F);
            lblMessage.ForeColor = Color.FromArgb(51, 65, 85);
            lblMessage.Location = new Point(66, 35);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(264, 34);
            lblMessage.TabIndex = 3;
            lblMessage.Text = "Your changes have been saved successfully.";
            lblMessage.UseMnemonic = false;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Animated = true;
            btnClose.BackColor = Color.Transparent;
            btnClose.BorderRadius = 6;
            btnClose.Cursor = Cursors.Hand;
            btnClose.CustomizableEdges = customizableEdges7;
            btnClose.FillColor = Color.Transparent;
            btnClose.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(100, 116, 139);
            btnClose.HoverState.FillColor = Color.FromArgb(226, 232, 240);
            btnClose.HoverState.ForeColor = Color.FromArgb(15, 23, 42);
            btnClose.Location = new Point(334, 10);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnClose.Size = new Size(24, 24);
            btnClose.TabIndex = 4;
            btnClose.TabStop = false;
            btnClose.Text = "✕";
            // 
            // hideTimer
            // 
            hideTimer.Interval = 3000;
            // 
            // NotificationControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(cardPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(280, 74);
            Name = "NotificationControl";
            Size = new Size(368, 82);
            cardPanel.ResumeLayout(false);
            iconBadge.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel cardPanel;
        private Guna.UI2.WinForms.Guna2Panel accentBar;
        private Guna.UI2.WinForms.Guna2Panel iconBadge;
        private Label lblIcon;
        private Label lblTitle;
        private Label lblMessage;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Timer hideTimer;
    }
}
