using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models
{
    /// <summary>
    /// Request payload for changing stock of a product variant.
    /// </summary>
    public sealed class ChangeStockRequest
    {
        /// <summary>
        /// Update quantity in stock.
        /// </summary>
        public int NewQuantity { get; init; }
    }
}
