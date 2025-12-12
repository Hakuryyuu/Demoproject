/* CLASS: UserService
 * CREATED: 2025-12-10
 * DESC: Demo Service for managing user-related operations.
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Demo_Leno490._02_application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Leno490._02_application.Services
{
    public class UserService : IUserService
    {
        public async Task<string> GetUserAsync()
        {
            return "Testuser";
        }
    }
}
