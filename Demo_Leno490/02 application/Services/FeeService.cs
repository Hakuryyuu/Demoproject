/* CLASS: FeeService
 * CREATED: 2025-12-10
 * DESC: Implementation of Fee CRUD operations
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
    public class FeeService : IFeeService
    {

        private ApplicationDbContext _context;

        public FeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FeeRulesDbo>> GetAllFeesAsync()
        {
            return _context.FeeRules.Include(x => x.ProductGroups).ToList();
        }

        public async Task AddFeeRuleAsync(FeeRulesDbo fr, ProductGroupDbo productGroup)
        {
            // Set Product Group NULL to avoid multi tracking by EFCore
            fr.ProductGroups = null;
            // Set FK 
            fr.ProductGroupsId = productGroup.Id;
            await _context.FeeRules.AddAsync(fr);
            await _context.SaveChangesAsync();
        }

        public async Task EditFeeRuleAsync(FeeRulesDbo updated)
        {
            var original = await _context.FeeRules
                .FirstOrDefaultAsync(fee => fee.Id == updated.Id);

            _context.Entry(original).CurrentValues.SetValues(updated);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteFeeRuleAsync(FeeRulesDbo fr)
        {
            _context.FeeRules.Remove(fr);
            await _context.SaveChangesAsync();
        }
    }
}
