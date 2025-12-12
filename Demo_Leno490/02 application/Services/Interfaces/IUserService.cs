/* CLASS: IUserService
 * CREATED: 2025-12-10
 * DESC: Interface for User Service
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Leno490._02_application.Services.Interfaces
{
    /// <summary>
    /// Example User Service
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Get example test user
        /// </summary>
        /// <returns></returns>
        public Task<string> GetUserAsync();
    }
}
