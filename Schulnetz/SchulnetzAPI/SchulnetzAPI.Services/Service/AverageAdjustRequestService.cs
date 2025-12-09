using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.AdjustAverageRequest;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class AverageAdjustRequestService : IAverageAdjustRequestService
{
    private readonly IAverageAdjustRequestRepository _averageAdjustRequestRepository;

    public AverageAdjustRequestService(IAverageAdjustRequestRepository averageAdjustRequestRepository)
    {
        _averageAdjustRequestRepository = averageAdjustRequestRepository;
    }

    private AverageAdjustRequestDto ToDto(AverageAdjustRequest averageAdjustRequest)
    {
        return new AverageAdjustRequestDto
        {
        StatusId = averageAdjustRequest.StatusId,
        SubjectAttendanceId = averageAdjustRequest.SubjectAttendanceId,
        AdjustedAverage = averageAdjustRequest.AdjustedAverage,

        };
    }

    private AverageAdjustRequest ToModel(CreateAverageAdjustRequestDto averageAdjustRequest)
    {
        return new AverageAdjustRequest
        {
        StatusId = averageAdjustRequest.StatusId,
        SubjectAttendanceId = averageAdjustRequest.SubjectAttendanceId,
        AdjustedAverage = averageAdjustRequest.AdjustedAverage,

        };
    }    

    /// <inheritdoc />

    public AverageAdjustRequestDto? GetAverageAdjustRequestById(int id)
    {
        AverageAdjustRequest? averageAdjustRequest = _averageAdjustRequestRepository.GetAverageAdjustRequestById(id);
        if (averageAdjustRequest == null) return null;
        AverageAdjustRequestDto averageAdjustRequestDto = ToDto(averageAdjustRequest);
        return averageAdjustRequestDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<AverageAdjustRequestDto> GetAllAverageAdjustRequests()
    {
        return _averageAdjustRequestRepository.GetAllAverageAdjustRequests().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddAverageAdjustRequest(CreateAverageAdjustRequestDto averageAdjustRequest)
    {
        AverageAdjustRequest createdAverageAdjustRequest = ToModel(averageAdjustRequest);
        _averageAdjustRequestRepository.AddAverageAdjustRequest(createdAverageAdjustRequest);
        return createdAverageAdjustRequest.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateAverageAdjustRequest(int id, UpdateAverageAdjustRequestDto averageAdjustRequest)
    {
        AverageAdjustRequest averageAdjustRequestToUpdate = _averageAdjustRequestRepository.GetAverageAdjustRequestById(id);
        if (averageAdjustRequestToUpdate == null) return false;
        //Conversion
        _averageAdjustRequestRepository.UpdateAverageAdjustRequest(averageAdjustRequestToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteAverageAdjustRequest(int id)
    {
        AverageAdjustRequest averageAdjustRequest = _averageAdjustRequestRepository.GetAverageAdjustRequestById(id);
        if (averageAdjustRequest == null) return false;
        _averageAdjustRequestRepository.DeleteAverageAdjustRequest(averageAdjustRequest);
        return true;
    }

}
