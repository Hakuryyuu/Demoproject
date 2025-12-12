/* CLASS: TrMarketplace
 * CREATED: 2025-12-10
 * DESC: Custom Table Row for Marketplaces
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
    public partial class TrMarketplace : UserControl
    {
        private MarketplaceDbo marketplace;

        public event EventHandler<MarketplaceDbo>? EditClicked;
        public event EventHandler<MarketplaceDbo>? DeleteClicked;

        public TrMarketplace(MarketplaceDbo marketplace)
        {
            InitializeComponent();
            this.marketplace = marketplace;
            this.lblCreatedAt.Text = marketplace.CreatedAt.ToString("g");
            this.lblCreatedBy.Text = marketplace.CreatedBy;
            this.lblFeeMonthly.Text = marketplace.MontlyFee.ToString();
            this.lblNameOfStore.Text = marketplace.Name;
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
            => EditClicked?.Invoke(this, marketplace);

        private void BtnDelete_Click(object? sender, EventArgs e)
            => DeleteClicked?.Invoke(this, marketplace);
    }
}
