using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace StudioManagement.Services;

// Farklı servislerin aynı para ve ad doğrulama kurallarını kullanmasını sağlar.
public static class InputRules
{
    public static decimal Money(decimal? value, string field)
    {
        // Geçersiz tutar yuvarlanıp kaydedilmez; iki basamağı aşarsa istek reddedilir.
        if (value is null || value < 0 || value > 1000000 || decimal.Round(value.Value, 2) != value)
            throw new ValidationException($"{field} 0-1000000 arasında, en fazla iki ondalık basamaklı olmalıdır.");
        return value.Value;
    }

    public static string Name(string? value, string field)
    {
        // Kelimeler arasındaki fazla boşluklar teke iner.
        var name = string.Join(' ', (value ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (name.Length < 2 || name.Length > 100)
            throw new ValidationException($"{field} boş olamaz; 2-100 karakter olmalıdır.");
        if (!name.Any(char.IsLetter))
            throw new ValidationException($"{field} en az bir harf içermelidir.");
        return name;
    }

    // Kişi adı: rakam ve simge olamaz. Kesme, kısa çizgi ve nokta gerçek adlarda geçer.
    public static string PersonName(string? value, string field)
    {
        var name = Name(value, field);
        if (!Regex.IsMatch(name, @"^[\p{L}\p{M} .'’-]+$") || name.Count(char.IsLetter) < 2)
            throw new ValidationException($"{field} yalnızca harflerden oluşmalıdır; rakam veya simge kullanmayın.");
        return name;
    }

    public static string FullName(string? value, string field)
    {
        var name = PersonName(value, field);
        var words = name.Split(' ');
        if (words.Length < 2 || words[0].Count(char.IsLetter) < 2 || words[^1].Count(char.IsLetter) < 2)
            throw new ValidationException($"{field} için ad ve soyad girin; örnek: Zeynep Arslan.");
        return name;
    }
}
