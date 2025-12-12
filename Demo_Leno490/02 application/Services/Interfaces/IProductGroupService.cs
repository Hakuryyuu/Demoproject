/* CLASS: IProductGroupService
 * CREATED: 2025-12-10
 * DESC: Interface for Product Group Service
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
    /// CRUD Operations for Product Groups
    /// </summary>
    public interface IProductGroupService
    {
        /// <summary>
        /// Get all Product Groups
        /// </summary>
        /// <returns></returns>
        public Task<List<ProductGroupDbo>> GetAllProductGroupsAsync();
        /// <summary>
        /// Add a new Product Group
        /// </summary>
        /// <param name="pg"></param>
        /// <param name="marketplace"></param>
        /// <returns></returns>
        public Task AddProductGroupAsync(ProductGroupDbo pg, MarketplaceDbo marketplace);
        /// <summary>
        /// Edit an existing Product Group
        /// </summary>
        /// <param name="updated"></param>
        /// <returns></returns>
        public Task EditProductGroupAsync(ProductGroupDbo updated);
        /// <summary>
        /// Delete a Product Group
        /// </summary>
        /// <param name="pg"></param>
        /// <returns></returns>
        public Task DeleteProductGroupAsync(ProductGroupDbo pg);
    }
}
