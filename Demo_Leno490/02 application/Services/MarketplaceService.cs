/* CLASS: MarketplaceService
 * CREATED: 2025-12-10
 * DESC: Service for managing marketplaces within the application.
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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Demo_Leno490._02_application.Services
{
    public class MarketplaceService : IMarketplaceService
    {

        private ApplicationDbContext _context;
        private IUserService _userService;

        public MarketplaceService(
            ApplicationDbContext context, 
            IUserService userService) 
        {
            _context = context;
            _userService = userService;
        }


        public async Task<List<MarketplaceDbo>> GetMarketplacesAsync()
        {
            return await _context.Marketplaces.Include(x => x.ProductGroups).ToListAsync();
        }

        public async Task AddMarketplaceAsync(MarketplaceDbo marketplace)
        {
            //To-Do: Add NULL checks and validation
            marketplace.CreatedAt = DateTime.Now;
            marketplace.CreatedBy = await _userService.GetUserAsync();
            
            await _context.Marketplaces.AddAsync(marketplace);
            await _context.SaveChangesAsync();
        }

        public async Task EditMarketplaceAsync(MarketplaceDbo updated)
        {
            var original = await _context.Marketplaces
                .FirstOrDefaultAsync(m => m.Id == updated.Id);

            if (original == null)
                throw new Exception("Marketplace not found");

            if (!string.IsNullOrEmpty(updated.Name))
                original.Name = updated.Name;

            if (!string.IsNullOrEmpty(updated.Link))
                original.Link = updated.Link;

            if (updated.MontlyFee.HasValue)
                original.MontlyFee = updated.MontlyFee;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteMarketplaceAsync(MarketplaceDbo marketplace)
        {
            _context.Marketplaces.Remove(marketplace);
            await _context.SaveChangesAsync();
        }

    }
}
