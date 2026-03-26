using WpfDiMvvmPiaty.data.model;
using WpfDiMvvmPiaty.domain.repository;

namespace WpfDiMvvmPiaty;

public class InMemoryRoomRepository : IRoomRepository
{
    List<Room> rooms = new();
    
    InMemoryRoomRepository()
    {
        
    }

    public void AddRoom(Room room)
    {
        rooms.Add(room);
    }
}