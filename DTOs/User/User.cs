using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syncortex.EdTech.DTOs.User
{
    public class User
    {
        public Guid UserId { get; set; }

        public string? DisplayName { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? Gender { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Zip { get; set; }

        public string? PhoneNumber { get; set; }

        public short? Age { get; set; }

        public string? ConfirmationToken { get; set; }

        public DateTime? ConfirmationTokenExpiration { get; set; }
    }
}
