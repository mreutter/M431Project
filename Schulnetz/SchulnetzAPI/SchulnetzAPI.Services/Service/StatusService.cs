using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Status;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class StatusService : IStatusService
{
    private readonly IStatusRepository _statusRepository;

    public StatusService(IStatusRepository statusRepository)
    {
        _statusRepository = statusRepository;
    }

    private StatusDto ToDto(Status status)
    {
        return new StatusDto
        {
        Designation = status.Designation,

        };
    }

    private Status ToModel(CreateStatusDto status)
    {
        return new Status
        {
        Designation = status.Designation,

        };
    }    

    /// <inheritdoc />

    public StatusDto? GetStatusById(int id)
    {
        Status? status = _statusRepository.GetStatusById(id);
        if (status == null) return null;
        StatusDto statusDto = ToDto(status);
        return statusDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<StatusDto> GetAllStatuss()
    {
        return _statusRepository.GetAllStatuss().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddStatus(CreateStatusDto status)
    {
        Status createdStatus = ToModel(status);
        _statusRepository.AddStatus(createdStatus);
        return createdStatus.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateStatus(int id, UpdateStatusDto status)
    {
        Status statusToUpdate = _statusRepository.GetStatusById(id);
        if (statusToUpdate == null) return false;
        //Conversion
        _statusRepository.UpdateStatus(statusToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteStatus(int id)
    {
        Status status = _statusRepository.GetStatusById(id);
        if (status == null) return false;
        _statusRepository.DeleteStatus(status);
        return true;
    }

}
