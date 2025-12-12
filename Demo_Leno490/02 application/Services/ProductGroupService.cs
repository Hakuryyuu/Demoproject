/* CLASS: ProductGroupService
 * CREATED: 2025-12-10
 * DESC: Implementation of ProductGroup CRUD operations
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
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Leno490._02_application.Services
{
    public class ProductGroupService : IProductGroupService
    {

        private ApplicationDbContext _context;

        public ProductGroupService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductGroupDbo>> GetAllProductGroupsAsync()
        {
            return await _context.ProductGroups.Include(x => x.Marketplaces).ToListAsync();
        }

        public async Task AddProductGroupAsync(ProductGroupDbo pg, MarketplaceDbo mplace)
        {
            _context.ProductGroups.Add(pg);
            await _context.SaveChangesAsync();

            var marketplace = await _context.Marketplaces
                .Include(m => m.ProductGroups)
                .FirstAsync(m => m.Id == mplace.Id);

            marketplace.ProductGroups.Add(pg);

            await _context.SaveChangesAsync();
        }

        public async Task EditProductGroupAsync(ProductGroupDbo updated)
        {
            var original = await _context.ProductGroups
                .FirstOrDefaultAsync(pg => pg.Id == updated.Id);

            _context.Entry(original).CurrentValues.SetValues(updated);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductGroupAsync(ProductGroupDbo pg)
        {
            _context.ProductGroups.Remove(pg);
            await _context.SaveChangesAsync();
        }
    }
}
