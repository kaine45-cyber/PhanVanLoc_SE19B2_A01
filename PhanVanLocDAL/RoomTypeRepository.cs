using PhanVanLocModels;
using System.Collections.Generic;
using System.Linq;

namespace PhanVanLocDAL
{
    public class RoomTypeRepository : InMemoryRepository<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(List<RoomType> list) : base(list) { }

        public IEnumerable<RoomType> GetAllRoomTypes() => _items.ToList();
    }
}
