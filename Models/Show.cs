


using System.ComponentModel.DataAnnotations;

namespace SKYMOVIESS.Models
{
    public class Show
    {
        [Key]

        public int ShowId { get; set; }

        public DateTime ShowDateTime { get; set; }

        public int TicketsAvailable { get; set; }

        public int MovieId { get; set; }


    }
}
