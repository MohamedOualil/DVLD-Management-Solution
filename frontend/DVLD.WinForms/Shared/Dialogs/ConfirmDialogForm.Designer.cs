namespace DVLD.WinForms.Shared.Dialogs
{
    partial class ConfirmDialogForm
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

        #region Windows Form Designer generated code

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            formElipse = new Guna.UI2.WinForms.Guna2Elipse(components);
            formShadow = new Guna.UI2.WinForms.Guna2ShadowForm(components);
            formDrag = new Guna.UI2.WinForms.Guna2DragControl(components);
            topAccentBar = new Panel();
            bodyPanel = new Panel();
            iconBadge = new Guna.UI2.WinForms.Guna2Panel();
            lblIcon = new Label();
            lblToneTag = new Label();
            lblTitle = new Label();
            closeControlBox = new Guna.UI2.WinForms.Guna2ControlBox();
            detailBadgePanel = new Guna.UI2.WinForms.Guna2Panel();
            lblDetailBadge = new Label();
            lblMessage = new Label();
            footerPanel = new Panel();
            footerDivider = new Panel();
            lblFooterHint = new Label();
            btnCancel = new Guna.UI2.WinForms.Guna2Button();
            btnConfirm = new Guna.UI2.WinForms.Guna2Button();
            bodyPanel.SuspendLayout();
            iconBadge.SuspendLayout();
            detailBadgePanel.SuspendLayout();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // formElipse
            // 
            formElipse.BorderRadius = 14;
            formElipse.TargetControl = this;
            // 
            // formShadow
            // 
            formShadow.TargetForm = this;
            // 
            // formDrag
            // 
            formDrag.DockIndicatorTransparencyValue = 0.6D;
            formDrag.TargetControl = bodyPanel;
            formDrag.UseTransparentDrag = true;
            // 
            // topAccentBar
            // 
            topAccentBar.BackColor = Color.FromArgb(13, 148, 136);
            topAccentBar.Dock = DockStyle.Top;
            topAccentBar.Location = new Point(0, 0);
            topAccentBar.Name = "topAccentBar";
            topAccentBar.Size = new Size(480, 4);
            topAccentBar.TabIndex = 0;
            // 
            // bodyPanel
            // 
            bodyPanel.BackColor = Color.White;
            bodyPanel.Controls.Add(iconBadge);
            bodyPanel.Controls.Add(lblToneTag);
            bodyPanel.Controls.Add(lblTitle);
            bodyPanel.Controls.Add(closeControlBox);
            bodyPanel.Controls.Add(detailBadgePanel);
            bodyPanel.Controls.Add(lblMessage);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 4);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Size = new Size(480, 176);
            bodyPanel.TabIndex = 1;
            // 
            // iconBadge
            // 
            iconBadge.BackColor = Color.Transparent;
            iconBadge.BorderColor = Color.FromArgb(153, 246, 228);
            iconBadge.BorderRadius = 12;
            iconBadge.BorderThickness = 1;
            iconBadge.Controls.Add(lblIcon);
            iconBadge.CustomizableEdges = customizableEdges1;
            iconBadge.FillColor = Color.FromArgb(240, 253, 250);
            iconBadge.Location = new Point(24, 22);
            iconBadge.Name = "iconBadge";
            iconBadge.ShadowDecoration.CustomizableEdges = customizableEdges2;
            iconBadge.Size = new Size(46, 46);
            iconBadge.TabIndex = 0;
            // 
            // lblIcon
            // 
            lblIcon.BackColor = Color.Transparent;
            lblIcon.Dock = DockStyle.Fill;
            lblIcon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblIcon.ForeColor = Color.FromArgb(13, 148, 136);
            lblIcon.Location = new Point(0, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(46, 46);
            lblIcon.TabIndex = 0;
            lblIcon.Text = "i";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblIcon.UseMnemonic = false;
            // 
            // lblToneTag
            // 
            lblToneTag.AutoSize = false;
            lblToneTag.BackColor = Color.Transparent;
            lblToneTag.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            lblToneTag.ForeColor = Color.FromArgb(13, 148, 136);
            lblToneTag.Location = new Point(84, 20);
            lblToneTag.Name = "lblToneTag";
            lblToneTag.Size = new Size(336, 15);
            lblToneTag.TabIndex = 1;
            lblToneTag.Text = "CONFIRMATION";
            lblToneTag.UseMnemonic = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = false;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(84, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(336, 26);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Confirm Action";
            lblTitle.UseMnemonic = false;
            // 
            // closeControlBox
            // 
            closeControlBox.AccessibleName = "Close";
            closeControlBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeControlBox.BorderRadius = 8;
            closeControlBox.CustomizableEdges = customizableEdges3;
            closeControlBox.FillColor = Color.FromArgb(248, 250, 252);
            closeControlBox.HoverState.FillColor = Color.FromArgb(254, 226, 226);
            closeControlBox.HoverState.IconColor = Color.FromArgb(220, 38, 38);
            closeControlBox.IconColor = Color.FromArgb(100, 116, 139);
            closeControlBox.Location = new Point(432, 16);
            closeControlBox.Name = "closeControlBox";
            closeControlBox.ShadowDecoration.CustomizableEdges = customizableEdges4;
            closeControlBox.Size = new Size(30, 30);
            closeControlBox.TabIndex = 3;
            closeControlBox.TabStop = false;
            // 
            // detailBadgePanel
            // 
            detailBadgePanel.BackColor = Color.Transparent;
            detailBadgePanel.BorderColor = Color.FromArgb(153, 246, 228);
            detailBadgePanel.BorderRadius = 8;
            detailBadgePanel.BorderThickness = 1;
            detailBadgePanel.Controls.Add(lblDetailBadge);
            detailBadgePanel.CustomizableEdges = customizableEdges5;
            detailBadgePanel.FillColor = Color.FromArgb(240, 253, 250);
            detailBadgePanel.Location = new Point(84, 71);
            detailBadgePanel.Name = "detailBadgePanel";
            detailBadgePanel.Padding = new Padding(10, 0, 10, 0);
            detailBadgePanel.ShadowDecoration.CustomizableEdges = customizableEdges6;
            detailBadgePanel.Size = new Size(216, 26);
            detailBadgePanel.TabIndex = 4;
            // 
            // lblDetailBadge
            // 
            lblDetailBadge.AutoEllipsis = true;
            lblDetailBadge.BackColor = Color.Transparent;
            lblDetailBadge.Dock = DockStyle.Fill;
            lblDetailBadge.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            lblDetailBadge.ForeColor = Color.FromArgb(15, 118, 110);
            lblDetailBadge.Location = new Point(10, 0);
            lblDetailBadge.Name = "lblDetailBadge";
            lblDetailBadge.Size = new Size(196, 26);
            lblDetailBadge.TabIndex = 0;
            lblDetailBadge.Text = "● Local Application #1042";
            lblDetailBadge.TextAlign = ContentAlignment.MiddleLeft;
            lblDetailBadge.UseMnemonic = false;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMessage.AutoSize = false;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.Font = new Font("Segoe UI", 9.5F);
            lblMessage.ForeColor = Color.FromArgb(71, 85, 105);
            lblMessage.Location = new Point(84, 107);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(368, 48);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Please review the details above before proceeding. You can confirm to continue or cancel to return.";
            lblMessage.UseMnemonic = false;
            // 
            // footerPanel
            // 
            footerPanel.BackColor = Color.FromArgb(248, 250, 252);
            footerPanel.Controls.Add(btnConfirm);
            footerPanel.Controls.Add(btnCancel);
            footerPanel.Controls.Add(lblFooterHint);
            footerPanel.Controls.Add(footerDivider);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 180);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(480, 64);
            footerPanel.TabIndex = 2;
            // 
            // footerDivider
            // 
            footerDivider.BackColor = Color.FromArgb(226, 232, 240);
            footerDivider.Dock = DockStyle.Top;
            footerDivider.Location = new Point(0, 0);
            footerDivider.Name = "footerDivider";
            footerDivider.Size = new Size(480, 1);
            footerDivider.TabIndex = 0;
            // 
            // lblFooterHint
            // 
            lblFooterHint.AutoSize = true;
            lblFooterHint.BackColor = Color.Transparent;
            lblFooterHint.Font = new Font("Segoe UI", 8F);
            lblFooterHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterHint.Location = new Point(24, 24);
            lblFooterHint.Name = "lblFooterHint";
            lblFooterHint.Size = new Size(106, 13);
            lblFooterHint.TabIndex = 1;
            lblFooterHint.Text = "Press Esc to cancel";
            lblFooterHint.UseMnemonic = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 8;
            btnCancel.BorderThickness = 1;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.CustomizableEdges = customizableEdges7;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FillColor = Color.White;
            btnCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.HoverState.BorderColor = Color.FromArgb(148, 163, 184);
            btnCancel.HoverState.FillColor = Color.FromArgb(241, 245, 249);
            btnCancel.Location = new Point(246, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnCancel.Size = new Size(96, 36);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirm.BorderColor = Color.FromArgb(13, 148, 136);
            btnConfirm.BorderRadius = 8;
            btnConfirm.BorderThickness = 1;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.CustomizableEdges = customizableEdges9;
            btnConfirm.DialogResult = DialogResult.OK;
            btnConfirm.FillColor = Color.FromArgb(13, 148, 136);
            btnConfirm.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.HoverState.BorderColor = Color.FromArgb(15, 118, 110);
            btnConfirm.HoverState.FillColor = Color.FromArgb(15, 118, 110);
            btnConfirm.Location = new Point(352, 14);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnConfirm.Size = new Size(104, 36);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Confirm";
            // 
            // ConfirmDialogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(480, 244);
            Controls.Add(bodyPanel);
            Controls.Add(footerPanel);
            Controls.Add(topAccentBar);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfirmDialogForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Confirm Action";
            bodyPanel.ResumeLayout(false);
            iconBadge.ResumeLayout(false);
            detailBadgePanel.ResumeLayout(false);
            footerPanel.ResumeLayout(false);
            footerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse formElipse;
        private Guna.UI2.WinForms.Guna2ShadowForm formShadow;
        private Guna.UI2.WinForms.Guna2DragControl formDrag;
        private Panel topAccentBar;
        private Panel bodyPanel;
        private Guna.UI2.WinForms.Guna2Panel iconBadge;
        private Label lblIcon;
        private Label lblToneTag;
        private Label lblTitle;
        private Guna.UI2.WinForms.Guna2ControlBox closeControlBox;
        private Guna.UI2.WinForms.Guna2Panel detailBadgePanel;
        private Label lblDetailBadge;
        private Label lblMessage;
        private Panel footerPanel;
        private Panel footerDivider;
        private Label lblFooterHint;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnConfirm;
    }
}
