using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Specialisation;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class SpecialisationService : ISpecialisationService
{
    private readonly ISpecialisationRepository _specialisationRepository;

    public SpecialisationService(ISpecialisationRepository specialisationRepository)
    {
        _specialisationRepository = specialisationRepository;
    }

    private SpecialisationDto ToDto(Specialisation specialisation)
    {
        return new SpecialisationDto
        {
        Designation = specialisation.Designation,

        };
    }

    private Specialisation ToModel(CreateSpecialisationDto specialisation)
    {
        return new Specialisation
        {
        Designation = specialisation.Designation,

        };
    }    

    /// <inheritdoc />

    public SpecialisationDto? GetSpecialisationById(int id)
    {
        Specialisation? specialisation = _specialisationRepository.GetSpecialisationById(id);
        if (specialisation == null) return null;
        SpecialisationDto specialisationDto = ToDto(specialisation);
        return specialisationDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<SpecialisationDto> GetAllSpecialisations()
    {
        return _specialisationRepository.GetAllSpecialisations().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddSpecialisation(CreateSpecialisationDto specialisation)
    {
        Specialisation createdSpecialisation = ToModel(specialisation);
        _specialisationRepository.AddSpecialisation(createdSpecialisation);
        return createdSpecialisation.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateSpecialisation(int id, UpdateSpecialisationDto specialisation)
    {
        Specialisation specialisationToUpdate = _specialisationRepository.GetSpecialisationById(id);
        if (specialisationToUpdate == null) return false;
        //Conversion
        _specialisationRepository.UpdateSpecialisation(specialisationToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteSpecialisation(int id)
    {
        Specialisation specialisation = _specialisationRepository.GetSpecialisationById(id);
        if (specialisation == null) return false;
        _specialisationRepository.DeleteSpecialisation(specialisation);
        return true;
    }

}
