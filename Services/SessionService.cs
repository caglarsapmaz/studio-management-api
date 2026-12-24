using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Programı ve oturum katılımcılarını yönetir; tarih, ilişkili kayıt ve saat çakışmasını doğrular.
public class SessionService(IStudioRepository repository, MemberService members, StudioClock clock)
{
    public IReadOnlyList<TodaySessionDto> GetToday()
    {
        return ToDtos(repository.GetSessions(clock.Today))
            .Select(x => new TodaySessionDto(x.Id, x.Time, x.Lesson, x.Room, x.Trainer))
            .ToArray();
    }

    public IReadOnlyList<SessionDto> GetSessions(DateOnly? date, int? roomId)
    {
        if (roomId.HasValue && roomId <= 0)
            throw new ValidationException("Salon kimliği pozitif olmalıdır.");
        if (roomId.HasValue && !repository.GetRooms().Any(x => x.Id == roomId))
            throw new KeyNotFoundException("Salon bulunamadı.");
        return ToDtos(repository.GetSessions(date, roomId));
    }

    public SessionDto GetById(int id) => ToDto(GetRequiredSession(id));

    public SessionDto Create(SessionRequest request)
    {
        var session = ValidateAndMap(0, request);
        return ToDto(repository.AddSession(session));
    }

    public SessionDto Update(int id, SessionRequest request)
    {
        GetRequiredSession(id);
        var session = ValidateAndMap(id, request);
        repository.UpdateSession(session);
        return ToDto(session);
    }

    public void Delete(int id)
    {
        GetRequiredSession(id);
        repository.DeleteSession(id);
    }

    public IReadOnlyList<MemberDto> GetMembers(int id)
    {
        GetRequiredSession(id);
        return repository.GetSessionMembers(id).Select(x => new MemberDto(x.Id, x.Name)).ToArray();
    }

    public IReadOnlyList<MemberDto> AddMember(int id, int memberId)
    {
        GetRequiredSession(id);
        members.GetRequiredMember(memberId);
        if (IsRegistered(id, memberId)) throw new ConflictException("Üye bu oturuma zaten kayıtlı.");
        repository.AddSessionMember(id, memberId);
        return GetMembers(id);
    }

    // Yalnızca üye-oturum bağı kalkar; üye, oturum ve diğer kayıtlar durur.
    public void RemoveMember(int id, int memberId)
    {
        GetRequiredSession(id);
        if (!IsRegistered(id, memberId)) throw new KeyNotFoundException("Üye bu oturuma kayıtlı değil.");
        repository.RemoveSessionMember(id, memberId);
    }

    private bool IsRegistered(int id, int memberId) => repository.GetSessionMembers(id).Any(x => x.Id == memberId);
    private Session GetRequiredSession(int id) =>
        repository.GetSession(id) ?? throw new KeyNotFoundException("Oturum bulunamadı.");

    private Session ValidateAndMap(int id, SessionRequest request)
    {
        if (request.Date is null || request.Date == DateOnly.MinValue)
            throw new ValidationException("Geçerli bir tarih girin (yyyy-MM-dd).");
        if (!TimeOnly.TryParseExact(request.Time, "HH.mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new ValidationException("Saat HH.mm biçiminde olmalıdır; örnek: 17.00.");
        if (!repository.GetLessonTypes().Any(x => x.Id == request.LessonTypeId))
            throw new ValidationException("Seçilen ders türü mevcut değil.");
        if (!repository.GetRooms().Any(x => x.Id == request.RoomId))
            throw new ValidationException("Seçilen salon mevcut değil.");
        if (repository.GetTrainer(request.TrainerId) is null)
            throw new ValidationException("Seçilen eğitmen mevcut değil.");
        // Ders süresi tutulmadığı için çakışma aynı başlangıç saatine göre aranır.
        var sameTime = repository.GetSessions(request.Date).Where(x => x.Id != id && x.Time == time).ToArray();
        if (sameTime.Any(x => x.RoomId == request.RoomId))
            throw new ConflictException("Seçilen salonda bu tarih ve saatte başka bir oturum var.");
        if (sameTime.Any(x => x.TrainerId == request.TrainerId))
            throw new ConflictException("Seçilen eğitmenin bu tarih ve saatte başka bir oturumu var.");
        return new Session(id, request.Date.Value, time, request.LessonTypeId, request.RoomId, request.TrainerId);
    }

    private SessionDto ToDto(Session session) => ToDtos([session]).Single();

    // Oturum kimliklerle saklanır; ekranda adlar da gerekir. Ad listeleri oturum başına değil,
    // istek başına bir kez okunur; uzaktaki veritabanında bu, sorgu sayısını sabit tutar.
    private IReadOnlyList<SessionDto> ToDtos(IReadOnlyList<Session> sessions)
    {
        if (sessions.Count == 0) return [];
        var lessons = repository.GetLessonTypes().ToDictionary(x => x.Id, x => x.Name);
        var rooms = repository.GetRooms().ToDictionary(x => x.Id, x => x.Name);
        var trainers = repository.GetTrainers().ToDictionary(x => x.Id, x => x.Name);
        return sessions.Select(x => new SessionDto(x.Id, x.Date, x.Time.ToString("HH.mm", CultureInfo.InvariantCulture),
            x.LessonTypeId, lessons[x.LessonTypeId], x.RoomId, rooms[x.RoomId], x.TrainerId, trainers[x.TrainerId])).ToArray();
    }
}
