namespace SmartParkingSystem.DTOs.RequestDTOs
{
    public class CreateRatingRequest
    {
        public int ReservationId { get; set; }
        public int Stars { get; set; } // 1 → 5
        public string? Comment { get; set; }
    }
}
