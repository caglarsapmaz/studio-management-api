using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Seçilen günün haftasındaki ve ayındaki tahsilatı, bekleyen aidatlardan ayrı hesaplar.
public class ReportService(IStudioRepository repository, StudioClock clock)
{
    public CollectionReportDto GetCollectionReport(DateOnly? date)
    {
        var day = date ?? clock.Today;
        // Hafta pazartesi başlar; DayOfWeek'te pazar 0'dır.
        var weekStart = DateOnly.FromDayNumber(Math.Max(0, day.DayNumber - ((int)day.DayOfWeek + 6) % 7));
        var weekEnd = DateOnly.FromDayNumber(Math.Min(DateOnly.MaxValue.DayNumber, weekStart.DayNumber + 6));
        var monthStart = new DateOnly(day.Year, day.Month, 1);
        var monthEnd = new DateOnly(day.Year, day.Month, DateTime.DaysInMonth(day.Year, day.Month));
        var pending = repository.GetPendingDues();
        return new CollectionReportDto(Collected(weekStart, weekEnd), Collected(monthStart, monthEnd),
            pending.Sum(x => x.Amount), pending, "TRY");
    }

    private CollectionPeriodDto Collected(DateOnly from, DateOnly to)
    {
        var total = repository.GetCollected(from, to);
        return new CollectionPeriodDto(from, to, total.Amount, total.Count);
    }
}
