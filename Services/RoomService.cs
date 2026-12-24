using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonları yönetir; oturumu olan salonun silinmesini engeller.
public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms() => repository.GetRooms().Select(ToDto).ToArray();

    public LookupDto Create(NameRequest request) => ToDto(repository.AddRoom(InputRules.Name(request.Name, "Salon adı")));

    public LookupDto Update(int id, NameRequest request)
    {
        RequireRoom(id);
        var room = new Room(id, InputRules.Name(request.Name, "Salon adı"));
        repository.UpdateRoom(room);
        return ToDto(room);
    }

    public void Delete(int id)
    {
        RequireRoom(id);
        var sessions = repository.CountSessions(roomId: id);
        if (sessions > 0)
            throw new ConflictException($"Bu salona bağlı {sessions} oturum var. Önce oturumları başka salona taşıyın veya silin.");
        repository.DeleteRoom(id);
    }

    private void RequireRoom(int id)
    {
        if (!repository.GetRooms().Any(x => x.Id == id)) throw new KeyNotFoundException("Salon bulunamadı.");
    }
    private static LookupDto ToDto(Room room) => new(room.Id, room.Name);
}
