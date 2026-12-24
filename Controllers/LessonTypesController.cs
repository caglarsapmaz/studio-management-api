using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Ders türü listeleme, ekleme, düzenleme ve silme isteklerini servise iletir.
[ApiController]
[Route("api/lesson-types")]
public class LessonTypesController(LessonTypeService service) : ControllerBase
{
    [HttpGet("getLessonTypes")]
    public ActionResult<IReadOnlyList<LookupDto>> GetLessonTypes()
    {
        return Ok(service.GetLessonTypes());
    }

    [HttpPost("createLessonType")]
    public ActionResult<LookupDto> Create(NameRequest request)
    {
        return StatusCode(StatusCodes.Status201Created, service.Create(request));
    }

    [HttpPut("updateLessonType/{id:int}")]
    public ActionResult<LookupDto> Update(int id, NameRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteLessonType/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
