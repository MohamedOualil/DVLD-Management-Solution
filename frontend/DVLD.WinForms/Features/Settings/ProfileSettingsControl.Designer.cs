namespace DVLD.WinForms.Features.Settings
{
    partial class ProfileSettingsControl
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

            cardProfile = new Guna.UI2.WinForms.Guna2Panel();
            profileCardLayout = new System.Windows.Forms.TableLayoutPanel();
            profileHeaderPanel = new System.Windows.Forms.Panel();
            pnlHeaderAccent = new Guna.UI2.WinForms.Guna2Panel();
            lblSectionTitle = new System.Windows.Forms.Label();
            lblSectionSubtitle = new System.Windows.Forms.Label();
            lblRequiredHint = new System.Windows.Forms.Label();
            profileHeaderDivider = new System.Windows.Forms.Panel();
            profileSectionsLayout = new System.Windows.Forms.TableLayoutPanel();
            lblGroupIdentity = new System.Windows.Forms.Label();
            identityRowGrid = new System.Windows.Forms.TableLayoutPanel();
            pnlFirstName = new System.Windows.Forms.Panel();
            lblFirstName = new System.Windows.Forms.Label();
            _txtFirstName = new Guna.UI2.WinForms.Guna2TextBox();
            pnlSecondName = new System.Windows.Forms.Panel();
            lblSecondName = new System.Windows.Forms.Label();
            _txtSecondName = new Guna.UI2.WinForms.Guna2TextBox();
            pnlThirdName = new System.Windows.Forms.Panel();
            lblThirdName = new System.Windows.Forms.Label();
            _txtThirdName = new Guna.UI2.WinForms.Guna2TextBox();
            pnlLastName = new System.Windows.Forms.Panel();
            lblLastName = new System.Windows.Forms.Label();
            _txtLastName = new Guna.UI2.WinForms.Guna2TextBox();
            lblGroupContact = new System.Windows.Forms.Label();
            contactRowGrid = new System.Windows.Forms.TableLayoutPanel();
            pnlNationalNo = new System.Windows.Forms.Panel();
            lblNationalNo = new System.Windows.Forms.Label();
            _txtNationalNo = new Guna.UI2.WinForms.Guna2TextBox();
            pnlPhone = new System.Windows.Forms.Panel();
            lblPhone = new System.Windows.Forms.Label();
            _txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            pnlEmail = new System.Windows.Forms.Panel();
            lblEmail = new System.Windows.Forms.Label();
            _txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            lblGroupAddress = new System.Windows.Forms.Label();
            addressRowGrid = new System.Windows.Forms.TableLayoutPanel();
            pnlCity = new System.Windows.Forms.Panel();
            lblCity = new System.Windows.Forms.Label();
            _txtCity = new Guna.UI2.WinForms.Guna2TextBox();
            pnlState = new System.Windows.Forms.Panel();
            lblState = new System.Windows.Forms.Label();
            _txtState = new Guna.UI2.WinForms.Guna2TextBox();
            pnlStreet = new System.Windows.Forms.Panel();
            lblStreet = new System.Windows.Forms.Label();
            _txtStreet = new Guna.UI2.WinForms.Guna2TextBox();
            profileFooterDivider = new System.Windows.Forms.Panel();
            profileFooterBar = new System.Windows.Forms.TableLayoutPanel();
            _lblFeedback = new System.Windows.Forms.Label();
            _btnSaveProfile = new Guna.UI2.WinForms.Guna2Button();

            cardProfile.SuspendLayout();
            profileCardLayout.SuspendLayout();
            profileHeaderPanel.SuspendLayout();
            profileSectionsLayout.SuspendLayout();
            identityRowGrid.SuspendLayout();
            pnlFirstName.SuspendLayout();
            pnlSecondName.SuspendLayout();
            pnlThirdName.SuspendLayout();
            pnlLastName.SuspendLayout();
            contactRowGrid.SuspendLayout();
            pnlNationalNo.SuspendLayout();
            pnlPhone.SuspendLayout();
            pnlEmail.SuspendLayout();
            addressRowGrid.SuspendLayout();
            pnlCity.SuspendLayout();
            pnlState.SuspendLayout();
            pnlStreet.SuspendLayout();
            profileFooterBar.SuspendLayout();
            SuspendLayout();

            // 
            // cardProfile
            // 
            cardProfile.BackColor = System.Drawing.Color.Transparent;
            cardProfile.BorderColor = System.Drawing.Color.FromArgb(220, 230, 238);
            cardProfile.BorderRadius = 12;
            cardProfile.BorderThickness = 1;
            cardProfile.Controls.Add(profileCardLayout);
            cardProfile.CustomizableEdges = customizableEdges1;
            cardProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            cardProfile.FillColor = System.Drawing.Color.White;
            cardProfile.Location = new System.Drawing.Point(0, 0);
            cardProfile.Name = "cardProfile";
            cardProfile.Padding = new System.Windows.Forms.Padding(22, 16, 22, 14);
            cardProfile.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cardProfile.Size = new System.Drawing.Size(971, 404);
            cardProfile.TabIndex = 0;

            // 
            // profileCardLayout
            // 
            profileCardLayout.BackColor = System.Drawing.Color.Transparent;
            profileCardLayout.ColumnCount = 1;
            profileCardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            profileCardLayout.Controls.Add(profileHeaderPanel, 0, 0);
            profileCardLayout.Controls.Add(profileHeaderDivider, 0, 1);
            profileCardLayout.Controls.Add(profileSectionsLayout, 0, 2);
            profileCardLayout.Controls.Add(profileFooterDivider, 0, 3);
            profileCardLayout.Controls.Add(profileFooterBar, 0, 4);
            profileCardLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            profileCardLayout.Location = new System.Drawing.Point(22, 16);
            profileCardLayout.Margin = new System.Windows.Forms.Padding(0);
            profileCardLayout.Name = "profileCardLayout";
            profileCardLayout.RowCount = 5;
            profileCardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            profileCardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            profileCardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            profileCardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            profileCardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            profileCardLayout.Size = new System.Drawing.Size(927, 374);
            profileCardLayout.TabIndex = 0;

            // 
            // profileHeaderPanel
            // 
            profileHeaderPanel.BackColor = System.Drawing.Color.Transparent;
            profileHeaderPanel.Controls.Add(pnlHeaderAccent);
            profileHeaderPanel.Controls.Add(lblSectionTitle);
            profileHeaderPanel.Controls.Add(lblSectionSubtitle);
            profileHeaderPanel.Controls.Add(lblRequiredHint);
            profileHeaderPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            profileHeaderPanel.Location = new System.Drawing.Point(0, 0);
            profileHeaderPanel.Margin = new System.Windows.Forms.Padding(0);
            profileHeaderPanel.Name = "profileHeaderPanel";
            profileHeaderPanel.Size = new System.Drawing.Size(927, 42);
            profileHeaderPanel.TabIndex = 0;

            // 
            // pnlHeaderAccent
            // 
            pnlHeaderAccent.BackColor = System.Drawing.Color.Transparent;
            pnlHeaderAccent.BorderRadius = 2;
            pnlHeaderAccent.CustomizableEdges = customizableEdges3;
            pnlHeaderAccent.FillColor = System.Drawing.Color.FromArgb(13, 148, 136);
            pnlHeaderAccent.Location = new System.Drawing.Point(0, 6);
            pnlHeaderAccent.Name = "pnlHeaderAccent";
            pnlHeaderAccent.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlHeaderAccent.Size = new System.Drawing.Size(4, 28);
            pnlHeaderAccent.TabIndex = 0;

            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSectionTitle.Location = new System.Drawing.Point(12, 1);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new System.Drawing.Size(173, 19);
            lblSectionTitle.TabIndex = 1;
            lblSectionTitle.Text = "Personal & Contact Details";
            lblSectionTitle.UseMnemonic = false;

            // 
            // lblSectionSubtitle
            // 
            lblSectionSubtitle.AutoSize = true;
            lblSectionSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            lblSectionSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSectionSubtitle.Location = new System.Drawing.Point(12, 21);
            lblSectionSubtitle.Name = "lblSectionSubtitle";
            lblSectionSubtitle.Size = new System.Drawing.Size(420, 13);
            lblSectionSubtitle.TabIndex = 2;
            lblSectionSubtitle.Text = "Keep your operator identity, contact channels, and residential address up to date.";
            lblSectionSubtitle.UseMnemonic = false;

            // 
            // lblRequiredHint
            // 
            lblRequiredHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblRequiredHint.AutoSize = true;
            lblRequiredHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblRequiredHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblRequiredHint.Location = new System.Drawing.Point(787, 12);
            lblRequiredHint.Name = "lblRequiredHint";
            lblRequiredHint.Size = new System.Drawing.Size(140, 13);
            lblRequiredHint.TabIndex = 3;
            lblRequiredHint.Text = "Fields marked * are required";
            lblRequiredHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lblRequiredHint.UseMnemonic = false;

            // 
            // profileHeaderDivider
            // 
            profileHeaderDivider.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            profileHeaderDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            profileHeaderDivider.Location = new System.Drawing.Point(0, 42);
            profileHeaderDivider.Margin = new System.Windows.Forms.Padding(0);
            profileHeaderDivider.Name = "profileHeaderDivider";
            profileHeaderDivider.Size = new System.Drawing.Size(927, 1);
            profileHeaderDivider.TabIndex = 1;

            // 
            // profileSectionsLayout
            // 
            profileSectionsLayout.AutoScroll = true;
            profileSectionsLayout.BackColor = System.Drawing.Color.Transparent;
            profileSectionsLayout.ColumnCount = 1;
            profileSectionsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            profileSectionsLayout.Controls.Add(lblGroupIdentity, 0, 0);
            profileSectionsLayout.Controls.Add(identityRowGrid, 0, 1);
            profileSectionsLayout.Controls.Add(lblGroupContact, 0, 2);
            profileSectionsLayout.Controls.Add(contactRowGrid, 0, 3);
            profileSectionsLayout.Controls.Add(lblGroupAddress, 0, 4);
            profileSectionsLayout.Controls.Add(addressRowGrid, 0, 5);
            profileSectionsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            profileSectionsLayout.Location = new System.Drawing.Point(0, 49);
            profileSectionsLayout.Margin = new System.Windows.Forms.Padding(0, 6, 0, 4);
            profileSectionsLayout.Name = "profileSectionsLayout";
            profileSectionsLayout.RowCount = 6;
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            profileSectionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            profileSectionsLayout.Size = new System.Drawing.Size(927, 271);
            profileSectionsLayout.TabIndex = 2;

            // 
            // lblGroupIdentity
            // 
            lblGroupIdentity.BackColor = System.Drawing.Color.Transparent;
            lblGroupIdentity.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGroupIdentity.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblGroupIdentity.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            lblGroupIdentity.Location = new System.Drawing.Point(0, 0);
            lblGroupIdentity.Margin = new System.Windows.Forms.Padding(0);
            lblGroupIdentity.Name = "lblGroupIdentity";
            lblGroupIdentity.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            lblGroupIdentity.Size = new System.Drawing.Size(927, 22);
            lblGroupIdentity.TabIndex = 0;
            lblGroupIdentity.Text = "IDENTITY & LEGAL NAME";
            lblGroupIdentity.UseMnemonic = false;

            // 
            // identityRowGrid
            // 
            identityRowGrid.BackColor = System.Drawing.Color.Transparent;
            identityRowGrid.ColumnCount = 4;
            identityRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            identityRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            identityRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            identityRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            identityRowGrid.Controls.Add(pnlFirstName, 0, 0);
            identityRowGrid.Controls.Add(pnlSecondName, 1, 0);
            identityRowGrid.Controls.Add(pnlThirdName, 2, 0);
            identityRowGrid.Controls.Add(pnlLastName, 3, 0);
            identityRowGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            identityRowGrid.Location = new System.Drawing.Point(0, 22);
            identityRowGrid.Margin = new System.Windows.Forms.Padding(0);
            identityRowGrid.Name = "identityRowGrid";
            identityRowGrid.RowCount = 1;
            identityRowGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            identityRowGrid.Size = new System.Drawing.Size(927, 70);
            identityRowGrid.TabIndex = 1;

            // 
            // pnlFirstName
            // 
            pnlFirstName.BackColor = System.Drawing.Color.Transparent;
            pnlFirstName.Controls.Add(lblFirstName);
            pnlFirstName.Controls.Add(_txtFirstName);
            pnlFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlFirstName.Location = new System.Drawing.Point(0, 0);
            pnlFirstName.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            pnlFirstName.Name = "pnlFirstName";
            pnlFirstName.Size = new System.Drawing.Size(224, 70);
            pnlFirstName.TabIndex = 0;

            lblFirstName.AutoSize = true;
            lblFirstName.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblFirstName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFirstName.Location = new System.Drawing.Point(0, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "FIRST NAME *";
            lblFirstName.UseMnemonic = false;

            _txtFirstName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtFirstName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtFirstName.BorderRadius = 8;
            _txtFirstName.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtFirstName.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtFirstName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtFirstName.FocusedState.FillColor = System.Drawing.Color.White;
            _txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtFirstName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtFirstName.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtFirstName.Location = new System.Drawing.Point(0, 17);
            _txtFirstName.Name = "_txtFirstName";
            _txtFirstName.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtFirstName.PlaceholderText = "First name";
            _txtFirstName.Size = new System.Drawing.Size(224, 36);
            _txtFirstName.TabIndex = 1;

            // 
            // pnlSecondName
            // 
            pnlSecondName.BackColor = System.Drawing.Color.Transparent;
            pnlSecondName.Controls.Add(lblSecondName);
            pnlSecondName.Controls.Add(_txtSecondName);
            pnlSecondName.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlSecondName.Location = new System.Drawing.Point(238, 0);
            pnlSecondName.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            pnlSecondName.Name = "pnlSecondName";
            pnlSecondName.Size = new System.Drawing.Size(217, 70);
            pnlSecondName.TabIndex = 1;

            lblSecondName.AutoSize = true;
            lblSecondName.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblSecondName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblSecondName.Location = new System.Drawing.Point(0, 0);
            lblSecondName.Name = "lblSecondName";
            lblSecondName.TabIndex = 0;
            lblSecondName.Text = "SECOND NAME";
            lblSecondName.UseMnemonic = false;

            _txtSecondName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtSecondName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtSecondName.BorderRadius = 8;
            _txtSecondName.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtSecondName.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtSecondName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtSecondName.FocusedState.FillColor = System.Drawing.Color.White;
            _txtSecondName.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtSecondName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtSecondName.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtSecondName.Location = new System.Drawing.Point(0, 17);
            _txtSecondName.Name = "_txtSecondName";
            _txtSecondName.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtSecondName.PlaceholderText = "Second name";
            _txtSecondName.Size = new System.Drawing.Size(217, 36);
            _txtSecondName.TabIndex = 1;

            // 
            // pnlThirdName
            // 
            pnlThirdName.BackColor = System.Drawing.Color.Transparent;
            pnlThirdName.Controls.Add(lblThirdName);
            pnlThirdName.Controls.Add(_txtThirdName);
            pnlThirdName.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlThirdName.Location = new System.Drawing.Point(469, 0);
            pnlThirdName.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            pnlThirdName.Name = "pnlThirdName";
            pnlThirdName.Size = new System.Drawing.Size(217, 70);
            pnlThirdName.TabIndex = 2;

            lblThirdName.AutoSize = true;
            lblThirdName.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblThirdName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblThirdName.Location = new System.Drawing.Point(0, 0);
            lblThirdName.Name = "lblThirdName";
            lblThirdName.TabIndex = 0;
            lblThirdName.Text = "THIRD NAME";
            lblThirdName.UseMnemonic = false;

            _txtThirdName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtThirdName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtThirdName.BorderRadius = 8;
            _txtThirdName.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtThirdName.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtThirdName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtThirdName.FocusedState.FillColor = System.Drawing.Color.White;
            _txtThirdName.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtThirdName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtThirdName.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtThirdName.Location = new System.Drawing.Point(0, 17);
            _txtThirdName.Name = "_txtThirdName";
            _txtThirdName.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtThirdName.PlaceholderText = "Third name (optional)";
            _txtThirdName.Size = new System.Drawing.Size(217, 36);
            _txtThirdName.TabIndex = 1;

            // 
            // pnlLastName
            // 
            pnlLastName.BackColor = System.Drawing.Color.Transparent;
            pnlLastName.Controls.Add(lblLastName);
            pnlLastName.Controls.Add(_txtLastName);
            pnlLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlLastName.Location = new System.Drawing.Point(700, 0);
            pnlLastName.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            pnlLastName.Name = "pnlLastName";
            pnlLastName.Size = new System.Drawing.Size(227, 70);
            pnlLastName.TabIndex = 3;

            lblLastName.AutoSize = true;
            lblLastName.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblLastName.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblLastName.Location = new System.Drawing.Point(0, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.TabIndex = 0;
            lblLastName.Text = "LAST NAME *";
            lblLastName.UseMnemonic = false;

            _txtLastName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtLastName.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtLastName.BorderRadius = 8;
            _txtLastName.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtLastName.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtLastName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtLastName.FocusedState.FillColor = System.Drawing.Color.White;
            _txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtLastName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtLastName.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtLastName.Location = new System.Drawing.Point(0, 17);
            _txtLastName.Name = "_txtLastName";
            _txtLastName.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtLastName.PlaceholderText = "Last name";
            _txtLastName.Size = new System.Drawing.Size(227, 36);
            _txtLastName.TabIndex = 1;

            // 
            // lblGroupContact
            // 
            lblGroupContact.BackColor = System.Drawing.Color.Transparent;
            lblGroupContact.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGroupContact.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblGroupContact.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            lblGroupContact.Location = new System.Drawing.Point(0, 92);
            lblGroupContact.Margin = new System.Windows.Forms.Padding(0);
            lblGroupContact.Name = "lblGroupContact";
            lblGroupContact.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            lblGroupContact.Size = new System.Drawing.Size(927, 24);
            lblGroupContact.TabIndex = 2;
            lblGroupContact.Text = "CONTACT & REGISTRY ID";
            lblGroupContact.UseMnemonic = false;

            // 
            // contactRowGrid
            // 
            contactRowGrid.BackColor = System.Drawing.Color.Transparent;
            contactRowGrid.ColumnCount = 3;
            contactRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            contactRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            contactRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            contactRowGrid.Controls.Add(pnlNationalNo, 0, 0);
            contactRowGrid.Controls.Add(pnlPhone, 1, 0);
            contactRowGrid.Controls.Add(pnlEmail, 2, 0);
            contactRowGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            contactRowGrid.Location = new System.Drawing.Point(0, 116);
            contactRowGrid.Margin = new System.Windows.Forms.Padding(0);
            contactRowGrid.Name = "contactRowGrid";
            contactRowGrid.RowCount = 1;
            contactRowGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            contactRowGrid.Size = new System.Drawing.Size(927, 70);
            contactRowGrid.TabIndex = 3;

            // 
            // pnlNationalNo
            // 
            pnlNationalNo.BackColor = System.Drawing.Color.Transparent;
            pnlNationalNo.Controls.Add(lblNationalNo);
            pnlNationalNo.Controls.Add(_txtNationalNo);
            pnlNationalNo.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlNationalNo.Location = new System.Drawing.Point(0, 0);
            pnlNationalNo.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            pnlNationalNo.Name = "pnlNationalNo";
            pnlNationalNo.Size = new System.Drawing.Size(252, 70);
            pnlNationalNo.TabIndex = 0;

            lblNationalNo.AutoSize = true;
            lblNationalNo.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblNationalNo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblNationalNo.Location = new System.Drawing.Point(0, 0);
            lblNationalNo.Name = "lblNationalNo";
            lblNationalNo.TabIndex = 0;
            lblNationalNo.Text = "NATIONAL NO (READ-ONLY)";
            lblNationalNo.UseMnemonic = false;

            _txtNationalNo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtNationalNo.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            _txtNationalNo.BorderRadius = 8;
            _txtNationalNo.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            _txtNationalNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            _txtNationalNo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            _txtNationalNo.IconLeft = Properties.Resources.icons8_id_card_30;
            _txtNationalNo.IconLeftSize = new System.Drawing.Size(16, 16);
            _txtNationalNo.Location = new System.Drawing.Point(0, 17);
            _txtNationalNo.Name = "_txtNationalNo";
            _txtNationalNo.PlaceholderText = "—";
            _txtNationalNo.ReadOnly = true;
            _txtNationalNo.Size = new System.Drawing.Size(252, 36);
            _txtNationalNo.TabIndex = 1;
            _txtNationalNo.TabStop = false;

            // 
            // pnlPhone
            // 
            pnlPhone.BackColor = System.Drawing.Color.Transparent;
            pnlPhone.Controls.Add(lblPhone);
            pnlPhone.Controls.Add(_txtPhone);
            pnlPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPhone.Location = new System.Drawing.Point(266, 0);
            pnlPhone.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            pnlPhone.Name = "pnlPhone";
            pnlPhone.Size = new System.Drawing.Size(301, 70);
            pnlPhone.TabIndex = 1;

            lblPhone.AutoSize = true;
            lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblPhone.Location = new System.Drawing.Point(0, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.TabIndex = 0;
            lblPhone.Text = "PHONE NUMBER *";
            lblPhone.UseMnemonic = false;

            _txtPhone.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtPhone.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtPhone.BorderRadius = 8;
            _txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtPhone.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtPhone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtPhone.FocusedState.FillColor = System.Drawing.Color.White;
            _txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtPhone.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtPhone.Location = new System.Drawing.Point(0, 17);
            _txtPhone.Name = "_txtPhone";
            _txtPhone.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtPhone.PlaceholderText = "+1 (555) 000-0000";
            _txtPhone.Size = new System.Drawing.Size(301, 36);
            _txtPhone.TabIndex = 1;

            // 
            // pnlEmail
            // 
            pnlEmail.BackColor = System.Drawing.Color.Transparent;
            pnlEmail.Controls.Add(lblEmail);
            pnlEmail.Controls.Add(_txtEmail);
            pnlEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEmail.Location = new System.Drawing.Point(581, 0);
            pnlEmail.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Size = new System.Drawing.Size(346, 70);
            pnlEmail.TabIndex = 2;

            lblEmail.AutoSize = true;
            lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblEmail.Location = new System.Drawing.Point(0, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 0;
            lblEmail.Text = "EMAIL ADDRESS";
            lblEmail.UseMnemonic = false;

            _txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtEmail.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtEmail.BorderRadius = 8;
            _txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtEmail.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtEmail.FocusedState.FillColor = System.Drawing.Color.White;
            _txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtEmail.IconLeft = Properties.Resources.icons8_email_30;
            _txtEmail.IconLeftSize = new System.Drawing.Size(16, 16);
            _txtEmail.Location = new System.Drawing.Point(0, 17);
            _txtEmail.Name = "_txtEmail";
            _txtEmail.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtEmail.PlaceholderText = "admin@dvld.gov";
            _txtEmail.Size = new System.Drawing.Size(346, 36);
            _txtEmail.TabIndex = 1;

            // 
            // lblGroupAddress
            // 
            lblGroupAddress.BackColor = System.Drawing.Color.Transparent;
            lblGroupAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGroupAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblGroupAddress.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            lblGroupAddress.Location = new System.Drawing.Point(0, 186);
            lblGroupAddress.Margin = new System.Windows.Forms.Padding(0);
            lblGroupAddress.Name = "lblGroupAddress";
            lblGroupAddress.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            lblGroupAddress.Size = new System.Drawing.Size(927, 24);
            lblGroupAddress.TabIndex = 4;
            lblGroupAddress.Text = "RESIDENTIAL ADDRESS";
            lblGroupAddress.UseMnemonic = false;

            // 
            // addressRowGrid
            // 
            addressRowGrid.BackColor = System.Drawing.Color.Transparent;
            addressRowGrid.ColumnCount = 3;
            addressRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            addressRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            addressRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            addressRowGrid.Controls.Add(pnlCity, 0, 0);
            addressRowGrid.Controls.Add(pnlState, 1, 0);
            addressRowGrid.Controls.Add(pnlStreet, 2, 0);
            addressRowGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            addressRowGrid.Location = new System.Drawing.Point(0, 210);
            addressRowGrid.Margin = new System.Windows.Forms.Padding(0);
            addressRowGrid.Name = "addressRowGrid";
            addressRowGrid.RowCount = 1;
            addressRowGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            addressRowGrid.Size = new System.Drawing.Size(927, 70);
            addressRowGrid.TabIndex = 5;

            // 
            // pnlCity
            // 
            pnlCity.BackColor = System.Drawing.Color.Transparent;
            pnlCity.Controls.Add(lblCity);
            pnlCity.Controls.Add(_txtCity);
            pnlCity.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlCity.Location = new System.Drawing.Point(0, 0);
            pnlCity.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            pnlCity.Name = "pnlCity";
            pnlCity.Size = new System.Drawing.Size(234, 70);
            pnlCity.TabIndex = 0;

            lblCity.AutoSize = true;
            lblCity.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblCity.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblCity.Location = new System.Drawing.Point(0, 0);
            lblCity.Name = "lblCity";
            lblCity.TabIndex = 0;
            lblCity.Text = "CITY *";
            lblCity.UseMnemonic = false;

            _txtCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtCity.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtCity.BorderRadius = 8;
            _txtCity.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtCity.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtCity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtCity.FocusedState.FillColor = System.Drawing.Color.White;
            _txtCity.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtCity.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtCity.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtCity.Location = new System.Drawing.Point(0, 17);
            _txtCity.Name = "_txtCity";
            _txtCity.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtCity.PlaceholderText = "City";
            _txtCity.Size = new System.Drawing.Size(234, 36);
            _txtCity.TabIndex = 1;

            // 
            // pnlState
            // 
            pnlState.BackColor = System.Drawing.Color.Transparent;
            pnlState.Controls.Add(lblState);
            pnlState.Controls.Add(_txtState);
            pnlState.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlState.Location = new System.Drawing.Point(248, 0);
            pnlState.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            pnlState.Name = "pnlState";
            pnlState.Size = new System.Drawing.Size(227, 70);
            pnlState.TabIndex = 1;

            lblState.AutoSize = true;
            lblState.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblState.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblState.Location = new System.Drawing.Point(0, 0);
            lblState.Name = "lblState";
            lblState.TabIndex = 0;
            lblState.Text = "STATE / PROVINCE *";
            lblState.UseMnemonic = false;

            _txtState.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtState.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtState.BorderRadius = 8;
            _txtState.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtState.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtState.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtState.FocusedState.FillColor = System.Drawing.Color.White;
            _txtState.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtState.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtState.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtState.Location = new System.Drawing.Point(0, 17);
            _txtState.Name = "_txtState";
            _txtState.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtState.PlaceholderText = "State or province";
            _txtState.Size = new System.Drawing.Size(227, 36);
            _txtState.TabIndex = 1;

            // 
            // pnlStreet
            // 
            pnlStreet.BackColor = System.Drawing.Color.Transparent;
            pnlStreet.Controls.Add(lblStreet);
            pnlStreet.Controls.Add(_txtStreet);
            pnlStreet.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlStreet.Location = new System.Drawing.Point(489, 0);
            pnlStreet.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            pnlStreet.Name = "pnlStreet";
            pnlStreet.Size = new System.Drawing.Size(438, 70);
            pnlStreet.TabIndex = 2;

            lblStreet.AutoSize = true;
            lblStreet.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            lblStreet.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStreet.Location = new System.Drawing.Point(0, 0);
            lblStreet.Name = "lblStreet";
            lblStreet.TabIndex = 0;
            lblStreet.Text = "STREET ADDRESS *";
            lblStreet.UseMnemonic = false;

            _txtStreet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            _txtStreet.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _txtStreet.BorderRadius = 8;
            _txtStreet.Cursor = System.Windows.Forms.Cursors.IBeam;
            _txtStreet.FillColor = System.Drawing.Color.FromArgb(248, 250, 252);
            _txtStreet.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _txtStreet.FocusedState.FillColor = System.Drawing.Color.White;
            _txtStreet.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            _txtStreet.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            _txtStreet.HoverState.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtStreet.Location = new System.Drawing.Point(0, 17);
            _txtStreet.Name = "_txtStreet";
            _txtStreet.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _txtStreet.PlaceholderText = "Street name, building, suite";
            _txtStreet.Size = new System.Drawing.Size(438, 36);
            _txtStreet.TabIndex = 1;

            // 
            // profileFooterDivider
            // 
            profileFooterDivider.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            profileFooterDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            profileFooterDivider.Location = new System.Drawing.Point(0, 324);
            profileFooterDivider.Margin = new System.Windows.Forms.Padding(0);
            profileFooterDivider.Name = "profileFooterDivider";
            profileFooterDivider.Size = new System.Drawing.Size(927, 1);
            profileFooterDivider.TabIndex = 3;

            // 
            // profileFooterBar
            // 
            profileFooterBar.BackColor = System.Drawing.Color.Transparent;
            profileFooterBar.ColumnCount = 2;
            profileFooterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            profileFooterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            profileFooterBar.Controls.Add(_lblFeedback, 0, 0);
            profileFooterBar.Controls.Add(_btnSaveProfile, 1, 0);
            profileFooterBar.Dock = System.Windows.Forms.DockStyle.Fill;
            profileFooterBar.Location = new System.Drawing.Point(0, 331);
            profileFooterBar.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            profileFooterBar.Name = "profileFooterBar";
            profileFooterBar.RowCount = 1;
            profileFooterBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            profileFooterBar.Size = new System.Drawing.Size(927, 42);
            profileFooterBar.TabIndex = 4;

            // 
            // _lblFeedback
            // 
            _lblFeedback.AutoEllipsis = true;
            _lblFeedback.BackColor = System.Drawing.Color.Transparent;
            _lblFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            _lblFeedback.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            _lblFeedback.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            _lblFeedback.Location = new System.Drawing.Point(0, 0);
            _lblFeedback.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            _lblFeedback.Name = "_lblFeedback";
            _lblFeedback.Size = new System.Drawing.Size(719, 42);
            _lblFeedback.TabIndex = 0;
            _lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            _lblFeedback.UseMnemonic = false;

            // 
            // _btnSaveProfile
            // 
            _btnSaveProfile.BorderRadius = 8;
            _btnSaveProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            _btnSaveProfile.CustomizableEdges = customizableEdges5;
            _btnSaveProfile.DisabledState.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            _btnSaveProfile.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            _btnSaveProfile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            _btnSaveProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            _btnSaveProfile.FillColor = System.Drawing.Color.FromArgb(13, 148, 136);
            _btnSaveProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            _btnSaveProfile.ForeColor = System.Drawing.Color.White;
            _btnSaveProfile.HoverState.FillColor = System.Drawing.Color.FromArgb(15, 118, 110);
            _btnSaveProfile.Image = Properties.Resources.icons8_check_white_32;
            _btnSaveProfile.ImageOffset = new System.Drawing.Point(-2, 0);
            _btnSaveProfile.ImageSize = new System.Drawing.Size(15, 15);
            _btnSaveProfile.Location = new System.Drawing.Point(739, 2);
            _btnSaveProfile.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            _btnSaveProfile.Name = "_btnSaveProfile";
            _btnSaveProfile.ShadowDecoration.CustomizableEdges = customizableEdges6;
            _btnSaveProfile.Size = new System.Drawing.Size(188, 38);
            _btnSaveProfile.TabIndex = 1;
            _btnSaveProfile.Text = "Save Profile Changes";

            // 
            // ProfileSettingsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 247, 249);
            Controls.Add(cardProfile);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Name = "ProfileSettingsControl";
            Size = new System.Drawing.Size(971, 404);

            cardProfile.ResumeLayout(false);
            profileCardLayout.ResumeLayout(false);
            profileHeaderPanel.ResumeLayout(false);
            profileHeaderPanel.PerformLayout();
            profileSectionsLayout.ResumeLayout(false);
            identityRowGrid.ResumeLayout(false);
            pnlFirstName.ResumeLayout(false);
            pnlFirstName.PerformLayout();
            pnlSecondName.ResumeLayout(false);
            pnlSecondName.PerformLayout();
            pnlThirdName.ResumeLayout(false);
            pnlThirdName.PerformLayout();
            pnlLastName.ResumeLayout(false);
            pnlLastName.PerformLayout();
            contactRowGrid.ResumeLayout(false);
            pnlNationalNo.ResumeLayout(false);
            pnlNationalNo.PerformLayout();
            pnlPhone.ResumeLayout(false);
            pnlPhone.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            addressRowGrid.ResumeLayout(false);
            pnlCity.ResumeLayout(false);
            pnlCity.PerformLayout();
            pnlState.ResumeLayout(false);
            pnlState.PerformLayout();
            pnlStreet.ResumeLayout(false);
            pnlStreet.PerformLayout();
            profileFooterBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel cardProfile;
        private System.Windows.Forms.TableLayoutPanel profileCardLayout;
        private System.Windows.Forms.Panel profileHeaderPanel;
        private Guna.UI2.WinForms.Guna2Panel pnlHeaderAccent;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Label lblSectionSubtitle;
        private System.Windows.Forms.Label lblRequiredHint;
        private System.Windows.Forms.Panel profileHeaderDivider;
        private System.Windows.Forms.TableLayoutPanel profileSectionsLayout;
        private System.Windows.Forms.Label lblGroupIdentity;
        private System.Windows.Forms.TableLayoutPanel identityRowGrid;
        private System.Windows.Forms.Panel pnlFirstName;
        private System.Windows.Forms.Label lblFirstName;
        private Guna.UI2.WinForms.Guna2TextBox _txtFirstName;
        private System.Windows.Forms.Panel pnlSecondName;
        private System.Windows.Forms.Label lblSecondName;
        private Guna.UI2.WinForms.Guna2TextBox _txtSecondName;
        private System.Windows.Forms.Panel pnlThirdName;
        private System.Windows.Forms.Label lblThirdName;
        private Guna.UI2.WinForms.Guna2TextBox _txtThirdName;
        private System.Windows.Forms.Panel pnlLastName;
        private System.Windows.Forms.Label lblLastName;
        private Guna.UI2.WinForms.Guna2TextBox _txtLastName;
        private System.Windows.Forms.Label lblGroupContact;
        private System.Windows.Forms.TableLayoutPanel contactRowGrid;
        private System.Windows.Forms.Panel pnlNationalNo;
        private System.Windows.Forms.Label lblNationalNo;
        private Guna.UI2.WinForms.Guna2TextBox _txtNationalNo;
        private System.Windows.Forms.Panel pnlPhone;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox _txtPhone;
        private System.Windows.Forms.Panel pnlEmail;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox _txtEmail;
        private System.Windows.Forms.Label lblGroupAddress;
        private System.Windows.Forms.TableLayoutPanel addressRowGrid;
        private System.Windows.Forms.Panel pnlCity;
        private System.Windows.Forms.Label lblCity;
        private Guna.UI2.WinForms.Guna2TextBox _txtCity;
        private System.Windows.Forms.Panel pnlState;
        private System.Windows.Forms.Label lblState;
        private Guna.UI2.WinForms.Guna2TextBox _txtState;
        private System.Windows.Forms.Panel pnlStreet;
        private System.Windows.Forms.Label lblStreet;
        private Guna.UI2.WinForms.Guna2TextBox _txtStreet;
        private System.Windows.Forms.Panel profileFooterDivider;
        private System.Windows.Forms.TableLayoutPanel profileFooterBar;
        private System.Windows.Forms.Label _lblFeedback;
        private Guna.UI2.WinForms.Guna2Button _btnSaveProfile;
    }
}
