using System.ComponentModel.DataAnnotations;

namespace SKYMOVIESS.Models
{
    public class MovieDetail
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        public string MovieName { get; set; }

        public string Language { get; set; }

        public string Genre { get; set; }

        

        public virtual ICollection<Show> ShowsList { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
