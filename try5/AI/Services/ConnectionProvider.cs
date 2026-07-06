using Microsoft.EntityFrameworkCore;
using try4.data;
using try4.Models;

namespace try4.AI.Services
{
    public class ConnectionProvider : IConnectionProvider
    {
        private readonly MyDbContext _context;

        public ConnectionProvider(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trip>> GetAvailableTripsAsync(
            int currentCenterId,
            DateTime travelDate,
            TimeOnly earliestDeparture)
        {
            return await _context.Trips

                .Include(t => t.Rout)
                .Include(t => t.FromCenter)
                .Include(t => t.ToCenter)

                .Where(t =>
                    t.IsActive &&

                    t.FromCenterId == currentCenterId &&

                    t.DepartureDate.HasValue &&
                    t.DepartureDate.Value.Date == travelDate.Date &&

                    t.DepartureTime >= earliestDeparture &&

                    t.BookedSeats < t.TotalSeats)

                .OrderBy(t => t.DepartureTime)

                .ToListAsync();
        }
    }
}