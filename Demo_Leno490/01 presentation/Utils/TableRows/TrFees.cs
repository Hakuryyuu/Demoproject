/* CLASS: TrFees
 * CREATED: 2025-12-10
 * DESC: Custom Table Row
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
    public partial class TrFees : UserControl
    {
        private FeeRulesDbo fr;

        public event EventHandler<FeeRulesDbo>? EditClicked;
        public event EventHandler<FeeRulesDbo>? DeleteClicked;

        public TrFees(FeeRulesDbo fee)
        {
            InitializeComponent();
            this.fr = fee;
            this.lblName.Text = fr.ProductGroups?.Name ?? "N/A";
            this.lblFrom.Text = fr.From.ToString("N2");
            this.lblUntil.Text = fr.Until.ToString("N2");
            this.lblProvision.Text = fr.Provision.ToString("N2") + " %";
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
            => EditClicked?.Invoke(this, fr);

        private void BtnDelete_Click(object? sender, EventArgs e)
            => DeleteClicked?.Invoke(this, fr);
    }
}
