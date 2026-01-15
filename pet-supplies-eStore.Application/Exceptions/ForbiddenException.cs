using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Exceptions
{
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string? message = null)
            : base(message ?? "You do not have permission to access this resource.")
        {
        }
    }
}
