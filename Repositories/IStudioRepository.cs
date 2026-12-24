using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri okumak veya yazmak için hangi metotların kullanılacağını tanımlar.
// Servis aynı metotları çağırır; verinin bellekten mi veritabanından mı geldiğini bilmez.
public interface IStudioRepository
{
    // Salon, eğitmen ve ders türü
    IReadOnlyList<Room> GetRooms();
    Room AddRoom(string name);
    void UpdateRoom(Room room);
    void DeleteRoom(int id);
    IReadOnlyList<Trainer> GetTrainers();
    Trainer? GetTrainer(int id);
    Trainer AddTrainer(string name);
    void UpdateTrainer(Trainer trainer);
    void DeleteTrainer(int id);
    IReadOnlyList<LessonType> GetLessonTypes();
    LessonType AddLessonType(string name);
    void UpdateLessonType(LessonType lessonType);
    void DeleteLessonType(int id);

    // Ders programı
    IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null);
    Session? GetSession(int id);
    Session AddSession(Session session);
    void UpdateSession(Session session);
    void DeleteSession(int id);
    // Silmeden önce salon, eğitmen veya ders türünün kaç oturumda kullanıldığını sayar.
    int CountSessions(int? roomId = null, int? trainerId = null, int? lessonTypeId = null);

    // Üye-oturum kayıtları
    IReadOnlyList<Member> GetSessionMembers(int sessionId);
    void AddSessionMember(int sessionId, int memberId);
    void RemoveSessionMember(int sessionId, int memberId);

    // Üye ve aylık aidat tutarı
    IReadOnlyList<Member> GetMembers();
    Member? GetMember(int id);
    Member AddMember(string name);
    void UpdateMemberName(int id, string name);
    void UpdateMonthlyFee(int id, decimal amount);
    // Üyeyle birlikte ders/oturum kayıtlarını ve ödenmemiş aidatlarını siler.
    void DeleteMember(int id);
    bool HasPaidDue(int memberId);

    // Üye ders kayıtları
    IReadOnlyList<Enrollment> GetEnrollments(int memberId);
    void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds);
    int CountEnrollments(int lessonTypeId);

    // Aylık ödeme kayıtları
    MembershipDue? GetDue(int memberId, string period);
    void SaveDue(MembershipDue due);
    void DeleteDue(int memberId, string period);

    // Raporlar
    CollectionTotal GetCollected(DateOnly from, DateOnly to);
    IReadOnlyList<PendingDue> GetPendingDues();
}
