namespace DVLD.WinForms.Shared.Controls
{
    partial class StatusBannerControl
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
            lblTitle = new Label();
            lblDescription = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoEllipsis = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 118, 110);
            lblTitle.Location = new Point(62, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(893, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Status Notice";
            lblTitle.UseMnemonic = false;
            // 
            // lblDescription
            // 
            lblDescription.AutoEllipsis = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 8.75F);
            lblDescription.ForeColor = Color.FromArgb(51, 65, 85);
            lblDescription.Location = new Point(62, 31);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(893, 18);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Information and eligibility details appear here.";
            lblDescription.UseMnemonic = false;
            // 
            // StatusBannerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(220, 56);
            Name = "StatusBannerControl";
            Size = new Size(971, 60);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblDescription;
    }
}
