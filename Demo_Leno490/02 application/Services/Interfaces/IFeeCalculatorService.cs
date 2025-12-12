/* CLASS: IFeeCalculatorService
 * CREATED: 2025-12-10
 * DESC: FeeCalculator Service Interface
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Leno490.Models.Dbo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Leno490._02_application.Services.Interfaces
{
    /// <summary>
    /// Calculates fees for products in marketplaces
    /// </summary>
    public interface IFeeCalculatorService
    {
        /// <summary>
        /// Calculates fees for a given product in a marketplace
        /// </summary>
        /// <param name="market"></param>
        /// <param name="pg"></param>
        /// <param name="sku"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public Task<double> GetFeeAsync(MarketplaceDbo market, ProductGroupDbo pg, string sku, string price);
    }
}
