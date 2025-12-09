using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Specialisation;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Specialisation : ControllerBase
{
    private readonly ISpecialisationService _specialisationService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="SpecialisationService"/>.
    /// </summary>
    /// <param name="specialisationService">The reference to the SpecialisationService.</param>
    public Specialisation(ISpecialisationService specialisationService)
    {
        _specialisationService = specialisationService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<SpecialisationDto?> GetSpecialisationById(int id)
    {
        SpecialisationDto? specialisationService = _specialisationService.GetSpecialisationById(id);
        return specialisationService == null ? NotFound() : Ok(specialisationService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<SpecialisationDto>> GetAllSpecialisations()
    {
        return Ok(_specialisationService.GetAllSpecialisations());
    }


    [HttpPost]
    public ActionResult AddSpecialisation(CreateSpecialisationDto specialisation) //Should return the created?
    {
        int id = _specialisationService.AddSpecialisation(specialisation);
        return CreatedAtAction(nameof(GetSpecialisationById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateSpecialisation(int id, UpdateSpecialisationDto specialisation)
    {
        return _specialisationService.UpdateSpecialisation(id, specialisation) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteSpecialisation(int id)
    {
        return _specialisationService.DeleteSpecialisation(id) ? NoContent() : NotFound();
    }

}
