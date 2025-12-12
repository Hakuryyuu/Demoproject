/* CLASS: AddMarketplace
 * CREATED: 2025-12-10
 * DESC: Form for editing and adding Marketplaces (Marktplätze).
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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo_Leno490._01_presentation.Utils.Forms
{
    public partial class AddMarketplace : MetroSetForm
    {

        public MarketplaceDbo Result { get; set; } = new();

        public AddMarketplace(MarketplaceDbo marketplace = null)
        {
            InitializeComponent();

            // If an existing marketplace is provided, we are in edit mode
            if (marketplace != null)
            {
                this.Text = "MARKTPLATZ BEARBEITEN";

                tbxName.Text = marketplace.Name;
                tbxLink.Text = marketplace.Link;
                tbxFee.Text = marketplace.MontlyFee.ToString();
                this.Result.Id = marketplace.Id;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // To-Do: Add proper Exception handling here
            try
            {
                this.Result.Link = tbxLink.Text ?? String.Empty;
                this.Result.Name = tbxName.Text ?? String.Empty;                
                this.Result.MontlyFee = Convert.ToDouble(tbxFee.Text);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.DialogResult = DialogResult.Abort;
            }           
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
