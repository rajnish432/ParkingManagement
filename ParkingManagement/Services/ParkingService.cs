using Microsoft.EntityFrameworkCore;
using ParkingManagement.Data;
using ParkingManagement.DTO;
using ParkingManagement.Models;

namespace ParkingManagement.Services
{
    public class ParkingService
    {
        private readonly ParkingDbContext _parkingDbContext;

        public ParkingService(ParkingDbContext parkingDbContext)
        {
            _parkingDbContext = parkingDbContext;
        }

        public async Task<List<ParkingSpace>> GetSpaces()
        {
            try
            {
                return await _parkingDbContext.ParkingSpaces.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while getting parking spaces.", ex);
            }
        }

        public async Task<bool> VehicleCheckIn(int userId, BookingDTO bookingDTO)
        {
            try
            {
                var space = await _parkingDbContext.ParkingSpaces
                    .FirstOrDefaultAsync(x => x.Id == bookingDTO.ParkingSpaceId);

                if (space == null || space.isOccupied || bookingDTO.VehicleType != space.VehicleType)
                    return false;
                ParkingBooking booking = new ParkingBooking
                {
                    UserId = userId,
                    ParkingSpaceId = bookingDTO.ParkingSpaceId,
                    VehicleNumber = bookingDTO.VehicleNumber,
                    VehicleType = bookingDTO.VehicleType,
                    PassType = bookingDTO.PassType,
                    CheckIn = DateTime.Now,
                    isParkingActive = true
                };

                if (bookingDTO.PassType == "Monthly")
                {
                    booking.Amount = bookingDTO.VehicleType == "2W" ? 1000 : 2000;
                }
                space.isOccupied = true;
                _parkingDbContext.parkingBookings.Add(booking);
                await _parkingDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while vehicle checkin.", ex);
            }
        }

        public async Task<decimal> CheckOut(int bookingId)
        {
            try
            {
                var booking = await _parkingDbContext.parkingBookings
                    .Include(x => x.ParkingSpace)
                    .FirstOrDefaultAsync(x => x.ParkingSpaceId == bookingId && x.isParkingActive);

                if (booking == null)
                    return 0;
                booking.ChecOut = DateTime.Now;
                booking.isParkingActive = false;

                if (booking.PassType == "Day")
                {
                    booking.Amount = CalculateParkingCharges(booking.VehicleType, booking.CheckIn, booking.ChecOut.Value);
                }
                booking.ParkingSpace.isOccupied = false;
                _parkingDbContext.parkingBookings.Update(booking);
                await _parkingDbContext.SaveChangesAsync();
                return booking.Amount;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while checkout of vehicle.", ex);
            }
        }

        private decimal CalculateParkingCharges(string vehicleType, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                var hours = (checkOut - checkIn).TotalHours;

                if (hours <= 24)
                {
                    decimal rate = vehicleType == "2W" ? 25 : 50;
                    return rate;
                }
                int days = (int)Math.Ceiling(hours / 24);

                return vehicleType == "2W" ? days * 25 : days * 50;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while calculating parking amount.", ex);
            }
        }
    }


}
