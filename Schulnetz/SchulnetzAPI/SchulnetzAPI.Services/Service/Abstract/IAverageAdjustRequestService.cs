using Schulnetz.Shared.DTO.AdjustAverageRequest;
using Schulnetz.Shared.DTO.Common;

namespace SchulnetzAPI.Services.Service.Abstract;

/// <summary>
/// public interface: AverageAdjustRequest Workflow + CRUD.
/// Frontend-ready:
/// - Listen liefern Id + Dto
/// - Teacher Filter: nur eigene Requests
/// - VicePrincipal Inbox: Pending
/// - Decide: Approve/Reject (Approve aktualisiert SubjectAttendance.AdjustedAverage)
/// </summary>
public interface IAverageAdjustRequestService
{
    // CRUD 
    public AverageAdjustRequestDto? GetAverageAdjustRequestById(int id);
    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetAllAverageAdjustRequestsWithId();
    public int AddAverageAdjustRequest(CreateAverageAdjustRequestDto dto);
    public bool UpdateAverageAdjustRequest(int id, UpdateAverageAdjustRequestDto dto);
    public bool DeleteAverageAdjustRequest(int id);

    // User Stories / Workflow
    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetAverageAdjustRequestsForTeacherWithId(int teacherId);
    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetPendingAverageAdjustRequestsWithId();
    public bool DecideAndApply(int requestId, bool approve);
}
