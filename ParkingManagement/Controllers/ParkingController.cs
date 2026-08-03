using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ParkingManagement.DTO;
using ParkingManagement.Services;
using System.Security.Claims;

namespace ParkingManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ParkingController : ControllerBase
    {
        private readonly ParkingService _parkingService;

        public ParkingController(ParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        [HttpGet("parkingSpaces")]
        public async Task<IActionResult> GetParkingSpaces()
        {
            return Ok(await _parkingService.GetSpaces());
        }

        [HttpPost("checkinVehicle")]
        public async Task<IActionResult> CheckinVehicle(BookingDTO bookingDTO)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            bool success = await _parkingService.VehicleCheckIn(userId, bookingDTO);

            if (!success)
                return BadRequest("Parking space unavailable.");
            return Ok("Vehicle Parked");
        }

        [HttpPost("checkoutVehicle/{bookingId}")]
        public async Task<IActionResult> CheckOutVehicle(int bookingId)
        {
            decimal amount = await _parkingService.CheckOut(bookingId);

            return Ok(new { TotalCharge = amount });
        }


    }
}
