/* CLASS: IFeeService
 * CREATED: 2025-12-10
 * DESC: Interface for Fee Service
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
    /// CRUD Operations for Fee Rules
    /// </summary>
    public interface IFeeService
    {
        /// <summary>
        /// Get all Fee Rules
        /// </summary>
        /// <returns></returns>
        public Task<List<FeeRulesDbo>> GetAllFeesAsync();
        /// <summary>
        /// Add a new Fee Rule
        /// </summary>
        /// <param name="fr"></param>
        /// <param name="productGroup"></param>
        /// <returns></returns>
        public Task AddFeeRuleAsync(FeeRulesDbo fr, ProductGroupDbo productGroup);
        /// <summary>
        /// Edit an existing Fee Rule
        /// </summary>
        /// <param name="updated"></param>
        /// <returns></returns>
        public Task EditFeeRuleAsync(FeeRulesDbo updated);
        /// <summary>
        /// Delete a Fee Rule
        /// </summary>
        /// <param name="fr"></param>
        /// <returns></returns>
        public Task DeleteFeeRuleAsync(FeeRulesDbo fr);
    }
}
