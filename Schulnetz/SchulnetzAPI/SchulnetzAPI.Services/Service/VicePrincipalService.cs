using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.VicePrincipal;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class VicePrincipalService : IVicePrincipalService
{
    private readonly IVicePrincipalRepository _vicePrincipalRepository;

    public VicePrincipalService(IVicePrincipalRepository vicePrincipalRepository)
    {
        _vicePrincipalRepository = vicePrincipalRepository;
    }

    private VicePrincipalDto ToDto(VicePrincipal vicePrincipal)
    {
        return new VicePrincipalDto
        {
        DepartmentId = vicePrincipal.DepartmentId,
        Firstname = vicePrincipal.Firstname,
        Lastname = vicePrincipal.Lastname,
        Email = vicePrincipal.Email,

        };
    }

    private VicePrincipal ToModel(CreateVicePrincipalDto vicePrincipal)
    {
        return new VicePrincipal
        {
        DepartmentId = vicePrincipal.DepartmentId,
        Firstname = vicePrincipal.Firstname,
        Lastname = vicePrincipal.Lastname,
        Email = vicePrincipal.Email,

        };
    }    

    /// <inheritdoc />

    public VicePrincipalDto? GetVicePrincipalById(int id)
    {
        VicePrincipal? vicePrincipal = _vicePrincipalRepository.GetVicePrincipalById(id);
        if (vicePrincipal == null) return null;
        VicePrincipalDto vicePrincipalDto = ToDto(vicePrincipal);
        return vicePrincipalDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<VicePrincipalDto> GetAllVicePrincipals()
    {
        return _vicePrincipalRepository.GetAllVicePrincipals().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddVicePrincipal(CreateVicePrincipalDto vicePrincipal)
    {
        VicePrincipal createdVicePrincipal = ToModel(vicePrincipal);
        _vicePrincipalRepository.AddVicePrincipal(createdVicePrincipal);
        return createdVicePrincipal.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateVicePrincipal(int id, UpdateVicePrincipalDto vicePrincipal)
    {
        VicePrincipal vicePrincipalToUpdate = _vicePrincipalRepository.GetVicePrincipalById(id);
        if (vicePrincipalToUpdate == null) return false;
        //Conversion
        _vicePrincipalRepository.UpdateVicePrincipal(vicePrincipalToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteVicePrincipal(int id)
    {
        VicePrincipal vicePrincipal = _vicePrincipalRepository.GetVicePrincipalById(id);
        if (vicePrincipal == null) return false;
        _vicePrincipalRepository.DeleteVicePrincipal(vicePrincipal);
        return true;
    }

}
