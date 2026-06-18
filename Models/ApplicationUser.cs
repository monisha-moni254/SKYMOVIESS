using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;



namespace SKYMOVIESS.Models
{
    public class ApplicationUser:IdentityUser
    {
        //public string UserName { get; set; }
       public string? Password { get; set; }

       // public string? LastName { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }


    }
}
