using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.AdjustAverageRequest;
using Schulnetz.Shared.DTO.Common;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Auth global aktiv (JWT)
public class AverageAdjustRequest : ControllerBase
{
    private readonly IAverageAdjustRequestService _svc;

    public AverageAdjustRequest(IAverageAdjustRequestService svc)
    {
        _svc = svc;
    }

    // -------------------------------------------------------
    // GET BY ID
    // -------------------------------------------------------
    [HttpGet("{id:int}")]
    public ActionResult<AverageAdjustRequestDto?> GetAverageAdjustRequestById(int id)
    {
        var dto = _svc.GetAverageAdjustRequestById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    // -------------------------------------------------------
    // GET ALL (liefert IdDto)
    // -------------------------------------------------------
    [HttpGet]
    public ActionResult<IEnumerable<IdDto<AverageAdjustRequestDto>>> GetAllAverageAdjustRequests()
        => Ok(_svc.GetAllAverageAdjustRequestsWithId());

    // -------------------------------------------------------
    // GET MY (Teacher sieht nur eigene Requests)
    // -------------------------------------------------------
    [HttpGet("My")]
    [Authorize(Roles = "Teacher")]
    public ActionResult<IEnumerable<IdDto<AverageAdjustRequestDto>>> My()
    {
        // Hinweis: "sub" Claim muss teacherId enthalten. 
        var teacherIdStr = User.FindFirst("teacher_id")?.Value;

        if (string.IsNullOrWhiteSpace(teacherIdStr) || !int.TryParse(teacherIdStr, out var teacherId))
            return Unauthorized("TeacherId (sub-Claim) fehlt oder ist ungültig.");

        return Ok(_svc.GetAverageAdjustRequestsForTeacherWithId(teacherId));
    }

    // -------------------------------------------------------
    // GET PENDING (VicePrincipal Inbox)
    // -------------------------------------------------------
    [HttpGet("Pending")]
    [Authorize(Roles = "VicePrincipal")]
    public ActionResult<IEnumerable<IdDto<AverageAdjustRequestDto>>> Pending()
        => Ok(_svc.GetPendingAverageAdjustRequestsWithId());

    // -------------------------------------------------------
    // POST CREATE (Teacher)
    // -------------------------------------------------------
    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public ActionResult AddAverageAdjustRequest([FromBody] CreateAverageAdjustRequestDto dto)
    {
        // Standardisieren: immer Pending (StatusId = 1)
        dto.StatusId = 1;

        var id = _svc.AddAverageAdjustRequest(dto);
        return CreatedAtAction(nameof(GetAverageAdjustRequestById), new { id }, id);
    }

    // -------------------------------------------------------
    // PUT UPDATE (Teacher oder VicePrincipal)
    // REST sauber: /api/AverageAdjustRequest/{id}
    // -------------------------------------------------------
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher,VicePrincipal")]
    public ActionResult UpdateAverageAdjustRequest(int id, [FromBody] UpdateAverageAdjustRequestDto dto)
        => _svc.UpdateAverageAdjustRequest(id, dto) ? NoContent() : NotFound();

    // -------------------------------------------------------
    // POST DECIDE (VicePrincipal)
    // approve=true -> Status=Approved + SubjectAttendance.AdjustedAverage wird aktualisiert
    // approve=false -> Status=Rejected
    // -------------------------------------------------------
    [HttpPost("{id:int}/Decide")]
    [Authorize(Roles = "VicePrincipal")]
    public ActionResult Decide(int id, [FromQuery] bool approve)
        => _svc.DecideAndApply(id, approve) ? NoContent() : NotFound();

    // -------------------------------------------------------
    // DELETE (Teacher oder VicePrincipal)
    // REST sauber: /api/AverageAdjustRequest/{id}
    // -------------------------------------------------------
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher,VicePrincipal")]
    public ActionResult DeleteAverageAdjustRequest(int id)
        => _svc.DeleteAverageAdjustRequest(id) ? NoContent() : NotFound();
}
