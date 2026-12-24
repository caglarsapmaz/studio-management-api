using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace StudioManagement.Controllers;

// Her işlemin döndürebileceği HTTP kodlarını Swagger'da gösterir; yanıtın kendisini değiştirmez.
// 409 işleme özeldir: çakışma üretebilen metotlarda [ProducesResponseType] ile yazılır.
public class ApiResponsesFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var responses = operation.Responses ??= [];
        var names = operation.Parameters?.Select(x => x.Name).ToList() ?? [];

        var (code, text) = context.ApiDescription.HttpMethod switch
        {
            "POST" => ("201", "Kayıt oluşturuldu"),
            "DELETE" => ("204", "Kayıt silindi"),
            _ => ("200", "Başarılı")
        };
        // Kod yazılmamış işlemlerde Swagger hep 200 varsayar; gerçek başarı koduna taşınır.
        if (responses.Remove("200", out var success)) responses[code] = success;
        responses[code].Description = text;

        if (operation.RequestBody is not null || names.Any(x => x is "date" or "roomId" or "period"))
            AddError("400", "Giriş geçersiz");
        if (names.Any(x => x is "id" or "roomId")) AddError("404", "Kayıt bulunamadı");
        if (responses.ContainsKey("409")) AddError("409", "İşlem mevcut kayıtlarla çelişiyor");

        void AddError(string status, string reason) => responses[status] = new OpenApiResponse
        {
            Description = reason,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new()
                {
                    Schema = context.SchemaGenerator.GenerateSchema(typeof(ProblemDetails), context.SchemaRepository)
                }
            }
        };
    }
}
