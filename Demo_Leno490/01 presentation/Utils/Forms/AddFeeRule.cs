/* CLASS: AddFeeRule
 * CREATED: 2025-12-10
 * DESC: Form for editing and adding Fee Rules (Gebührenstaffel).
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Leno490.Models.Dbo;
using MetroSet_UI.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo_Leno490._01_presentation.Utils.Forms
{
    public partial class AddFeeRule : MetroSetForm
    {

        public FeeRulesDbo Result { get; set; } = new();

        public AddFeeRule(List<ProductGroupDbo> productGroups, FeeRulesDbo fr = null)
        {
            InitializeComponent();

            if (fr != null)
            {
                this.Text = "STAFFEL BEARBEITEN";
                Result.Id = fr.Id;
                Result.ProductGroups = fr.ProductGroups;
                Result.ProductGroupsId = fr.ProductGroupsId;

                tbxFrom.Text = fr.From.ToString();
                tbxUntil.Text = fr.Until.ToString();
                tbxProvision.Text = fr.Provision.ToString();
            }

            cbProductGroup.DataSource = productGroups;
            cbProductGroup.DisplayMember = "Name";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // To-Do: Add proper Error handling
            try
            {

                Result.From = Convert.ToDouble(tbxFrom.Text);
                Result.Until = Convert.ToDouble(tbxUntil.Text);
                Result.Provision = Convert.ToDouble(tbxProvision.Text);
                Result.ProductGroups = (ProductGroupDbo)cbProductGroup.SelectedItem;
                Result.ProductGroupsId = Result.ProductGroups.Id;

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.DialogResult = DialogResult.Abort;
            }           
            this.Close();
        }
    }
}
