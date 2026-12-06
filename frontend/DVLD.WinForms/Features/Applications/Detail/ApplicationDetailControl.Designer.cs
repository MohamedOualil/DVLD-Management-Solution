namespace DVLD.WinForms.Features.Applications.Detail
{
    partial class ApplicationDetailControl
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pageLayout = new TableLayoutPanel();
            actionBarPanel = new Panel();
            lblOverviewCaption = new Label();
            btnMoreActions = new Guna.UI2.WinForms.Guna2Button();
            EditButton = new Guna.UI2.WinForms.Guna2Button();
            moreActionsMenu = new ContextMenuStrip(components);
            cancelApplicationMenuItem = new ToolStripMenuItem();
            detailsLayout = new TableLayoutPanel();
            applicationMetadataCard = new DVLD.WinForms.Shared.Controls.ApplicationMetadataCardControl();
            applicantPanel = new Guna.UI2.WinForms.Guna2Panel();
            personDetailControl1 = new DVLD.WinForms.Features.Persons.Detail.PersonDetailControl();
            testRoadmapControl = new DVLD.WinForms.Shared.Controls.TestRoadmapControl();
            pageActionFooter = new DVLD.WinForms.Shared.Controls.PageActionFooterControl();
            pageLayout.SuspendLayout();
            actionBarPanel.SuspendLayout();
            moreActionsMenu.SuspendLayout();
            detailsLayout.SuspendLayout();
            applicantPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pageLayout
            // 
            pageLayout.AutoSize = true;
            pageLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pageLayout.ColumnCount = 1;
            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.Controls.Add(actionBarPanel, 0, 0);
            pageLayout.Controls.Add(detailsLayout, 0, 1);
            pageLayout.Controls.Add(testRoadmapControl, 0, 3);
            pageLayout.Controls.Add(pageActionFooter, 0, 5);
            pageLayout.Dock = DockStyle.Top;
            pageLayout.Location = new Point(0, 0);
            pageLayout.Margin = new Padding(0);
            pageLayout.MinimumSize = new Size(760, 0);
            pageLayout.Name = "pageLayout";
            pageLayout.Padding = new Padding(16);
            pageLayout.RowCount = 6;
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 289F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pageLayout.Size = new Size(1003, 627);
            pageLayout.TabIndex = 0;
            // 
            // actionBarPanel
            // 
            actionBarPanel.BackColor = Color.Transparent;
            actionBarPanel.Controls.Add(lblOverviewCaption);
            actionBarPanel.Controls.Add(btnMoreActions);
            actionBarPanel.Controls.Add(EditButton);
            actionBarPanel.Dock = DockStyle.Fill;
            actionBarPanel.Location = new Point(16, 16);
            actionBarPanel.Margin = new Padding(0, 0, 0, 6);
            actionBarPanel.Name = "actionBarPanel";
            actionBarPanel.Size = new Size(971, 36);
            actionBarPanel.TabIndex = 0;
            // 
            // lblOverviewCaption
            // 
            lblOverviewCaption.AutoSize = true;
            lblOverviewCaption.BackColor = Color.Transparent;
            lblOverviewCaption.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblOverviewCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblOverviewCaption.Location = new Point(2, 8);
            lblOverviewCaption.Name = "lblOverviewCaption";
            lblOverviewCaption.Size = new Size(141, 19);
            lblOverviewCaption.TabIndex = 0;
            lblOverviewCaption.Text = "Application Overview";
            lblOverviewCaption.UseMnemonic = false;
            // 
            // btnMoreActions
            // 
            btnMoreActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMoreActions.BackColor = Color.Transparent;
            btnMoreActions.BorderColor = Color.FromArgb(226, 232, 240);
            btnMoreActions.BorderRadius = 8;
            btnMoreActions.BorderThickness = 1;
            btnMoreActions.Cursor = Cursors.Hand;
            btnMoreActions.CustomizableEdges = customizableEdges5;
            btnMoreActions.DisabledState.BorderColor = Color.FromArgb(226, 232, 240);
            btnMoreActions.DisabledState.FillColor = Color.FromArgb(241, 245, 249);
            btnMoreActions.DisabledState.ForeColor = Color.FromArgb(148, 163, 184);
            btnMoreActions.FillColor = Color.White;
            btnMoreActions.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMoreActions.ForeColor = Color.FromArgb(71, 85, 105);
            btnMoreActions.HoverState.BorderColor = Color.FromArgb(203, 213, 225);
            btnMoreActions.HoverState.FillColor = Color.FromArgb(248, 250, 252);
            btnMoreActions.Location = new Point(785, 1);
            btnMoreActions.Name = "btnMoreActions";
            btnMoreActions.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnMoreActions.Size = new Size(36, 34);
            btnMoreActions.TabIndex = 2;
            btnMoreActions.Text = "⋯";
            btnMoreActions.Click += btnMoreActions_Click;
            // 
            // EditButton
            // 
            EditButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            EditButton.BorderColor = Color.FromArgb(13, 148, 136);
            EditButton.BorderRadius = 8;
            EditButton.BorderThickness = 1;
            EditButton.Cursor = Cursors.Hand;
            EditButton.CustomizableEdges = customizableEdges7;
            EditButton.DisabledState.BorderColor = Color.FromArgb(226, 232, 240);
            EditButton.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            EditButton.DisabledState.ForeColor = Color.FromArgb(148, 163, 184);
            EditButton.FillColor = Color.FromArgb(13, 148, 136);
            EditButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            EditButton.ForeColor = Color.White;
            EditButton.HoverState.BorderColor = Color.FromArgb(15, 118, 110);
            EditButton.HoverState.FillColor = Color.FromArgb(15, 118, 110);
            EditButton.Image = Properties.Resources.icons8_edit_white_32;
            EditButton.ImageSize = new Size(15, 15);
            EditButton.Location = new Point(829, 1);
            EditButton.Name = "EditButton";
            EditButton.ShadowDecoration.CustomizableEdges = customizableEdges8;
            EditButton.Size = new Size(142, 34);
            EditButton.TabIndex = 1;
            EditButton.Text = "Edit Application";
            EditButton.TextOffset = new Point(4, 0);
            EditButton.Click += EditButton_Click;
            // 
            // moreActionsMenu
            // 
            moreActionsMenu.Items.AddRange(new ToolStripItem[] { cancelApplicationMenuItem });
            moreActionsMenu.Name = "moreActionsMenu";
            moreActionsMenu.Size = new Size(195, 48);
            // 
            // cancelApplicationMenuItem
            // 
            cancelApplicationMenuItem.Image = Properties.Resources.icons8_delete_30;
            cancelApplicationMenuItem.Name = "cancelApplicationMenuItem";
            cancelApplicationMenuItem.Size = new Size(194, 22);
            cancelApplicationMenuItem.Tag = "destructive";
            cancelApplicationMenuItem.Text = "Cancel Application";
            cancelApplicationMenuItem.Click += CancelButton_Click;
            // 
            // detailsLayout
            // 
            detailsLayout.ColumnCount = 2;
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            detailsLayout.Controls.Add(applicationMetadataCard, 0, 0);
            detailsLayout.Controls.Add(applicantPanel, 1, 0);
            detailsLayout.Dock = DockStyle.Fill;
            detailsLayout.Location = new Point(16, 58);
            detailsLayout.Margin = new Padding(0);
            detailsLayout.Name = "detailsLayout";
            detailsLayout.RowCount = 1;
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailsLayout.Size = new Size(971, 289);
            detailsLayout.TabIndex = 1;
            // 
            // applicationMetadataCard
            // 
            applicationMetadataCard.BackColor = Color.Transparent;
            applicationMetadataCard.Dock = DockStyle.Fill;
            applicationMetadataCard.Font = new Font("Segoe UI", 9F);
            applicationMetadataCard.Location = new Point(0, 0);
            applicationMetadataCard.Margin = new Padding(0);
            applicationMetadataCard.MinimumSize = new Size(380, 289);
            applicationMetadataCard.Name = "applicationMetadataCard";
            applicationMetadataCard.Size = new Size(427, 289);
            applicationMetadataCard.TabIndex = 0;
            // 
            // applicantPanel
            // 
            applicantPanel.BorderColor = Color.FromArgb(220, 230, 238);
            applicantPanel.BorderRadius = 12;
            applicantPanel.BorderThickness = 1;
            applicantPanel.Controls.Add(personDetailControl1);
            applicantPanel.CustomizableEdges = customizableEdges11;
            applicantPanel.Dock = DockStyle.Fill;
            applicantPanel.FillColor = Color.White;
            applicantPanel.Location = new Point(441, 0);
            applicantPanel.Margin = new Padding(14, 0, 0, 0);
            applicantPanel.Name = "applicantPanel";
            applicantPanel.Padding = new Padding(12);
            applicantPanel.ShadowDecoration.CustomizableEdges = customizableEdges12;
            applicantPanel.Size = new Size(530, 289);
            applicantPanel.TabIndex = 1;
            // 
            // personDetailControl1
            // 
            personDetailControl1.BackColor = Color.White;
            personDetailControl1.Dock = DockStyle.Fill;
            personDetailControl1.Font = new Font("Segoe UI", 9F);
            personDetailControl1.Location = new Point(12, 12);
            personDetailControl1.Name = "personDetailControl1";
            personDetailControl1.Size = new Size(506, 265);
            personDetailControl1.TabIndex = 0;
            // 
            // testRoadmapControl
            // 
            testRoadmapControl.BackColor = Color.Transparent;
            testRoadmapControl.Dock = DockStyle.Fill;
            testRoadmapControl.Font = new Font("Segoe UI", 9F);
            testRoadmapControl.Location = new Point(16, 357);
            testRoadmapControl.Margin = new Padding(0);
            testRoadmapControl.MinimumSize = new Size(710, 188);
            testRoadmapControl.Name = "testRoadmapControl";
            testRoadmapControl.Size = new Size(971, 188);
            testRoadmapControl.TabIndex = 2;
            // 
            // pageActionFooter
            // 
            pageActionFooter.BackColor = Color.Transparent;
            pageActionFooter.Dock = DockStyle.Fill;
            pageActionFooter.Font = new Font("Segoe UI", 9F);
            pageActionFooter.HintText = "Licence details are available after the application is completed.";
            pageActionFooter.Location = new Point(16, 555);
            pageActionFooter.Margin = new Padding(0);
            pageActionFooter.MinimumSize = new Size(520, 56);
            pageActionFooter.Name = "pageActionFooter";
            pageActionFooter.PrimaryButtonEnabled = false;
            pageActionFooter.PrimaryButtonText = "Show Licence";
            pageActionFooter.SecondaryButtonText = "Cancel Edit";
            pageActionFooter.ShowSecondaryButton = false;
            pageActionFooter.Size = new Size(971, 56);
            pageActionFooter.TabIndex = 3;
            // 
            // ApplicationDetailControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 247, 249);
            Controls.Add(pageLayout);
            Font = new Font("Segoe UI", 9F);
            Name = "ApplicationDetailControl";
            Size = new Size(1003, 627);
            pageLayout.ResumeLayout(false);
            actionBarPanel.ResumeLayout(false);
            actionBarPanel.PerformLayout();
            moreActionsMenu.ResumeLayout(false);
            detailsLayout.ResumeLayout(false);
            applicantPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel pageLayout;
        private Panel actionBarPanel;
        private Label lblOverviewCaption;
        private Guna.UI2.WinForms.Guna2Button btnMoreActions;
        private Guna.UI2.WinForms.Guna2Button EditButton;
        private ContextMenuStrip moreActionsMenu;
        private ToolStripMenuItem cancelApplicationMenuItem;
        private TableLayoutPanel detailsLayout;
        private Shared.Controls.ApplicationMetadataCardControl applicationMetadataCard;
        private Guna.UI2.WinForms.Guna2Panel applicantPanel;
        private Persons.Detail.PersonDetailControl personDetailControl1;
        private Shared.Controls.TestRoadmapControl testRoadmapControl;
        private Shared.Controls.PageActionFooterControl pageActionFooter;
    }
}
