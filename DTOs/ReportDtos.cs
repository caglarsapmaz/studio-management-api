using StudioManagement.Models;

namespace StudioManagement.DTOs;

// Tahsilat raporu: tahsil edilen tutarlar ile bekleyen aidatlar ayrı alanlarda döner.
public record CollectionPeriodDto(DateOnly From, DateOnly To, decimal Amount, int Count);

public record CollectionReportDto(
    CollectionPeriodDto Week,
    CollectionPeriodDto Month,
    decimal PendingAmount,
    IReadOnlyList<PendingDue> Pending,
    string Currency);
