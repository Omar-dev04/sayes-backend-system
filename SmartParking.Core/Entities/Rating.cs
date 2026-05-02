using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartParking.Core.Entities
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Stars { get; set; } // 1 to 5

        public string? Comment { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}