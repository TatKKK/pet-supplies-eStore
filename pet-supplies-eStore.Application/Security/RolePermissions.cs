using pet_supplies_eStore.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Security
{
    public static class RolePermissions
    {
        public static readonly Dictionary<string, string[]> Map = new()
        {
            {
                Roles.Admin,
                new[]
                {
                    AppPermissions.ManageCatalog,
                    AppPermissions.ManageOrders,
                    AppPermissions.PlaceOrder
                }
            },
            {
                Roles.Manager,
                new[]
                {
                    AppPermissions.ManageCatalog,
                    AppPermissions.ManageOrders
                }
            },
            {
                Roles.Customer,
                new[]
                {
                    AppPermissions.PlaceOrder
                }
            }
        };
    }
}
