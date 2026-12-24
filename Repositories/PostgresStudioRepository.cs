using Npgsql;
using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Kayıtları kalıcı saklamak için aynı veri işlemlerini PostgreSQL’de yürütür.
// Aynı sözleşme ve modeller: Controller / Service / DTO katmanları değişmez.
public class PostgresStudioRepository(NpgsqlDataSource dataSource) : IStudioRepository
{
    public void CheckConnection()
    {
        using var command = dataSource.CreateCommand("""
            SELECT id, name FROM studio.rooms LIMIT 0;
            SELECT id, name, hourly_fee FROM studio.trainers LIMIT 0;
            SELECT id, name FROM studio.lesson_types LIMIT 0;
            SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.sessions LIMIT 0;
            SELECT id, name, monthly_fee FROM studio.members LIMIT 0;
            SELECT member_id, lesson_type_id FROM studio.enrollments LIMIT 0;
            SELECT session_id, member_id FROM studio.session_members LIMIT 0;
            SELECT member_id, period, amount, is_paid, paid_on FROM studio.membership_dues LIMIT 0;
            """);
        command.ExecuteNonQuery();
    }

    // Salon, eğitmen ve ders türü
    public IReadOnlyList<Room> GetRooms() => Query("SELECT id, name FROM studio.rooms ORDER BY id",
        ReadRoom);
    public Room AddRoom(string name) => Query("INSERT INTO studio.rooms (name) VALUES (@name) RETURNING id, name",
        ReadRoom, ("name", name)).Single();
    public void UpdateRoom(Room room) => Update("UPDATE studio.rooms SET name = @name WHERE id = @id",
        ("name", room.Name), ("id", room.Id));
    public void DeleteRoom(int id) => Update("DELETE FROM studio.rooms WHERE id = @id", ("id", id));
    public IReadOnlyList<Trainer> GetTrainers() => Query("SELECT id, name, hourly_fee FROM studio.trainers ORDER BY id", ReadTrainer);
    public Trainer? GetTrainer(int id) => Query("SELECT id, name, hourly_fee FROM studio.trainers WHERE id = @id",
        ReadTrainer, ("id", id)).SingleOrDefault();
    public Trainer AddTrainer(string name) => Query("""
        INSERT INTO studio.trainers (name, hourly_fee) VALUES (@name, 0) RETURNING id, name, hourly_fee
        """, ReadTrainer, ("name", name)).Single();
    public void UpdateTrainer(Trainer trainer) => Update("UPDATE studio.trainers SET name = @name, hourly_fee = @fee WHERE id = @id",
        ("name", trainer.Name), ("fee", trainer.HourlyFee), ("id", trainer.Id));
    public void DeleteTrainer(int id) => Update("DELETE FROM studio.trainers WHERE id = @id", ("id", id));
    public IReadOnlyList<LessonType> GetLessonTypes() => Query("SELECT id, name FROM studio.lesson_types ORDER BY id",
        ReadLessonType);
    public LessonType AddLessonType(string name) => Query("INSERT INTO studio.lesson_types (name) VALUES (@name) RETURNING id, name",
        ReadLessonType, ("name", name)).Single();
    public void UpdateLessonType(LessonType lessonType) => Update("UPDATE studio.lesson_types SET name = @name WHERE id = @id",
        ("name", lessonType.Name), ("id", lessonType.Id));
    public void DeleteLessonType(int id) => Update("DELETE FROM studio.lesson_types WHERE id = @id", ("id", id));

