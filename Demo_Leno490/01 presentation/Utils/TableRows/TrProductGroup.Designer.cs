namespace Demo_Leno490._01_presentation.Utils
{
    partial class TrProductGroup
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
            lblSku = new MetroSet_UI.Controls.MetroSetLabel();
            lblProvision = new MetroSet_UI.Controls.MetroSetLabel();
            lblPayment = new MetroSet_UI.Controls.MetroSetLabel();
            lblCareFix = new MetroSet_UI.Controls.MetroSetLabel();
            btnLblEdit = new LinkLabel();
            btnLblDelete = new LinkLabel();
            lblProductGroup = new LinkLabel();
            rbtnStatus = new MetroSet_UI.Controls.MetroSetRadioButton();
            lblMarketplace = new Label();
            lblValidFromTil = new MetroSet_UI.Controls.MetroSetLabel();
            SuspendLayout();
            // 
            // lblSku
            // 
            lblSku.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSku.IsDerivedStyle = true;
            lblSku.Location = new Point(562, 20);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(90, 23);
            lblSku.Style = MetroSet_UI.Enums.Style.Light;
            lblSku.StyleManager = null;
            lblSku.TabIndex = 1;
            lblSku.Text = "DEFAULT-*";
            lblSku.ThemeAuthor = "Narwin";
            lblSku.ThemeName = "MetroLite";
            // 
            // lblProvision
            // 
            lblProvision.Font = new Font("Segoe UI Light", 10F);
            lblProvision.IsDerivedStyle = true;
            lblProvision.Location = new Point(683, 20);
            lblProvision.Name = "lblProvision";
            lblProvision.Size = new Size(100, 23);
            lblProvision.Style = MetroSet_UI.Enums.Style.Light;
            lblProvision.StyleManager = null;
            lblProvision.TabIndex = 2;
            lblProvision.Text = "1";
            lblProvision.ThemeAuthor = "Narwin";
            lblProvision.ThemeName = "MetroLite";
            // 
            // lblPayment
            // 
            lblPayment.Font = new Font("Segoe UI Light", 10F);
            lblPayment.IsDerivedStyle = true;
            lblPayment.Location = new Point(845, 20);
            lblPayment.Name = "lblPayment";
            lblPayment.RightToLeft = RightToLeft.Yes;
            lblPayment.Size = new Size(100, 23);
            lblPayment.Style = MetroSet_UI.Enums.Style.Light;
            lblPayment.StyleManager = null;
            lblPayment.TabIndex = 3;
            lblPayment.Text = "2";
            lblPayment.ThemeAuthor = "Narwin";
            lblPayment.ThemeName = "MetroLite";
            // 
            // lblCareFix
            // 
            lblCareFix.Font = new Font("Segoe UI Light", 10F);
            lblCareFix.IsDerivedStyle = true;
            lblCareFix.Location = new Point(1099, 20);
            lblCareFix.Name = "lblCareFix";
            lblCareFix.Size = new Size(138, 23);
            lblCareFix.Style = MetroSet_UI.Enums.Style.Light;
            lblCareFix.StyleManager = null;
            lblCareFix.TabIndex = 4;
            lblCareFix.Text = "1.22";
            lblCareFix.ThemeAuthor = "Narwin";
            lblCareFix.ThemeName = "MetroLite";
            // 
            // btnLblEdit
            // 
            btnLblEdit.AutoSize = true;
            btnLblEdit.LinkBehavior = LinkBehavior.NeverUnderline;
            btnLblEdit.LinkColor = Color.FromArgb(64, 64, 64);
            btnLblEdit.Location = new Point(1606, 20);
            btnLblEdit.Name = "btnLblEdit";
            btnLblEdit.Size = new Size(19, 15);
            btnLblEdit.TabIndex = 5;
            btnLblEdit.TabStop = true;
            btnLblEdit.Text = "✏️";
            btnLblEdit.Click += BtnEdit_Click;
            // 
            // btnLblDelete
            // 
            btnLblDelete.AutoSize = true;
            btnLblDelete.LinkBehavior = LinkBehavior.NeverUnderline;
            btnLblDelete.LinkColor = Color.FromArgb(64, 64, 64);
            btnLblDelete.Location = new Point(1641, 20);
            btnLblDelete.Name = "btnLblDelete";
            btnLblDelete.Size = new Size(19, 15);
            btnLblDelete.TabIndex = 6;
            btnLblDelete.TabStop = true;
            btnLblDelete.Text = "✖️";
            btnLblDelete.Click += BtnDelete_Click;
            // 
            // lblProductGroup
            // 
            lblProductGroup.AutoSize = true;
            lblProductGroup.LinkColor = Color.FromArgb(0, 64, 64);
            lblProductGroup.Location = new Point(372, 20);
            lblProductGroup.Name = "lblProductGroup";
            lblProductGroup.Size = new Size(60, 15);
            lblProductGroup.TabIndex = 7;
            lblProductGroup.TabStop = true;
            lblProductGroup.Text = "linkLabel1";
            // 
            // rbtnStatus
            // 
            rbtnStatus.BackgroundColor = Color.White;
            rbtnStatus.BorderColor = Color.FromArgb(155, 155, 155);
            rbtnStatus.Checked = false;
            rbtnStatus.CheckSignColor = Color.FromArgb(65, 177, 225);
            rbtnStatus.CheckState = MetroSet_UI.Enums.CheckState.Unchecked;
            rbtnStatus.DisabledBorderColor = Color.FromArgb(205, 205, 205);
            rbtnStatus.Enabled = false;
            rbtnStatus.Font = new Font("Segoe UI Light", 10F);
            rbtnStatus.Group = 0;
            rbtnStatus.IsDerivedStyle = true;
            rbtnStatus.Location = new Point(33, 20);
            rbtnStatus.Name = "rbtnStatus";
            rbtnStatus.Size = new Size(75, 17);
            rbtnStatus.Style = MetroSet_UI.Enums.Style.Light;
            rbtnStatus.StyleManager = null;
            rbtnStatus.TabIndex = 8;
            rbtnStatus.ThemeAuthor = "Narwin";
            rbtnStatus.ThemeName = "MetroLite";
            // 
            // lblMarketplace
            // 
            lblMarketplace.AutoSize = true;
            lblMarketplace.ForeColor = Color.FromArgb(64, 64, 64);
            lblMarketplace.Location = new Point(156, 20);
            lblMarketplace.Name = "lblMarketplace";
            lblMarketplace.Size = new Size(85, 15);
            lblMarketplace.TabIndex = 11;
            lblMarketplace.Text = "lblMarketplace";
            // 
            // lblValidFromTil
            // 
            lblValidFromTil.Font = new Font("Segoe UI Light", 10F);
            lblValidFromTil.IsDerivedStyle = true;
            lblValidFromTil.Location = new Point(1291, 20);
            lblValidFromTil.Name = "lblValidFromTil";
            lblValidFromTil.Size = new Size(260, 23);
            lblValidFromTil.Style = MetroSet_UI.Enums.Style.Light;
            lblValidFromTil.StyleManager = null;
            lblValidFromTil.TabIndex = 12;
            lblValidFromTil.Text = "01.01.2016 - 11.11.2016";
            lblValidFromTil.ThemeAuthor = "Narwin";
            lblValidFromTil.ThemeName = "MetroLite";
            // 
            // TrProductGroup
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(lblValidFromTil);
            Controls.Add(lblMarketplace);
            Controls.Add(rbtnStatus);
            Controls.Add(lblProductGroup);
            Controls.Add(btnLblDelete);
            Controls.Add(btnLblEdit);
            Controls.Add(lblCareFix);
            Controls.Add(lblPayment);
            Controls.Add(lblProvision);
            Controls.Add(lblSku);
            Name = "TrProductGroup";
            Size = new Size(3404, 54);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MetroSet_UI.Controls.MetroSetLabel lblSku;
        private MetroSet_UI.Controls.MetroSetLabel lblProvision;
        private MetroSet_UI.Controls.MetroSetLabel lblPayment;
        private MetroSet_UI.Controls.MetroSetLabel lblCareFix;
        private LinkLabel btnLblEdit;
        private LinkLabel btnLblDelete;
        private LinkLabel lblProductGroup;
        private MetroSet_UI.Controls.MetroSetRadioButton rbtnStatus;
        private Label lblMarketplace;
        private MetroSet_UI.Controls.MetroSetLabel lblValidFromTil;
    }
}
