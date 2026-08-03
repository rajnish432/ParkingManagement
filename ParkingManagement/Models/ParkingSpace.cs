namespace ParkingManagement.Models
{
    public class ParkingSpace
    {
        public int Id { get; set; }
        public string ParkingNumber { get; set; }
        public string VehicleType { get; set; }
        public bool isOccupied { get; set; }
    }
}
