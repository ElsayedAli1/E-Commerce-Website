using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Stor.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public ICollection<CartItem>? Items { get; set; }
    }
}
