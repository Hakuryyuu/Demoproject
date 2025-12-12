/* CLASS: FeeRulesDbo
 * CREATED: 2025-12-10
 * DESC: DBO for FeeRules
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Leno490.Models.Dbo
{
    /// <summary>
    /// Fee Rules Database Object
    /// </summary>
    public record FeeRulesDbo
    {
        /// <summary>
        /// Primary Key
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Range start value
        /// </summary>
        public double From { get; set; }
        /// <summary>
        /// max Amount for this rule
        /// </summary>
        public double Until { get; set; }
        /// <summary>
        /// Provision percentage
        /// </summary>
        public double Provision { get; set; }
        /// <summary>
        /// FK to ProductGroup
        /// </summary>
        public int ProductGroupsId { get; set; }
        public ProductGroupDbo ProductGroups { get; set; }
    }
}
