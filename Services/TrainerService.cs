using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Eğitmenleri ve saatlik ücretlerini yönetir; oturumu olan eğitmenin silinmesini engeller.
public class TrainerService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetTrainers() => repository.GetTrainers().Select(ToDto).ToArray();

    // Yeni eğitmenin ücreti 0 başlar; UpdateTrainerFee ile girilir.
    public LookupDto Create(NameRequest request) => ToDto(repository.AddTrainer(InputRules.PersonName(request.Name, "Eğitmen adı")));

    public LookupDto Update(int id, NameRequest request)
    {
        var trainer = GetRequiredTrainer(id) with { Name = InputRules.PersonName(request.Name, "Eğitmen adı") };
        repository.UpdateTrainer(trainer);
        return ToDto(trainer);
    }

    public void Delete(int id)
    {
        GetRequiredTrainer(id);
        var sessions = repository.CountSessions(trainerId: id);
        if (sessions > 0)
            throw new ConflictException($"Bu eğitmenin {sessions} oturumu var. Önce oturumları başka eğitmene verin veya silin.");
        repository.DeleteTrainer(id);
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = GetRequiredTrainer(id);
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = GetRequiredTrainer(id);
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }

    private Trainer GetRequiredTrainer(int id) =>
        repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
    private static LookupDto ToDto(Trainer trainer) => new(trainer.Id, trainer.Name);
}
