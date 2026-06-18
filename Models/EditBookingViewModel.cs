namespace SKYMOVIESS.Models
{
    public class EditBookingViewModel
    {

        public int BookingId { get; set; }

        public int MovieId { get; set; }
        public string MovieName { get; set; } 

        public int ShowId { get; set; } 

        public DateTime Show { get; set; }

        public ICollection<Show> AvailableShows { get; set; }

        public int NoOfTickets { get; set; }

        public int PrevNoOfTickets { get; set; }

        public int PrevShowId { get; set; }
    } 

}
