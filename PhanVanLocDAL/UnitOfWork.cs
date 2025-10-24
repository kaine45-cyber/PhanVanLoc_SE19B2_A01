using PhanVanLocModels;
using System;

namespace PhanVanLocDAL
{
    public class InMemoryUnitOfWork : IUnitOfWork
    {
        private readonly DatabaseService _db;

        public InMemoryUnitOfWork(DatabaseService db)
        {
            _db = db;
            Customers = new CustomerRepository(_db.Customers);
            Rooms = new RoomRepository(_db.Rooms, _db.RoomTypes);
            RoomTypes = new RoomTypeRepository(_db.RoomTypes);
            Bookings = new InMemoryRepository<BookingReservation>(_db.BookingReservations);
            BookingDetails = new InMemoryRepository<BookingDetail>(_db.BookingDetails);
        }

        public ICustomerRepository Customers { get; private set; }
        public IRoomRepository Rooms { get; private set; }
        public IRoomTypeRepository RoomTypes { get; private set; }
        public IRepository<BookingReservation> Bookings { get; private set; }
        public IRepository<BookingDetail> BookingDetails { get; private set; }

        public int SaveChanges() => _db.SaveChanges();
        public System.Threading.Tasks.Task<int> SaveChangesAsync() => _db.SaveChangesAsync();

        public void Dispose()
        {
            // nothing to dispose in-memory
        }
    }
}
