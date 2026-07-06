using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using try4.data;
using try4.Models;
using try4.Services.Implementation;
using try4.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace try4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminTripController : ControllerBase
    {
        private readonly IAdminTripService _adminTripService;
        private readonly MyDbContext _context;

        public AdminTripController(IAdminTripService adminTripService, MyDbContext context)
        {
            _adminTripService = adminTripService;
            _context = context;
        }

        // 1 -----------------------------------------------
        [HttpGet("GetAllSearches")]
        public IActionResult GetAllSearches()
        {
            return Ok(_adminTripService.GetAllSearches());
        }

        // 2 -----------------------------------------------
        [HttpGet("GetAllTrips")]
        public IActionResult GetAllTrips()
        {
            return Ok(_adminTripService.GetAllTrips());
        }

        // 3 -----------------------------------------------
        [HttpPost("AddTrip")]
        public async Task<IActionResult> AddTrip(
            double tripPrice,
            int seats,
            int fromCenterId,
            int toCenterId,
            TimeOnly departureTime,
            DateTime? departureDate,
            int totalSeats,
            bool isActive)
        {
            try
            {
                await _adminTripService.AddTrip(
                    tripPrice, seats, fromCenterId, toCenterId,
                    departureTime, departureDate, totalSeats, isActive);

                return Ok("Trip Added successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // 4 -----------------------------------------------
        [HttpDelete("CancelTrip")]
        public async Task<IActionResult> CancelTrip(int tripId)
        {
            try
            {
                return await _adminTripService.CancelTrip(tripId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
        [HttpGet("routes")]
        public IActionResult GetRoutes()
        {
            return Ok(_context.Routs.ToList());
        }
        // 5 -----------------------------------------------
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            try
            {
                return await _adminTripService.DeleteUser(userId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // 6 -----------------------------------------------
        [HttpGet("SearchTrips")]
        public async Task<IActionResult> SearchTrips(int fromId, int toId, int seats)
        {
            // استخراج userId من JWT token
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var results = await _adminTripService.SearchTrips(userId, fromId, toId, seats);
            return Ok(results);
        }

        // 7 -----------------------------------------------
        [HttpPut("MakeAdmin")]
        public async Task<IActionResult> MakeAdmin(int adminId, int userId)
        {
            try
            {
                return await _adminTripService.MakeAdmin(adminId, userId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
