/* CLASS: AddProductGroup
 * CREATED: 2025-12-11
 * DESC: Form for adding a new Product Group (Gebührenregel).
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
    public partial class AddProductGroup : MetroSetForm
    {
        public MarketplaceDbo SelectedMarketplace { get; set; }
        public ProductGroupDbo Result { get; set; } = new();

        public AddProductGroup(
            List<MarketplaceDbo> markets,
            ProductGroupDbo pg = null)
        {
            InitializeComponent();

            // If editing an existing Product Group, populate fields
            if (pg != null)
            {
                this.Text = "GEBÜHRENREGEL BEARBEITEN";
                Result.Marketplaces = pg.Marketplaces;
                Result.Id = pg.Id;

                this.tbxProductgroup.Text = pg.Name;
                this.tbxCareFix.Text = pg.CareFix.ToString();
                this.tbxPayment.Text = pg.Payment.ToString();
                this.tbxProvision.Text = pg.Provision.ToString();
                this.tbxSku.Text = pg.Sku;
                this.dtValidFrom.Value = pg.ValidFrom;
                this.dtValidUntil.Value = pg.ValidUntil;

            }

            cbMarketplace.DataSource = markets;
            cbMarketplace.DisplayMember = "Name";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SelectedMarketplace = (MarketplaceDbo)cbMarketplace.SelectedItem;

            // To-Do: Add PROPER Exception handling here
            try
            {
                Result.Name = tbxProductgroup.Text;
                Result.Sku = tbxSku.Text;
                Result.Provision = Convert.ToDouble(tbxProvision.Text);
                Result.Payment = Convert.ToDouble(tbxPayment.Text);
                Result.CareFix = Convert.ToDouble(tbxCareFix.Text);
                Result.ValidFrom = dtValidFrom.Value;
                Result.ValidUntil = dtValidUntil.Value;

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern der Gebührenregel: " + ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