    // Ders programı
    public IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null)
    {
        var sql = "SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.sessions WHERE true";
        var parameters = new List<(string, object)>();
        if (date.HasValue) { sql += " AND session_date = @date"; parameters.Add(("date", date.Value)); }
        if (roomId.HasValue) { sql += " AND room_id = @room"; parameters.Add(("room", roomId.Value)); }
        return Query(sql + " ORDER BY session_date, start_time, id", ReadSession, parameters.ToArray());
    }
    public Session? GetSession(int id) => Query("""
        SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id
        FROM studio.sessions WHERE id = @id
        """, ReadSession, ("id", id)).SingleOrDefault();
    public Session AddSession(Session session) => Query("""
        INSERT INTO studio.sessions (session_date, start_time, lesson_type_id, room_id, trainer_id)
        VALUES (@date, @time, @lesson, @room, @trainer)
        RETURNING id, session_date, start_time, lesson_type_id, room_id, trainer_id
        """, ReadSession, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId)).Single();
    public void UpdateSession(Session session) => Update("""
        UPDATE studio.sessions SET session_date = @date, start_time = @time,
        lesson_type_id = @lesson, room_id = @room, trainer_id = @trainer WHERE id = @id
        """, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId), ("id", session.Id));
    // session_members satırları ON DELETE CASCADE ile birlikte silinir; üyeler kalır.
    public void DeleteSession(int id) => Update("DELETE FROM studio.sessions WHERE id = @id", ("id", id));
    public int CountSessions(int? roomId = null, int? trainerId = null, int? lessonTypeId = null)
    {
        var sql = "SELECT count(*)::int FROM studio.sessions WHERE true";
        var parameters = new List<(string, object)>();
        if (roomId.HasValue) { sql += " AND room_id = @room"; parameters.Add(("room", roomId.Value)); }
        if (trainerId.HasValue) { sql += " AND trainer_id = @trainer"; parameters.Add(("trainer", trainerId.Value)); }
        if (lessonTypeId.HasValue) { sql += " AND lesson_type_id = @lesson"; parameters.Add(("lesson", lessonTypeId.Value)); }
        return Query(sql, row => row.GetInt32(0), parameters.ToArray()).Single();
    }

    // Üye-oturum kayıtları
    public IReadOnlyList<Member> GetSessionMembers(int sessionId) => Query("""
        SELECT m.id, m.name, m.monthly_fee FROM studio.session_members sm
        JOIN studio.members m ON m.id = sm.member_id WHERE sm.session_id = @id ORDER BY m.name, m.id
        """, ReadMember, ("id", sessionId));
    public void AddSessionMember(int sessionId, int memberId) => Update(
        "INSERT INTO studio.session_members (session_id, member_id) VALUES (@session, @member)",
        ("session", sessionId), ("member", memberId));
    public void RemoveSessionMember(int sessionId, int memberId) => Update(
        "DELETE FROM studio.session_members WHERE session_id = @session AND member_id = @member",
        ("session", sessionId), ("member", memberId));

    // Üye ve aylık aidat tutarı
    public IReadOnlyList<Member> GetMembers() => Query("SELECT id, name, monthly_fee FROM studio.members ORDER BY id", ReadMember);
    public Member? GetMember(int id) => Query("SELECT id, name, monthly_fee FROM studio.members WHERE id = @id",
        ReadMember, ("id", id)).SingleOrDefault();
    public Member AddMember(string name) => Query("""
        INSERT INTO studio.members (name, monthly_fee) VALUES (@name, 0)
        RETURNING id, name, monthly_fee
        """, ReadMember, ("name", name)).Single();
    public void UpdateMemberName(int id, string name) => Update("UPDATE studio.members SET name = @name WHERE id = @id",
        ("name", name), ("id", id));
    public void UpdateMonthlyFee(int id, decimal amount) => Update("UPDATE studio.members SET monthly_fee = @amount WHERE id = @id",
        ("amount", amount), ("id", id));
    // İki komut tek batch'te, yani tek transaction'da çalışır. Ödenmiş aidat kaldıysa yabancı anahtar silmeyi durdurur.
    public void DeleteMember(int id) => Update("""
        DELETE FROM studio.membership_dues WHERE member_id = @id AND NOT is_paid;
        DELETE FROM studio.members WHERE id = @id;
        """, ("id", id));
    public bool HasPaidDue(int memberId) => Query(
        "SELECT EXISTS (SELECT 1 FROM studio.membership_dues WHERE member_id = @id AND is_paid)",
        row => row.GetBoolean(0), ("id", memberId)).Single();

    // Üye ders kayıtları
    public IReadOnlyList<Enrollment> GetEnrollments(int memberId) => Query("""
        SELECT member_id, lesson_type_id FROM studio.enrollments WHERE member_id = @id ORDER BY lesson_type_id
        """, row => new Enrollment(row.GetInt32(0), row.GetInt32(1)), ("id", memberId));

    public void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        // Aynı üyenin iki eşzamanlı değişikliği birbirinin derslerini karıştırmaz.
        using var memberLock = new NpgsqlCommand("SELECT id FROM studio.members WHERE id = @id FOR UPDATE", connection, transaction);
        memberLock.Parameters.AddWithValue("id", memberId);
        if (memberLock.ExecuteScalar() is null) throw new KeyNotFoundException("Üye bulunamadı.");
        using var delete = new NpgsqlCommand("DELETE FROM studio.enrollments WHERE member_id = @id", connection, transaction);
        delete.Parameters.AddWithValue("id", memberId);
        delete.ExecuteNonQuery();
        foreach (var lessonId in lessonTypeIds)
        {
            using var insert = new NpgsqlCommand("INSERT INTO studio.enrollments (member_id, lesson_type_id) VALUES (@member, @lesson)", connection, transaction);
            insert.Parameters.AddWithValue("member", memberId);
            insert.Parameters.AddWithValue("lesson", lessonId);
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
    }
    public int CountEnrollments(int lessonTypeId) => Query(
        "SELECT count(*)::int FROM studio.enrollments WHERE lesson_type_id = @id", row => row.GetInt32(0), ("id", lessonTypeId)).Single();

    // Aylık ödeme kayıtları
    public MembershipDue? GetDue(int memberId, string period) => Query("""
        SELECT member_id, period, amount, is_paid, paid_on FROM studio.membership_dues
        WHERE member_id = @id AND period = @period
        """, row => new MembershipDue(row.GetInt32(0), row.GetString(1), row.GetDecimal(2), row.GetBoolean(3),
            row.IsDBNull(4) ? null : row.GetFieldValue<DateOnly>(4)),
        ("id", memberId), ("period", period)).SingleOrDefault();
    public void SaveDue(MembershipDue due) => Update("""
        INSERT INTO studio.membership_dues (member_id, period, amount, is_paid, paid_on)
        VALUES (@id, @period, @amount, @paid, @paidOn::date)
        ON CONFLICT (member_id, period) DO UPDATE
        SET amount = EXCLUDED.amount, is_paid = EXCLUDED.is_paid, paid_on = EXCLUDED.paid_on
        """, ("id", due.MemberId), ("period", due.Period), ("amount", due.Amount), ("paid", due.IsPaid),
        ("paidOn", due.PaidOn ?? (object)DBNull.Value));
    public void DeleteDue(int memberId, string period) => Update(
        "DELETE FROM studio.membership_dues WHERE member_id = @id AND period = @period", ("id", memberId), ("period", period));

    // Raporlar: toplamı veritabanı hesaplar; bütün aidat satırları API'ye taşınmaz.
    public CollectionTotal GetCollected(DateOnly from, DateOnly to) => Query("""
        SELECT coalesce(sum(amount), 0), count(*)::int FROM studio.membership_dues
        WHERE is_paid AND paid_on BETWEEN @from AND @to
        """, row => new CollectionTotal(row.GetDecimal(0), row.GetInt32(1)), ("from", from), ("to", to)).Single();
    public IReadOnlyList<PendingDue> GetPendingDues() => Query("""
        SELECT d.member_id, m.name, d.period, d.amount FROM studio.membership_dues d
        JOIN studio.members m ON m.id = d.member_id WHERE NOT d.is_paid ORDER BY d.period, m.name, m.id
        """, row => new PendingDue(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetDecimal(3)));

    private List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        using var reader = command.ExecuteReader();
        var results = new List<T>();
        while (reader.Read()) results.Add(map(reader));
        return results;
    }
    private void Update(string sql, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
    private NpgsqlCommand CreateCommand(string sql, (string Name, object Value)[] parameters)
    {
        var command = dataSource.CreateCommand(sql);
        foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        return command;
    }
    private static Room ReadRoom(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static LessonType ReadLessonType(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static Trainer ReadTrainer(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Member ReadMember(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Session ReadSession(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetFieldValue<DateOnly>(1),
        row.GetFieldValue<TimeOnly>(2), row.GetInt32(3), row.GetInt32(4), row.GetInt32(5));
}
