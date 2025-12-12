/* CLASS: MarketplaceDbo
 * CREATED: 2025-12-10
 * DESC: DBO for Marketplaces
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leno490.Models.Dbo
{
    /// <summary>
    /// Marketplace Database object
    /// </summary>
    public record MarketplaceDbo
    {
        /// <summary>
        /// Primary Key
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Name of the Marketplace
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// Online Link
        /// </summary>
        public string? Link { get; set; }
        /// <summary>
        /// Monthly base fee
        /// </summary>
        public double? MontlyFee { get; set; }
        /// <summary>
        /// Original creator (User)
        /// </summary>
        public string? CreatedBy { get; set; }
        /// <summary>
        /// Original creation date
        /// </summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// N:M FK Relation to ProductGroups
        /// </summary>
        public List<ProductGroupDbo> ProductGroups { get; set; }
    }
}
