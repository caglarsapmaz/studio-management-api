namespace StudioManagement.Models;

// Bir tarih aralığında tahsil edilen toplam tutar ve ödeme sayısı.
public record CollectionTotal(decimal Amount, int Count);

// Henüz ödenmemiş bir aidat kaydı ve ait olduğu üyenin adı.
public record PendingDue(int MemberId, string MemberName, string Period, decimal Amount);
