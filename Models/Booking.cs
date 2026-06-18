using System.ComponentModel.DataAnnotations;
namespace SKYMOVIESS.Models
{
    public class Booking
    {
        [Key]
       public int BookingId { get; set; }
        public string MovieName { get; set; }
        public DateTime Show { get; set; }

        public int NoOfTickets { get; set; }

        public string UserName { get; set; } 

        public int MovieId { get; set; }

        public virtual MovieDetail Movie { get; set; }

        public string ApplicationUserId { get; set; }

        public virtual ApplicationUser User { get; set; }

    }
}
