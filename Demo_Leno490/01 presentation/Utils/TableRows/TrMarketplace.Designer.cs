namespace Demo_Leno490._01_presentation.Utils
{
    partial class TrMarketplace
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
            lblFeeMonthly = new MetroSet_UI.Controls.MetroSetLabel();
            lblCurrency = new MetroSet_UI.Controls.MetroSetLabel();
            lblCreatedBy = new MetroSet_UI.Controls.MetroSetLabel();
            lblCreatedAt = new MetroSet_UI.Controls.MetroSetLabel();
            btnLblEdit = new LinkLabel();
            btnLblDelete = new LinkLabel();
            lblNameOfStore = new LinkLabel();
            SuspendLayout();
            // 
            // lblFeeMonthly
            // 
            lblFeeMonthly.Font = new Font("Segoe UI Light", 10F);
            lblFeeMonthly.IsDerivedStyle = true;
            lblFeeMonthly.Location = new Point(639, 20);
            lblFeeMonthly.Name = "lblFeeMonthly";
            lblFeeMonthly.Size = new Size(38, 23);
            lblFeeMonthly.Style = MetroSet_UI.Enums.Style.Light;
            lblFeeMonthly.StyleManager = null;
            lblFeeMonthly.TabIndex = 1;
            lblFeeMonthly.Text = "0.00";
            lblFeeMonthly.ThemeAuthor = "Narwin";
            lblFeeMonthly.ThemeName = "MetroLite";
            // 
            // lblCurrency
            // 
            lblCurrency.Font = new Font("Segoe UI Light", 10F);
            lblCurrency.IsDerivedStyle = true;
            lblCurrency.Location = new Point(683, 20);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(100, 23);
            lblCurrency.Style = MetroSet_UI.Enums.Style.Light;
            lblCurrency.StyleManager = null;
            lblCurrency.TabIndex = 2;
            lblCurrency.Text = "EUR";
            lblCurrency.ThemeAuthor = "Narwin";
            lblCurrency.ThemeName = "MetroLite";
            // 
            // lblCreatedBy
            // 
            lblCreatedBy.Font = new Font("Segoe UI Light", 10F);
            lblCreatedBy.IsDerivedStyle = true;
            lblCreatedBy.Location = new Point(845, 20);
            lblCreatedBy.Name = "lblCreatedBy";
            lblCreatedBy.Size = new Size(100, 23);
            lblCreatedBy.Style = MetroSet_UI.Enums.Style.Light;
            lblCreatedBy.StyleManager = null;
            lblCreatedBy.TabIndex = 3;
            lblCreatedBy.Text = "createdBy";
            lblCreatedBy.ThemeAuthor = "Narwin";
            lblCreatedBy.ThemeName = "MetroLite";
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.Font = new Font("Segoe UI Light", 10F);
            lblCreatedAt.IsDerivedStyle = true;
            lblCreatedAt.Location = new Point(1173, 20);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(138, 23);
            lblCreatedAt.Style = MetroSet_UI.Enums.Style.Light;
            lblCreatedAt.StyleManager = null;
            lblCreatedAt.TabIndex = 4;
            lblCreatedAt.Text = "createdAt";
            lblCreatedAt.ThemeAuthor = "Narwin";
            lblCreatedAt.ThemeName = "MetroLite";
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
            // lblNameOfStore
            // 
            lblNameOfStore.AutoSize = true;
            lblNameOfStore.LinkColor = Color.FromArgb(0, 64, 64);
            lblNameOfStore.Location = new Point(153, 20);
            lblNameOfStore.Name = "lblNameOfStore";
            lblNameOfStore.Size = new Size(60, 15);
            lblNameOfStore.TabIndex = 7;
            lblNameOfStore.TabStop = true;
            lblNameOfStore.Text = "linkLabel1";
            // 
            // TrMarketplace
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(lblNameOfStore);
            Controls.Add(btnLblDelete);
            Controls.Add(btnLblEdit);
            Controls.Add(lblCreatedAt);
            Controls.Add(lblCreatedBy);
            Controls.Add(lblCurrency);
            Controls.Add(lblFeeMonthly);
            Name = "TrMarketplace";
            Size = new Size(3404, 54);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MetroSet_UI.Controls.MetroSetLabel lblFeeMonthly;
        private MetroSet_UI.Controls.MetroSetLabel lblCurrency;
        private MetroSet_UI.Controls.MetroSetLabel lblCreatedBy;
        private MetroSet_UI.Controls.MetroSetLabel lblCreatedAt;
        private LinkLabel btnLblEdit;
        private LinkLabel btnLblDelete;
        private LinkLabel lblStoreName;
        private LinkLabel lblNameOfStore;
    }
}
