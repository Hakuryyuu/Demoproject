/* CLASS: ProductGroupDbo
 * CREATED: 2025-12-10
 * DESC: DBO for Product Groups
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Leno490.Models.Dbo
{
    /// <summary>
    /// Product Group Database Object
    /// </summary>
    public record ProductGroupDbo
    {
        /// <summary>
        /// Primary Key
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Status, active/inactive
        /// </summary>
        public bool Status { get; set; }
        /// <summary>
        /// Name/Specification
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Filter
        /// </summary>
        public string Sku { get; set; }
        /// <summary>
        /// base provision percentage
        /// </summary>
        public double Provision { get; set; }
        /// <summary>
        /// base payment amount
        /// </summary>
        public double Payment { get; set; }
        /// <summary>
        /// base care fix cost
        /// </summary>
        public double CareFix { get; set; }
        /// <summary>
        /// Start Date
        /// </summary>
        public DateTime ValidFrom { get; set; }
        /// <summary>
        /// End Date
        /// </summary>
        public DateTime ValidUntil { get; set; }
        /// <summary>
        /// N:M FK Relation to Marketplaces
        /// </summary>
        public List<MarketplaceDbo> Marketplaces { get; set; }
    }
}
