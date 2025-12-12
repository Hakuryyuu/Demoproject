/* CLASS: FeeCalculatorService
 * CREATED: 2025-12-10
 * DESC: Fee Calculator Service Implementation
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Demo_Leno490._02_application.Services.Interfaces;
using Leno490.Data;
using Leno490.Models.Dbo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Leno490._02_application.Services
{
    public class FeeCalculatorService : IFeeCalculatorService
    {
        private ApplicationDbContext _context;

        public FeeCalculatorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<double> GetFeeAsync(
            MarketplaceDbo market, 
            ProductGroupDbo pg, 
            string sku, 
            string price)
        {
            /* Simple example of fee calculation logic */

            if (!double.TryParse(price, out var pr))
                throw new Exception("Invalid price");

            var rules = await _context.FeeRules
                .Where(r => r.ProductGroupsId == pg.Id)
                .ToListAsync();

            double totalFee = 0;

            if (pg.Provision > 0)
                totalFee += pr * (pg.Provision / 100.0);

            if (pg.Payment > 0)
                totalFee += pr * (pg.Payment / 100.0);

            if (pg.CareFix > 0)
                totalFee += pg.CareFix;


            foreach (var rule in rules)
            {
                bool priceInRange = pr >= rule.From && pr <= rule.Until;
                bool skuMatches = string.IsNullOrWhiteSpace(sku) || pg.Sku == sku;

                if (priceInRange && skuMatches)
                {
                    totalFee += pr * (rule.Provision / 100.0);
                }
            }

            return totalFee + pr;
        }
    }
}
