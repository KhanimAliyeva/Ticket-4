using Microsoft.AspNetCore.Identity;

namespace Ticket4.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; }
    }
}
