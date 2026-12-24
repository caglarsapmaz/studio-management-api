using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üye profillerini yönetir; adı doğrular ve ödenmiş aidatı olan üyenin silinmesini engeller.
public class MemberService(IStudioRepository repository)
{
    // Repository'den gelen üye kayıtlarını, ekrana gereken alanları taşıyan DTO'lara çevirir.
    public IReadOnlyList<MemberDto> GetMembers() => repository.GetMembers().Select(ToDto).ToArray();
    public MemberDto GetById(int id) => ToDto(GetRequiredMember(id));
    public MemberDto Create(MemberRequest request) => ToDto(repository.AddMember(InputRules.FullName(request.Name, "Üye adı")));

    public MemberDto Update(int id, MemberRequest request)
    {
        GetRequiredMember(id);
        repository.UpdateMemberName(id, InputRules.FullName(request.Name, "Üye adı"));
        return GetById(id);
    }

    // Silme kimlikle yapılır; aynı adlı başka bir üye etkilenmez.
    public void Delete(int id)
    {
        GetRequiredMember(id);
        if (repository.HasPaidDue(id))
            throw new ConflictException("Üyenin ödenmiş aidat kaydı var; silinirse tahsilat raporu değişir. Kayıt hatalıysa önce aidatı silin.");
        repository.DeleteMember(id);
    }

    internal Member GetRequiredMember(int id) => repository.GetMember(id) ?? throw new KeyNotFoundException("Üye bulunamadı.");
    private static MemberDto ToDto(Member member) => new(member.Id, member.Name);
}
