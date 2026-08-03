namespace ParkingManagement.Models
{
    public class ParkingBooking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int ParkingSpaceId { get; set; }
        public ParkingSpace ParkingSpace { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }
        public string PassType { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime? ChecOut { get; set; }
        public decimal Amount { get; set; }
        public bool isParkingActive { get; set; }
  }
}
