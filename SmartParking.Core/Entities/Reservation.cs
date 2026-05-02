using System.ComponentModel.DataAnnotations;
using SmartParking.Core.Entities;

public class Reservation
{
    [Key]
    public int ReservationId { get; set; }
    public int UserId { get; set; }
    public int SlotId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? QRCode { get; set; }
    public string? Status { get; set; }

    public User? User { get; set; }
    public ParkingSlot? Slot { get; set; }
    public CheckInOutLog? CheckInOutLog { get; set; }
    public Rating? Rating { get; set; }
}