using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.GradeAdjustRequest;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class GradeAdjustRequestService : IGradeAdjustRequestService
{
    private readonly IGradeAdjustRequestRepository _gradeAdjustRequestRepository;

    public GradeAdjustRequestService(IGradeAdjustRequestRepository gradeAdjustRequestRepository)
    {
        _gradeAdjustRequestRepository = gradeAdjustRequestRepository;
    }

    private GradeAdjustRequestDto ToDto(GradeAdjustRequest gradeAdjustRequest)
    {
        return new GradeAdjustRequestDto
        {
        StatusId = gradeAdjustRequest.StatusId,
        SubjectAttendanceId = gradeAdjustRequest.SubjectAttendanceId,
        GradeId = gradeAdjustRequest.GradeId,

        };
    }

    private GradeAdjustRequest ToModel(CreateGradeAdjustRequestDto gradeAdjustRequest)
    {
        return new GradeAdjustRequest
        {
        StatusId = gradeAdjustRequest.StatusId,
        SubjectAttendanceId = gradeAdjustRequest.SubjectAttendanceId,
        GradeId = gradeAdjustRequest.GradeId,

        };
    }    

    /// <inheritdoc />

    public GradeAdjustRequestDto? GetGradeAdjustRequestById(int id)
    {
        GradeAdjustRequest? gradeAdjustRequest = _gradeAdjustRequestRepository.GetGradeAdjustRequestById(id);
        if (gradeAdjustRequest == null) return null;
        GradeAdjustRequestDto gradeAdjustRequestDto = ToDto(gradeAdjustRequest);
        return gradeAdjustRequestDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<GradeAdjustRequestDto> GetAllGradeAdjustRequests()
    {
        return _gradeAdjustRequestRepository.GetAllGradeAdjustRequests().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddGradeAdjustRequest(CreateGradeAdjustRequestDto gradeAdjustRequest)
    {
        GradeAdjustRequest createdGradeAdjustRequest = ToModel(gradeAdjustRequest);
        _gradeAdjustRequestRepository.AddGradeAdjustRequest(createdGradeAdjustRequest);
        return createdGradeAdjustRequest.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateGradeAdjustRequest(int id, UpdateGradeAdjustRequestDto gradeAdjustRequest)
    {
        GradeAdjustRequest gradeAdjustRequestToUpdate = _gradeAdjustRequestRepository.GetGradeAdjustRequestById(id);
        if (gradeAdjustRequestToUpdate == null) return false;
        //Conversion
        _gradeAdjustRequestRepository.UpdateGradeAdjustRequest(gradeAdjustRequestToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteGradeAdjustRequest(int id)
    {
        GradeAdjustRequest gradeAdjustRequest = _gradeAdjustRequestRepository.GetGradeAdjustRequestById(id);
        if (gradeAdjustRequest == null) return false;
        _gradeAdjustRequestRepository.DeleteGradeAdjustRequest(gradeAdjustRequest);
        return true;
    }

}
