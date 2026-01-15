using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Models.Identity
{
    public class AuthResult
    {
        public bool Succeeded { get; private set; }

        public string? Token { get; private set; }

        public IReadOnlyList<string> Errors { get; private set; } = Array.Empty<string>();

        private AuthResult() { }

        public static AuthResult Success(string token)
        {
            return new AuthResult
            {
                Succeeded = true,
                Token = token,
                Errors = Array.Empty<string>()
            };
        }

        public static AuthResult Failed(IEnumerable<string> errors)
        {
            return new AuthResult
            {
                Succeeded = false,
                Token = null,
                Errors = errors.ToArray()
            };
        }

        public static AuthResult Failed(params string[] errors)
            => Failed((IEnumerable<string>)errors);
    }
}
