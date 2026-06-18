using System.ComponentModel.DataAnnotations;

namespace SKYMOVIESS.Models
{
    public class BookViewModel
    {
        [Required]
        public int MovieId { get; set; }

        [Required]
        public string MovieName { get; set; } = string.Empty;

        [Required]
        public ICollection<Show> Shows { get; set; } = new List<Show>();

        public DateTime Show { get; set; }

        public int NoOfTickets { get; set; }
    }
}
