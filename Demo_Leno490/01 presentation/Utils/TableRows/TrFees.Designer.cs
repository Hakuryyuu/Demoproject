namespace Demo_Leno490._01_presentation.Utils
{
    partial class TrFees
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
            lblUntil = new MetroSet_UI.Controls.MetroSetLabel();
            lblProvision = new MetroSet_UI.Controls.MetroSetLabel();
            lblName = new MetroSet_UI.Controls.MetroSetLabel();
            btnLblEdit = new LinkLabel();
            btnLblDelete = new LinkLabel();
            lblFrom = new MetroSet_UI.Controls.MetroSetLabel();
            SuspendLayout();
            // 
            // lblUntil
            // 
            lblUntil.Font = new Font("Segoe UI Light", 10F);
            lblUntil.IsDerivedStyle = true;
            lblUntil.Location = new Point(450, 20);
            lblUntil.Name = "lblUntil";
            lblUntil.Size = new Size(38, 23);
            lblUntil.Style = MetroSet_UI.Enums.Style.Light;
            lblUntil.StyleManager = null;
            lblUntil.TabIndex = 1;
            lblUntil.Text = "0.00";
            lblUntil.ThemeAuthor = "Narwin";
            lblUntil.ThemeName = "MetroLite";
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
            lblProvision.Text = "EUR";
            lblProvision.ThemeAuthor = "Narwin";
            lblProvision.ThemeName = "MetroLite";
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI Light", 10F);
            lblName.IsDerivedStyle = true;
            lblName.Location = new Point(56, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(138, 23);
            lblName.Style = MetroSet_UI.Enums.Style.Light;
            lblName.StyleManager = null;
            lblName.TabIndex = 4;
            lblName.Text = "createdAt";
            lblName.ThemeAuthor = "Narwin";
            lblName.ThemeName = "MetroLite";
            // 
            // btnLblEdit
            // 
            btnLblEdit.AutoSize = true;
            btnLblEdit.LinkBehavior = LinkBehavior.NeverUnderline;
            btnLblEdit.LinkColor = Color.FromArgb(64, 64, 64);
            btnLblEdit.Location = new Point(1338, 20);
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
            btnLblDelete.Location = new Point(1373, 20);
            btnLblDelete.Name = "btnLblDelete";
            btnLblDelete.Size = new Size(19, 15);
            btnLblDelete.TabIndex = 6;
            btnLblDelete.TabStop = true;
            btnLblDelete.Text = "✖️";
            btnLblDelete.Click += BtnDelete_Click;
            // 
            // lblFrom
            // 
            lblFrom.Font = new Font("Segoe UI Light", 10F);
            lblFrom.IsDerivedStyle = true;
            lblFrom.Location = new Point(351, 20);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(38, 23);
            lblFrom.Style = MetroSet_UI.Enums.Style.Light;
            lblFrom.StyleManager = null;
            lblFrom.TabIndex = 7;
            lblFrom.Text = "0.00";
            lblFrom.ThemeAuthor = "Narwin";
            lblFrom.ThemeName = "MetroLite";
            // 
            // TrFees
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(lblFrom);
            Controls.Add(btnLblDelete);
            Controls.Add(btnLblEdit);
            Controls.Add(lblName);
            Controls.Add(lblProvision);
            Controls.Add(lblUntil);
            Name = "TrFees";
            Size = new Size(3404, 54);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MetroSet_UI.Controls.MetroSetLabel lblUntil;
        private MetroSet_UI.Controls.MetroSetLabel lblProvision;
        private MetroSet_UI.Controls.MetroSetLabel lblExample;
        private MetroSet_UI.Controls.MetroSetLabel lblName;
        private LinkLabel btnLblEdit;
        private LinkLabel btnLblDelete;
        private LinkLabel lblStoreName;
        private MetroSet_UI.Controls.MetroSetLabel lblFrom;
    }
}
