using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.VicePrincipal;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class VicePrincipal : ControllerBase
{
    private readonly IVicePrincipalService _vicePrincipalService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="VicePrincipalService"/>.
    /// </summary>
    /// <param name="vicePrincipalService">The reference to the VicePrincipalService.</param>
    public VicePrincipal(IVicePrincipalService vicePrincipalService)
    {
        _vicePrincipalService = vicePrincipalService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<VicePrincipalDto?> GetVicePrincipalById(int id)
    {
        VicePrincipalDto? vicePrincipalService = _vicePrincipalService.GetVicePrincipalById(id);
        return vicePrincipalService == null ? NotFound() : Ok(vicePrincipalService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<VicePrincipalDto>> GetAllVicePrincipals()
    {
        return Ok(_vicePrincipalService.GetAllVicePrincipals());
    }


    [HttpPost]
    public ActionResult AddVicePrincipal(CreateVicePrincipalDto vicePrincipal) //Should return the created?
    {
        int id = _vicePrincipalService.AddVicePrincipal(vicePrincipal);
        return CreatedAtAction(nameof(GetVicePrincipalById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateVicePrincipal(int id, UpdateVicePrincipalDto vicePrincipal)
    {
        return _vicePrincipalService.UpdateVicePrincipal(id, vicePrincipal) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteVicePrincipal(int id)
    {
        return _vicePrincipalService.DeleteVicePrincipal(id) ? NoContent() : NotFound();
    }

}
