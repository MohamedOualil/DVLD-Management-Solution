namespace DVLD.WinForms.Features.Settings
{
    partial class SettingsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();

            pageLayout = new System.Windows.Forms.TableLayoutPanel();
            pageHeader = new Shared.Controls.PageHeaderControl();
            _identityBannerCard = new Guna.UI2.WinForms.Guna2Panel();
            identityLayout = new System.Windows.Forms.TableLayoutPanel();
            identityLeftLayout = new System.Windows.Forms.TableLayoutPanel();
            pnlAvatarFrame = new Guna.UI2.WinForms.Guna2Panel();
            _pbAvatar = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            _lblAvatarInitials = new System.Windows.Forms.Label();
            identityTextPanel = new System.Windows.Forms.Panel();
            _lblProfileName = new System.Windows.Forms.Label();
            _lblProfileSubtitle = new System.Windows.Forms.Label();
            _btnChangePhoto = new Guna.UI2.WinForms.Guna2Button();
            navTabsTrack = new Guna.UI2.WinForms.Guna2Panel();
            navTabsLayout = new System.Windows.Forms.TableLayoutPanel();
            _btnTabEditProfile = new Guna.UI2.WinForms.Guna2Button();
            _btnTabChangePassword = new Guna.UI2.WinForms.Guna2Button();
            statusBanner = new Shared.Controls.StatusBannerControl();
            contentHost = new System.Windows.Forms.Panel();
            _profileSettingsControl = new ProfileSettingsControl();
            _passwordSecurityControl = new PasswordSecurityControl();

            pageLayout.SuspendLayout();
            _identityBannerCard.SuspendLayout();
            identityLayout.SuspendLayout();
            identityLeftLayout.SuspendLayout();
            pnlAvatarFrame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_pbAvatar).BeginInit();
            _pbAvatar.SuspendLayout();
            identityTextPanel.SuspendLayout();
            navTabsTrack.SuspendLayout();
            navTabsLayout.SuspendLayout();
            contentHost.SuspendLayout();
            SuspendLayout();

            // 
            // pageLayout
            // 
            pageLayout.BackColor = System.Drawing.Color.Transparent;
            pageLayout.ColumnCount = 1;
            pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pageLayout.Controls.Add(pageHeader, 0, 0);
            pageLayout.Controls.Add(_identityBannerCard, 0, 2);
            pageLayout.Controls.Add(statusBanner, 0, 4);
            pageLayout.Controls.Add(contentHost, 0, 6);
            pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            pageLayout.Location = new System.Drawing.Point(0, 0);
            pageLayout.Margin = new System.Windows.Forms.Padding(0);
            pageLayout.Name = "pageLayout";
            pageLayout.Padding = new System.Windows.Forms.Padding(16);
            pageLayout.RowCount = 7;
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pageLayout.Size = new System.Drawing.Size(1020, 676);
            pageLayout.TabIndex = 0;

            // 
            // pageHeader
            // 
            pageHeader.BackColor = System.Drawing.Color.Transparent;
            pageHeader.BadgeText = "● Administrator";
            pageHeader.BadgeTone = Shared.Controls.HeaderBadgeTone.Info;
            pageHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            pageHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            pageHeader.IconText = "AC";
            pageHeader.Location = new System.Drawing.Point(16, 16);
            pageHeader.Margin = new System.Windows.Forms.Padding(0);
            pageHeader.MinimumSize = new System.Drawing.Size(520, 68);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowBackButton = false;
            pageHeader.Size = new System.Drawing.Size(988, 68);
            pageHeader.Subtitle = "Manage your personal identity record and authentication credentials";
            pageHeader.TabIndex = 0;
            pageHeader.Title = "Account & Operator Settings";

            // 
            // _identityBannerCard
            // 
            _identityBannerCard.BackColor = System.Drawing.Color.Transparent;
            _identityBannerCard.BorderColor = System.Drawing.Color.FromArgb(220, 230, 238);
            _identityBannerCard.BorderRadius = 12;
            _identityBannerCard.BorderThickness = 1;
            _identityBannerCard.Controls.Add(identityLayout);
            _identityBannerCard.CustomizableEdges = customizableEdges1;
            _identityBannerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            _identityBannerCard.FillColor = System.Drawing.Color.White;
            _identityBannerCard.Location = new System.Drawing.Point(16, 92);
            _identityBannerCard.Margin = new System.Windows.Forms.Padding(0);
            _identityBannerCard.Name = "_identityBannerCard";
            _identityBannerCard.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            _identityBannerCard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            _identityBannerCard.Size = new System.Drawing.Size(988, 82);
            _identityBannerCard.TabIndex = 1;

            // 
            // identityLayout
            // 
            identityLayout.BackColor = System.Drawing.Color.Transparent;
            identityLayout.ColumnCount = 2;
            identityLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            identityLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            identityLayout.Controls.Add(identityLeftLayout, 0, 0);
            identityLayout.Controls.Add(navTabsTrack, 1, 0);
            identityLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            identityLayout.Location = new System.Drawing.Point(18, 12);
            identityLayout.Margin = new System.Windows.Forms.Padding(0);
            identityLayout.Name = "identityLayout";
            identityLayout.RowCount = 1;
            identityLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            identityLayout.Size = new System.Drawing.Size(952, 58);
            identityLayout.TabIndex = 0;

            // 
            // identityLeftLayout
            // 
            identityLeftLayout.BackColor = System.Drawing.Color.Transparent;
            identityLeftLayout.ColumnCount = 3;
            identityLeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            identityLeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            identityLeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            identityLeftLayout.Controls.Add(pnlAvatarFrame, 0, 0);
            identityLeftLayout.Controls.Add(identityTextPanel, 1, 0);
            identityLeftLayout.Controls.Add(_btnChangePhoto, 2, 0);
            identityLeftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            identityLeftLayout.Location = new System.Drawing.Point(0, 0);
            identityLeftLayout.Margin = new System.Windows.Forms.Padding(0);
            identityLeftLayout.Name = "identityLeftLayout";
            identityLeftLayout.RowCount = 1;
            identityLeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            identityLeftLayout.Size = new System.Drawing.Size(592, 58);
            identityLeftLayout.TabIndex = 0;

            // 
            // pnlAvatarFrame
            // 
            pnlAvatarFrame.BackColor = System.Drawing.Color.Transparent;
            pnlAvatarFrame.BorderColor = System.Drawing.Color.FromArgb(153, 246, 228);
            pnlAvatarFrame.BorderRadius = 27;
            pnlAvatarFrame.BorderThickness = 1;
            pnlAvatarFrame.Controls.Add(_pbAvatar);
            pnlAvatarFrame.CustomizableEdges = customizableEdges3;
            pnlAvatarFrame.FillColor = System.Drawing.Color.FromArgb(204, 251, 241);
            pnlAvatarFrame.Location = new System.Drawing.Point(0, 2);
            pnlAvatarFrame.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            pnlAvatarFrame.Name = "pnlAvatarFrame";
            pnlAvatarFrame.Padding = new System.Windows.Forms.Padding(2);
            pnlAvatarFrame.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlAvatarFrame.Size = new System.Drawing.Size(54, 54);
            pnlAvatarFrame.TabIndex = 0;

            // 
            // _pbAvatar
            // 
            _pbAvatar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _pbAvatar.Controls.Add(_lblAvatarInitials);
            _pbAvatar.Dock = System.Windows.Forms.DockStyle.Fill;
            _pbAvatar.ImageRotate = 0F;
            _pbAvatar.Location = new System.Drawing.Point(2, 2);
            _pbAvatar.Name = "_pbAvatar";
            _pbAvatar.ShadowDecoration.CustomizableEdges = customizableEdges5;
            _pbAvatar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            _pbAvatar.Size = new System.Drawing.Size(50, 50);
            _pbAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            _pbAvatar.TabIndex = 0;
            _pbAvatar.TabStop = false;

            // 
            // _lblAvatarInitials
            // 
            _lblAvatarInitials.BackColor = System.Drawing.Color.Transparent;
            _lblAvatarInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblAvatarInitials.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            _lblAvatarInitials.ForeColor = System.Drawing.Color.White;
            _lblAvatarInitials.Location = new System.Drawing.Point(0, 0);
            _lblAvatarInitials.Name = "_lblAvatarInitials";
            _lblAvatarInitials.Size = new System.Drawing.Size(50, 50);
            _lblAvatarInitials.TabIndex = 0;
            _lblAvatarInitials.Text = "OP";
            _lblAvatarInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            _lblAvatarInitials.UseMnemonic = false;

            // 
            // identityTextPanel
            // 
            identityTextPanel.BackColor = System.Drawing.Color.Transparent;
            identityTextPanel.Controls.Add(_lblProfileName);
            identityTextPanel.Controls.Add(_lblProfileSubtitle);
            identityTextPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            identityTextPanel.Location = new System.Drawing.Point(66, 0);
            identityTextPanel.Margin = new System.Windows.Forms.Padding(0);
            identityTextPanel.Name = "identityTextPanel";
            identityTextPanel.Size = new System.Drawing.Size(392, 58);
            identityTextPanel.TabIndex = 1;

            // 
            // _lblProfileName
            // 
            _lblProfileName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _lblProfileName.AutoEllipsis = true;
            _lblProfileName.BackColor = System.Drawing.Color.Transparent;
            _lblProfileName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            _lblProfileName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _lblProfileName.Location = new System.Drawing.Point(2, 6);
            _lblProfileName.Name = "_lblProfileName";
            _lblProfileName.Size = new System.Drawing.Size(380, 23);
            _lblProfileName.TabIndex = 0;
            _lblProfileName.Text = "Operator Account";
            _lblProfileName.UseMnemonic = false;

            // 
            // _lblProfileSubtitle
            // 
            _lblProfileSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _lblProfileSubtitle.AutoEllipsis = true;
            _lblProfileSubtitle.BackColor = System.Drawing.Color.Transparent;
            _lblProfileSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            _lblProfileSubtitle.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _lblProfileSubtitle.Location = new System.Drawing.Point(2, 31);
            _lblProfileSubtitle.Name = "_lblProfileSubtitle";
            _lblProfileSubtitle.Size = new System.Drawing.Size(380, 18);
            _lblProfileSubtitle.TabIndex = 1;
            _lblProfileSubtitle.Text = "Administrator";
            _lblProfileSubtitle.UseMnemonic = false;

            // 
            // _btnChangePhoto
            // 
            _btnChangePhoto.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _btnChangePhoto.BorderRadius = 8;
            _btnChangePhoto.BorderThickness = 1;
            _btnChangePhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnChangePhoto.CustomizableEdges = customizableEdges6;
            _btnChangePhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            _btnChangePhoto.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _btnChangePhoto.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            _btnChangePhoto.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _btnChangePhoto.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _btnChangePhoto.HoverState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            _btnChangePhoto.Image = Properties.Resources.icons8_edit_30;
            _btnChangePhoto.ImageOffset = new System.Drawing.Point(-2, 0);
            _btnChangePhoto.ImageSize = new System.Drawing.Size(15, 15);
            _btnChangePhoto.Location = new System.Drawing.Point(464, 11);
            _btnChangePhoto.Margin = new System.Windows.Forms.Padding(6, 11, 0, 11);
            _btnChangePhoto.Name = "_btnChangePhoto";
            _btnChangePhoto.ShadowDecoration.CustomizableEdges = customizableEdges7;
            _btnChangePhoto.Size = new System.Drawing.Size(128, 36);
            _btnChangePhoto.TabIndex = 2;
            _btnChangePhoto.Text = "Change Photo";

            // 
            // navTabsTrack
            // 
            navTabsTrack.BackColor = System.Drawing.Color.Transparent;
            navTabsTrack.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            navTabsTrack.BorderRadius = 10;
            navTabsTrack.BorderThickness = 1;
            navTabsTrack.Controls.Add(navTabsLayout);
            navTabsTrack.CustomizableEdges = customizableEdges8;
            navTabsTrack.Dock = System.Windows.Forms.DockStyle.Fill;
            navTabsTrack.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            navTabsTrack.Location = new System.Drawing.Point(606, 7);
            navTabsTrack.Margin = new System.Windows.Forms.Padding(14, 7, 0, 7);
            navTabsTrack.MinimumSize = new System.Drawing.Size(320, 36);
            navTabsTrack.Name = "navTabsTrack";
            navTabsTrack.Padding = new System.Windows.Forms.Padding(4);
            navTabsTrack.ShadowDecoration.CustomizableEdges = customizableEdges9;
            navTabsTrack.Size = new System.Drawing.Size(346, 44);
            navTabsTrack.TabIndex = 1;

            // 
            // navTabsLayout
            // 
            navTabsLayout.BackColor = System.Drawing.Color.Transparent;
            navTabsLayout.ColumnCount = 2;
            navTabsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            navTabsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            navTabsLayout.Controls.Add(_btnTabEditProfile, 0, 0);
            navTabsLayout.Controls.Add(_btnTabChangePassword, 1, 0);
            navTabsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            navTabsLayout.Location = new System.Drawing.Point(4, 4);
            navTabsLayout.Margin = new System.Windows.Forms.Padding(0);
            navTabsLayout.Name = "navTabsLayout";
            navTabsLayout.RowCount = 1;
            navTabsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            navTabsLayout.Size = new System.Drawing.Size(338, 36);
            navTabsLayout.TabIndex = 0;

            // 
            // _btnTabEditProfile
            // 
            _btnTabEditProfile.BorderRadius = 7;
            _btnTabEditProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnTabEditProfile.CustomizableEdges = customizableEdges10;
            _btnTabEditProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            _btnTabEditProfile.FillColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _btnTabEditProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            _btnTabEditProfile.ForeColor = System.Drawing.Color.White;
            _btnTabEditProfile.Location = new System.Drawing.Point(2, 2);
            _btnTabEditProfile.Margin = new System.Windows.Forms.Padding(2);
            _btnTabEditProfile.Name = "_btnTabEditProfile";
            _btnTabEditProfile.ShadowDecoration.CustomizableEdges = customizableEdges11;
            _btnTabEditProfile.Size = new System.Drawing.Size(165, 32);
            _btnTabEditProfile.TabIndex = 0;
            _btnTabEditProfile.Text = "Profile Details";

            // 
            // _btnTabChangePassword
            // 
            _btnTabChangePassword.BorderRadius = 7;
            _btnTabChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnTabChangePassword.CustomizableEdges = customizableEdges12;
            _btnTabChangePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            _btnTabChangePassword.FillColor = System.Drawing.Color.Transparent;
            _btnTabChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            _btnTabChangePassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            _btnTabChangePassword.Location = new System.Drawing.Point(171, 2);
            _btnTabChangePassword.Margin = new System.Windows.Forms.Padding(2);
            _btnTabChangePassword.Name = "_btnTabChangePassword";
            _btnTabChangePassword.ShadowDecoration.CustomizableEdges = customizableEdges13;
            _btnTabChangePassword.Size = new System.Drawing.Size(165, 32);
            _btnTabChangePassword.TabIndex = 1;
            _btnTabChangePassword.Text = "Password & Security";
            _btnTabChangePassword.TextFormatNoPrefix = true;

            // 
            // statusBanner
            // 
            statusBanner.BackColor = System.Drawing.Color.Transparent;
            statusBanner.Description = "Review or update your personal identity details below. Changes sync with your DVLD operator account.";
            statusBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            statusBanner.Font = new System.Drawing.Font("Segoe UI", 9F);
            statusBanner.Location = new System.Drawing.Point(16, 182);
            statusBanner.Margin = new System.Windows.Forms.Padding(0);
            statusBanner.Name = "statusBanner";
            statusBanner.Size = new System.Drawing.Size(988, 60);
            statusBanner.TabIndex = 2;
            statusBanner.Title = "Operator Profile Ready";
            statusBanner.Tone = Shared.Controls.HeaderBadgeTone.Info;

            // 
            // contentHost
            // 
            contentHost.AutoScroll = true;
            contentHost.BackColor = System.Drawing.Color.Transparent;
            contentHost.Controls.Add(_profileSettingsControl);
            contentHost.Controls.Add(_passwordSecurityControl);
            contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            contentHost.Location = new System.Drawing.Point(16, 250);
            contentHost.Margin = new System.Windows.Forms.Padding(0);
            contentHost.Name = "contentHost";
            contentHost.Size = new System.Drawing.Size(988, 410);
            contentHost.TabIndex = 3;

            // 
            // _profileSettingsControl
            // 
            _profileSettingsControl.BackColor = System.Drawing.Color.FromArgb(243, 247, 249);
            _profileSettingsControl.Dock = System.Windows.Forms.DockStyle.Fill;
            _profileSettingsControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            _profileSettingsControl.Location = new System.Drawing.Point(0, 0);
            _profileSettingsControl.Name = "_profileSettingsControl";
            _profileSettingsControl.Size = new System.Drawing.Size(988, 410);
            _profileSettingsControl.TabIndex = 0;

            // 
            // _passwordSecurityControl
            // 
            _passwordSecurityControl.BackColor = System.Drawing.Color.FromArgb(243, 247, 249);
            _passwordSecurityControl.Dock = System.Windows.Forms.DockStyle.Fill;
            _passwordSecurityControl.Font = new System.Drawing.Font("Segoe UI", 9F);
            _passwordSecurityControl.Location = new System.Drawing.Point(0, 0);
            _passwordSecurityControl.Name = "_passwordSecurityControl";
            _passwordSecurityControl.Size = new System.Drawing.Size(988, 410);
            _passwordSecurityControl.TabIndex = 1;
            _passwordSecurityControl.Visible = false;

            // 
            // SettingsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 247, 249);
            Controls.Add(pageLayout);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(780, 640);
            Name = "SettingsControl";
            Size = new System.Drawing.Size(1020, 676);
            Load += SettingsControl_Load;

            pageLayout.ResumeLayout(false);
            _identityBannerCard.ResumeLayout(false);
            identityLayout.ResumeLayout(false);
            identityLeftLayout.ResumeLayout(false);
            pnlAvatarFrame.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_pbAvatar).EndInit();
            _pbAvatar.ResumeLayout(false);
            identityTextPanel.ResumeLayout(false);
            navTabsTrack.ResumeLayout(false);
            navTabsLayout.ResumeLayout(false);
            contentHost.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel pageLayout;
        private Shared.Controls.PageHeaderControl pageHeader;
        private Guna.UI2.WinForms.Guna2Panel _identityBannerCard;
        private System.Windows.Forms.TableLayoutPanel identityLayout;
        private System.Windows.Forms.TableLayoutPanel identityLeftLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlAvatarFrame;
        private Guna.UI2.WinForms.Guna2CirclePictureBox _pbAvatar;
        private System.Windows.Forms.Label _lblAvatarInitials;
        private System.Windows.Forms.Panel identityTextPanel;
        private System.Windows.Forms.Label _lblProfileName;
        private System.Windows.Forms.Label _lblProfileSubtitle;
        private Guna.UI2.WinForms.Guna2Button _btnChangePhoto;
        private Guna.UI2.WinForms.Guna2Panel navTabsTrack;
        private System.Windows.Forms.TableLayoutPanel navTabsLayout;
        private Guna.UI2.WinForms.Guna2Button _btnTabEditProfile;
        private Guna.UI2.WinForms.Guna2Button _btnTabChangePassword;
        private Shared.Controls.StatusBannerControl statusBanner;
        private System.Windows.Forms.Panel contentHost;
        private ProfileSettingsControl _profileSettingsControl;
        private PasswordSecurityControl _passwordSecurityControl;
    }
}
