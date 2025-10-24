using PhanVanLocDAL;
using PhanVanLocModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhanVanLocBLL
{
    public class BookingService
    {
        private readonly DatabaseService db = DatabaseService.Instance;

        public IEnumerable<BookingReservation> GetAll() => db.BookingReservations;

        public BookingReservation? GetById(int id)
            => db.BookingReservations.FirstOrDefault(b => b.BookingReservationID == id);

        public async Task<bool> AddAsync(BookingReservation booking)
        {
            try
            {
                var maxId = db.BookingReservations.Any()
                    ? db.BookingReservations.Max(x => x.BookingReservationID)
                    : 0;
                booking.BookingReservationID = maxId + 1;

                db.BookingReservations.Add(booking);
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        public async Task<bool> UpdateAsync(BookingReservation booking)
        {
            try
            {
                var existing = db.BookingReservations
                    .FirstOrDefault(b => b.BookingReservationID == booking.BookingReservationID);
                if (existing == null) return await Task.FromResult(false);

                existing.BookingDate = booking.BookingDate;
                existing.TotalPrice = booking.TotalPrice;
                existing.CustomerID = booking.CustomerID;
                existing.BookingStatus = booking.BookingStatus;

                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var booking = db.BookingReservations
                    .FirstOrDefault(b => b.BookingReservationID == id);
                if (booking == null) return await Task.FromResult(false);

                db.BookingReservations.Remove(booking);
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        public async Task<bool> AddBookingDetailAsync(BookingDetail detail)
        {
            try
            {
                db.BookingDetails.Add(detail);
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        public async Task<bool> DeleteBookingDetailAsync(int bookingReservationId, int roomId)
        {
            try
            {
                var detail = db.BookingDetails
                    .FirstOrDefault(d => d.BookingReservationID == bookingReservationId && d.RoomID == roomId);
                if (detail == null) return await Task.FromResult(false);

                db.BookingDetails.Remove(detail);
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }
    }
}
