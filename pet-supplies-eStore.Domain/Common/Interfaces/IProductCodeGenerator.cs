using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Domain.Common.Interfaces
{
    public interface IProductCodeGenerator
    {
        Task<string> GenerateAsync();
    }
}
