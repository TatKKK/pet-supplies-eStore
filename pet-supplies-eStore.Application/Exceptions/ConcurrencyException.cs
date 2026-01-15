using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Exceptions
{
    public class ConcurrencyException : Exception
    {
        public ConcurrencyException(string? message = null)
            : base(message ?? "A concurrency conflict occurred while updating the resource.")
        {
        }
    }
}
