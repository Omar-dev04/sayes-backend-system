using SmartParkingSystem.Data;
namespace SmartParkingSystem.Controllers
{
    using global::SmartParkingSystem.Data;
    using global::SmartParkingSystem.DTOs.RequestDTOs;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using SmartParking.Core.Entities;

    namespace SmartParkingSystem.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class RatingsController : ControllerBase
        {
            private readonly AppDbContext _context;

            public RatingsController(AppDbContext context)
            {
                _context = context;
            }

            // ⭐ Add Rating
            [HttpPost]
            public async Task<IActionResult> AddRating(CreateRatingRequest req)
            {
                if (req.Stars < 1 || req.Stars > 5)
                    return BadRequest("Rating must be between 1 and 5");

                var reservation = await _context.Reservations
                    .FirstOrDefaultAsync(r => r.ReservationId == req.ReservationId);

                if (reservation == null)
                    return NotFound("Reservation not found");

                var rating = new Rating
                {
                    Stars = req.Stars,
                    Comment = req.Comment,
                    ReservationId = req.ReservationId,
                    UserId = reservation.UserId
                };

                await _context.Ratings.AddAsync(rating);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Rating submitted successfully" });
            }

            // ⭐ Get Average Rating
            [HttpGet("average")]
            public async Task<IActionResult> GetAverageRating()
            {
                var avg = await _context.Ratings.AverageAsync(r => (double?)r.Stars) ?? 0;

                return Ok(new
                {
                    averageRating = Math.Round(avg, 2)
                });
            }
        }
    }
}
