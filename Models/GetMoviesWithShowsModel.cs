namespace SKYMOVIESS.Models
{
    public class GetMoviesWithShowsModel
    {


        public int MovieId { get; set; }
        public string MovieName { get; set; }

        public string Language { get; set; }

        public string Genre { get; set; }

        public int ShowId { get; set; }

        public DateTime ShowDateTime { get; set; }

        public int TicketsAvailable { get; set; }
    }
}
