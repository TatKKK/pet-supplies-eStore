using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Exceptions
{
    public class MyValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public MyValidationException(IDictionary<string, string[]> errors)
            : base("One or more validation failures have occurred.")
        {
            Errors = errors;
        }

        public MyValidationException(string propertyName, string errorMessage)
            : base("One or more validation failures have occurred.")
        {
            Errors = new Dictionary<string, string[]>
            {
                { propertyName, new[] { errorMessage }
                }
            };
        }
    }
}
