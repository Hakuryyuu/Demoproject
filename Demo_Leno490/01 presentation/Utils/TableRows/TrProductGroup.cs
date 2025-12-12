/* CLASS: TrProductGroup
 * CREATED: 2025-12-10
 * DESC: Custom Table Row for the Product Groups
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Leno490.Models.Dbo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo_Leno490._01_presentation.Utils
{
    public partial class TrProductGroup : UserControl
    {
        private ProductGroupDbo _pg;

        public event EventHandler<ProductGroupDbo>? EditClicked;
        public event EventHandler<ProductGroupDbo>? DeleteClicked;

        public TrProductGroup(ProductGroupDbo pg)
        {
            InitializeComponent();
            this._pg = pg;
            this.lblCareFix.Text = pg.CareFix.ToString() + "EUR";
            this.lblPayment.Text = pg.Payment.ToString() + "%";
            this.lblProvision.Text = pg.Provision.ToString() + "%";
            this.lblSku.Text = pg.Sku;
            this.lblProductGroup.Text = pg.Name;
            this.lblMarketplace.Text = pg?.Marketplaces?.FirstOrDefault()?.Name ?? "N/A";
            this.rbtnStatus.Checked = pg.Status;
            this.lblValidFromTil.Text = pg.ValidFrom.ToString("d") + " - " + pg.ValidUntil.ToString("d");
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
            => EditClicked?.Invoke(this, _pg);

        private void BtnDelete_Click(object? sender, EventArgs e)
            => DeleteClicked?.Invoke(this, _pg);
    }
}
