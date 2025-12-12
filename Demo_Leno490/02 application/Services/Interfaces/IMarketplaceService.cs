/* CLASS: IMarketplaceService
 * CREATED: 2025-12-10
 * DESC: Interface for Marketplace Service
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
    /// CRUD Operations for Marketplaces
    /// </summary>
    public interface IMarketplaceService
    {
        /// <summary>
        /// Obtain all Marketplaces
        /// </summary>
        /// <returns></returns>
        public Task<List<MarketplaceDbo>> GetMarketplacesAsync();
        /// <summary>
        /// Add a new Marketplace
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        public Task AddMarketplaceAsync(MarketplaceDbo marketplace);
        /// <summary>
        /// Edit an existing Marketplace
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        public Task EditMarketplaceAsync(MarketplaceDbo marketplace);
        /// <summary>
        /// Delete a Marketplace
        /// </summary>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        public Task DeleteMarketplaceAsync(MarketplaceDbo marketplace);
    }
}
