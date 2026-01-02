using Schulnetz.Shared.DTO.AdjustAverageRequest;
using Schulnetz.Shared.DTO.Common;
using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

/// <summary>
/// public class: Service für AverageAdjustRequest.
/// Wichtig:
/// - Verwendet nur Repo-Methoden im Stil deiner Repository-Implementierung.
/// - Liefert Listen als { id, dto }, damit Frontend sauber arbeiten kann.
/// - Approve aktualisiert SubjectAttendance.AdjustedAverage.
/// </summary>
public class AverageAdjustRequestService : IAverageAdjustRequestService
{
    private readonly IAverageAdjustRequestRepository _reqRepo;
    private readonly ISubjectAttendanceRepository _saRepo;
    private readonly ISubjectExecutionRepository _execRepo;

    public AverageAdjustRequestService(
        IAverageAdjustRequestRepository reqRepo,
        ISubjectAttendanceRepository saRepo,
        ISubjectExecutionRepository execRepo)
    {
        _reqRepo = reqRepo;
        _saRepo = saRepo;
        _execRepo = execRepo;
    }

    // -------------------------
    // CRUD
    // -------------------------

    public AverageAdjustRequestDto? GetAverageAdjustRequestById(int id)
    {
        var e = _reqRepo.GetAverageAdjustRequestById(id);
        return e == null ? null : MapToDto(e);
    }

    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetAllAverageAdjustRequestsWithId()
    {
        // Repo liefert Entities -> wir mappen zu {id,dto}
        return _reqRepo.GetAllAverageAdjustRequests()
            .Select(e => new IdDto<AverageAdjustRequestDto>
            {
                Id = e.Id,
                Dto = MapToDto(e)
            })
            .ToList();
    }

    public int AddAverageAdjustRequest(CreateAverageAdjustRequestDto dto)
    {
        // Standardisieren: immer Pending
        dto.StatusId = 1;

        // Server-Schutz: nur 0.5 Schritte
        if (!IsHalfStep(dto.AdjustedAverage))
            throw new ArgumentException("AdjustedAverage muss in 0.5 Schritten sein.");

        var entity = new AverageAdjustRequest
        {
            StatusId = dto.StatusId,
            SubjectAttendanceId = dto.SubjectAttendanceId,
            AdjustedAverage = dto.AdjustedAverage
        };

        _reqRepo.AddAverageAdjustRequest(entity);

        // Repo speichert direkt (SaveChanges inside)
        return entity.Id;
    }

    public bool UpdateAverageAdjustRequest(int id, UpdateAverageAdjustRequestDto dto)
    {
        if (!IsHalfStep(dto.AdjustedAverage))
            throw new ArgumentException("AdjustedAverage muss in 0.5 Schritten sein.");

        var entity = _reqRepo.GetAverageAdjustRequestById(id);
        if (entity == null) return false;

        entity.StatusId = dto.StatusId;
        entity.SubjectAttendanceId = dto.SubjectAttendanceId;
        entity.AdjustedAverage = dto.AdjustedAverage;

        _reqRepo.UpdateAverageAdjustRequest(entity);
        return true;
    }

    public bool DeleteAverageAdjustRequest(int id)
    {
        var entity = _reqRepo.GetAverageAdjustRequestById(id);
        if (entity == null) return false;

        _reqRepo.DeleteAverageAdjustRequest(entity);
        return true;
    }

    // -------------------------
    // Workflow / User Stories
    // -------------------------

    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetPendingAverageAdjustRequestsWithId()
    {
        // Pending = StatusId 1
        return _reqRepo.GetAllAverageAdjustRequests()
            .Where(r => r.StatusId == 1)
            .Select(r => new IdDto<AverageAdjustRequestDto>
            {
                Id = r.Id,
                Dto = MapToDto(r)
            })
            .ToList();
    }

    public IEnumerable<IdDto<AverageAdjustRequestDto>> GetAverageAdjustRequestsForTeacherWithId(int teacherId)
    {
        // Teacher -> SubjectExecutions -> SubjectAttendances -> Requests
        // Annahme (sehr wahrscheinlich bei dir): Repo liefert SubjectExecution Entities mit Id/TeacherId
        var execIds = _execRepo.GetSubjectExecutionsByTeacherId(teacherId)
                               .Select(se => se.Id)
                               .ToHashSet();

        var myAttendanceIds = _saRepo.GetAllSubjectAttendances()
                                     .Where(sa => execIds.Contains(sa.SubjectExecutionId))
                                     .Select(sa => sa.Id)
                                     .ToHashSet();

        return _reqRepo.GetAllAverageAdjustRequests()
            .Where(r => myAttendanceIds.Contains(r.SubjectAttendanceId))
            .Select(r => new IdDto<AverageAdjustRequestDto>
            {
                Id = r.Id,
                Dto = MapToDto(r)
            })
            .ToList();
    }

    public bool DecideAndApply(int requestId, bool approve)
    {
        var req = _reqRepo.GetAverageAdjustRequestById(requestId);
        if (req == null) return false;

        req.StatusId = approve ? 2 : 3; // 2=Approved, 3=Rejected

        if (approve)
        {
            // Approve => SubjectAttendance.AdjustedAverage übernehmen
            var sa = _saRepo.GetSubjectAttendanceById(req.SubjectAttendanceId);
            if (sa == null) return false;

            sa.AdjustedAverage = req.AdjustedAverage;
            _saRepo.UpdateSubjectAttendance(sa);
        }

        _reqRepo.UpdateAverageAdjustRequest(req);
        return true;
    }

    // -------------------------
    // Helpers
    // -------------------------

    private static AverageAdjustRequestDto MapToDto(AverageAdjustRequest e)
        => new AverageAdjustRequestDto
        {
            StatusId = e.StatusId,
            SubjectAttendanceId = e.SubjectAttendanceId,
            AdjustedAverage = e.AdjustedAverage
        };

    private static bool IsHalfStep(double value)
    {
        var d = value * 2.0;
        return Math.Abs(d - Math.Round(d)) < 1e-9;
    }
}
