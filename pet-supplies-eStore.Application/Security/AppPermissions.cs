using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Security
{
    public static class AppPermissions
    {
        public const string ManageCatalog = "catalog.manage";
        public const string ManageOrders = "orders.manage";
        public const string PlaceOrder = "orders.place";
    }
}
