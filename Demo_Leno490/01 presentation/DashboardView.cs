/* CLASS: DasboardView
 * CREATED: 2025-12-10
 * DESC: Main Dashboard View of the Application.
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Demo_Leno490._01_presentation.Utils;
using Demo_Leno490._01_presentation.Utils.Forms;
using Demo_Leno490._02_application.Services.Interfaces;
using Leno490.Models.Dbo;
using MetroSet_UI.Forms;

namespace Demo_Leno490
{
    public partial class DasboardView : MetroSetForm
    {

        private IMarketplaceService _marketplaceService;
        private IProductGroupService _productGroupService;
        private IUserService _userService;
        private IFeeService _feeRuleService;
        private IFeeCalculatorService _feeCalculatorService;

        private List<MarketplaceDbo> _marketplaceList;
        private List<ProductGroupDbo> _productGroupsList;

        public DasboardView(
            IMarketplaceService marketplaceService,
            IProductGroupService productGroupService,
            IUserService userService,
            IFeeService feeRuleService,
            IFeeCalculatorService feeCalculatorService)
        {
            InitializeComponent();
            _marketplaceService = marketplaceService;
            _productGroupService = productGroupService;
            _userService = userService;
            _feeRuleService = feeRuleService;
            _feeCalculatorService = feeCalculatorService;
        }

        private async void DasboardView_Load(object sender, EventArgs e)
        {
            await LoadDataFromDatabase();
        }

        private async Task LoadDataFromDatabase()
        {
            // For a lot of Data parallel loading could be used here to speed things up
            // Load Marketplaces
            this.pnlMarketplace.Controls.Clear();
            _marketplaceList = await _marketplaceService.GetMarketplacesAsync();

            foreach (var marketplace in _marketplaceList)
            {
                var row = new TrMarketplace(marketplace);

                row.EditClicked += MarketplaceRow_EditClicked;
                row.DeleteClicked += MarketplaceRow_DeleteClicked;

                this.pnlMarketplace.Controls.Add(row);
            }

            cbCalcMarketplace.DataSource = _marketplaceList;
            cbCalcMarketplace.DisplayMember = "Name";

            // Load Product Groups aka Gebührenregeln
            this.pnlProductGroups.Controls.Clear();
            _productGroupsList = await _productGroupService.GetAllProductGroupsAsync();

            foreach (var productgroup in _productGroupsList)
            {
                var row = new TrProductGroup(productgroup);

                row.EditClicked += pgRow_EditClicked;
                row.DeleteClicked += pgRow_DeleteClicked;

                this.pnlProductGroups.Controls.Add(row);
            }

            cbCalcPg.DataSource = _productGroupsList;
            cbCalcPg.DisplayMember = "Name";

            //Load Fees (Gebührenstaffelung)
            this.pnlFees.Controls.Clear();
            var feeRules = await _feeRuleService.GetAllFeesAsync();
            foreach (var feerule in feeRules)
            {
                var row = new TrFees(feerule);

                row.EditClicked += frRow_EditClicked;
                row.DeleteClicked += frRow_DeleteClicked;
                this.pnlFees.Controls.Add(row);
            }

        }

        private async void btnAddMarketplace_Click(object sender, EventArgs e)
        {
            AddMarketplace addMarketplaceForm = new AddMarketplace();
            var res = addMarketplaceForm.ShowDialog();

            if (res == DialogResult.OK)
            {
                await _marketplaceService.AddMarketplaceAsync(addMarketplaceForm.Result);
                await LoadDataFromDatabase();
            }
        }

        private async void btnAddProductGroup_Click(object sender, EventArgs e)
        {
            AddProductGroup addProductGroup = new AddProductGroup(_marketplaceList);
            var res = addProductGroup.ShowDialog();

            if (res == DialogResult.OK)
            {
                await _productGroupService.AddProductGroupAsync(addProductGroup.Result, addProductGroup.SelectedMarketplace);
                await LoadDataFromDatabase();
            }
        }

        private async void btnAddFeeRule_Click(object sender, EventArgs e)
        {
            AddFeeRule addFeeRule = new AddFeeRule(_productGroupsList);
            var res = addFeeRule.ShowDialog();

            if (res == DialogResult.OK)
            {
                await _feeRuleService.AddFeeRuleAsync(addFeeRule.Result, addFeeRule.Result.ProductGroups);
                await LoadDataFromDatabase();
            }
        }

        // Event Handlers for Marketplace Row Actions

        private async void MarketplaceRow_EditClicked(object? sender, MarketplaceDbo marketplace)
        {
            // Open edit form
            var editForm = new AddMarketplace(marketplace);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Call service to save
                await _marketplaceService.EditMarketplaceAsync(editForm.Result);

                await LoadDataFromDatabase();
            }
        }

        private async void MarketplaceRow_DeleteClicked(object? sender, MarketplaceDbo marketplace)
        {
            var confirm = MessageBox.Show($"Delete {marketplace.Name}?",
                                          "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                await _marketplaceService.DeleteMarketplaceAsync(marketplace);
                await LoadDataFromDatabase();
            }
        }

        // Event Handlers for Product Group Row Actions

        private async void pgRow_EditClicked(object? sender, ProductGroupDbo pg)
        {
            // Open edit form
            var editForm = new AddProductGroup(_marketplaceList, pg);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Call service to save
                await _productGroupService.EditProductGroupAsync(editForm.Result);

                await LoadDataFromDatabase();
            }
        }

        private async void pgRow_DeleteClicked(object? sender, ProductGroupDbo pg)
        {
            var confirm = MessageBox.Show($"Delete {pg.Name}?",
                                          "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                await _productGroupService.DeleteProductGroupAsync(pg);
                await LoadDataFromDatabase();
            }
        }

        // Event Handlers for Fee Rule Row Actions

        private async void frRow_EditClicked(object? sender, FeeRulesDbo fr)
        {
            // Open edit form
            var editForm = new AddFeeRule(_productGroupsList, fr);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Call service to save
                await _feeRuleService.EditFeeRuleAsync(editForm.Result);

                await LoadDataFromDatabase();
            }
        }

        private async void frRow_DeleteClicked(object? sender, FeeRulesDbo fr)
        {
            var confirm = MessageBox.Show($"Delete?",
                                          "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                await _feeRuleService.DeleteFeeRuleAsync(fr);
                await LoadDataFromDatabase();
            }
        }

        private async void btnCalcExecute_Click(object sender, EventArgs e)
        {
            var result = await _feeCalculatorService.GetFeeAsync(
                (MarketplaceDbo)cbCalcMarketplace.SelectedItem,
                (ProductGroupDbo)cbCalcPg.SelectedItem,
                tbxCalcSKU.Text, 
                tbxCalcPrice.Text);

            lblCalcResult.Text = $"{result} EUR";
            this.pnlCalcResult.Visible = true;
        }
    }
}
