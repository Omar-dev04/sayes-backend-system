public class CreateReservationRequestDTO
{
    public int? UserId { get; set; }   // instead of Id
    public int? SlotId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}