using PhanVanLocModels;
using System;
using System.Collections.Generic;

namespace PhanVanLocDAL
{
    // DatabaseService: singleton cung cấp "in-memory collections" 
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        private static readonly object _lock = new object();

        public List<Customer> Customers { get; private set; }
        public List<RoomInformation> Rooms { get; private set; }
        public List<RoomType> RoomTypes { get; private set; }
        public List<BookingReservation> BookingReservations { get; private set; }
        public List<BookingDetail> BookingDetails { get; private set; }

        private IUnitOfWork? _unitOfWork;
        public IUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null) _unitOfWork = new InMemoryUnitOfWork(this);
                return _unitOfWork;
            }
        }

        private DatabaseService()
        {
            Customers = new List<Customer>();
            Rooms = new List<RoomInformation>();
            RoomTypes = new List<RoomType>();
            BookingReservations = new List<BookingReservation>();
            BookingDetails = new List<BookingDetail>();

            SeedDefaultData();
        }

        public static DatabaseService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new DatabaseService();
                    }
                }
                return _instance;
            }
        }

        public int SaveChanges() => 0;
        public System.Threading.Tasks.Task<int> SaveChangesAsync() => System.Threading.Tasks.Task.FromResult(0);

        private void SeedDefaultData()
        {
            // Seed RoomTypes
            RoomTypes.AddRange(new[]
            {
                new RoomType { RoomTypeID = 1, RoomTypeName = "Standard", TypeDescription = "Standard room", TypeNote = "Standard" },
                new RoomType { RoomTypeID = 2, RoomTypeName = "Deluxe", TypeDescription = "Deluxe room", TypeNote = "Deluxe" },
                new RoomType { RoomTypeID = 3, RoomTypeName = "Suite", TypeDescription = "Suite", TypeNote = "Suite" }
            });

            // Seed Rooms
            Rooms.AddRange(new[]
            {
                new RoomInformation { RoomID = 1, RoomNumber = "A101", RoomDetailDescription = "Standard single", RoomMaxCapacity=1, RoomStatus=1, RoomPricePerDay=300, RoomTypeID = 1, RoomType = RoomTypes.Find(r=>r.RoomTypeID==1) },
                new RoomInformation { RoomID = 2, RoomNumber = "A102", RoomDetailDescription = "Standard double", RoomMaxCapacity=2, RoomStatus=1, RoomPricePerDay=400, RoomTypeID = 1, RoomType = RoomTypes.Find(r=>r.RoomTypeID==1) },
                new RoomInformation { RoomID = 3, RoomNumber = "B201", RoomDetailDescription = "Deluxe room", RoomMaxCapacity=2, RoomStatus=1, RoomPricePerDay=600, RoomTypeID = 2, RoomType = RoomTypes.Find(r=>r.RoomTypeID==2) }
            });

            // Seed Customers
            Customers.AddRange(new[]
            {
                new Customer { CustomerID=1, CustomerFullName="Nguyen Van A", Telephone="0123456789", EmailAddress="a@gmail.com", CustomerBirthday=new DateTime(1998,1,1), CustomerStatus=1, Password="123" },
                new Customer { CustomerID=2, CustomerFullName="Le Thi B", Telephone="0987654321", EmailAddress="b@gmail.com", CustomerBirthday=new DateTime(1997,2,2), CustomerStatus=1, Password="123" }
            });

            // Leave bookings empty
        }
    }
}
