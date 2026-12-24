using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini yönetir; oturumda veya üye kaydında kullanılan türün silinmesini engeller.
public class LessonTypeService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetLessonTypes() => repository.GetLessonTypes().Select(ToDto).ToArray();

    public LookupDto Create(NameRequest request) =>
        ToDto(repository.AddLessonType(InputRules.Name(request.Name, "Ders türü adı")));

    public LookupDto Update(int id, NameRequest request)
    {
        RequireLessonType(id);
        var lessonType = new LessonType(id, InputRules.Name(request.Name, "Ders türü adı"));
        repository.UpdateLessonType(lessonType);
        return ToDto(lessonType);
    }

    public void Delete(int id)
    {
        RequireLessonType(id);
        var sessions = repository.CountSessions(lessonTypeId: id);
        var members = repository.CountEnrollments(id);
        if (sessions > 0 || members > 0)
            throw new ConflictException($"Bu ders türü {sessions} oturumda ve {members} üye kaydında kullanılıyor. Önce onları değiştirin.");
        repository.DeleteLessonType(id);
    }

    private void RequireLessonType(int id)
    {
        if (!repository.GetLessonTypes().Any(x => x.Id == id)) throw new KeyNotFoundException("Ders türü bulunamadı.");
    }
    private static LookupDto ToDto(LessonType lessonType) => new(lessonType.Id, lessonType.Name);
}
