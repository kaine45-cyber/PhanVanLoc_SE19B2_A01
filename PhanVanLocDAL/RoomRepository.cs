using PhanVanLocModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhanVanLocDAL
{
    public class RoomRepository : InMemoryRepository<RoomInformation>, IRoomRepository
    {
        private readonly List<RoomType> _roomTypes;

        public RoomRepository(List<RoomInformation> rooms, List<RoomType> roomTypes) : base(rooms)
        {
            _roomTypes = roomTypes;
        }

        public IEnumerable<RoomInformation> GetActiveRooms()
        {
            return _items.Where(r => r.RoomStatus == 1).Select(AttachRoomType).ToList();
        }

        public IEnumerable<RoomInformation> GetRoomsByType(int roomTypeId)
        {
            return _items.Where(r => r.RoomTypeID == roomTypeId && r.RoomStatus == 1).Select(AttachRoomType).ToList();
        }

        public async Task<IEnumerable<RoomInformation>> GetActiveRoomsAsync()
        {
            return await Task.FromResult(GetActiveRooms());
        }

        private RoomInformation AttachRoomType(RoomInformation r)
        {
            r.RoomType = _roomTypes.FirstOrDefault(t => t.RoomTypeID == r.RoomTypeID);
            return r;
        }
    }
}
