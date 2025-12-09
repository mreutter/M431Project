using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.GradeAdjustRequest;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class GradeAdjustRequest : ControllerBase
{
    private readonly IGradeAdjustRequestService _gradeAdjustRequestService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="GradeAdjustRequestService"/>.
    /// </summary>
    /// <param name="gradeAdjustRequestService">The reference to the GradeAdjustRequestService.</param>
    public GradeAdjustRequest(IGradeAdjustRequestService gradeAdjustRequestService)
    {
        _gradeAdjustRequestService = gradeAdjustRequestService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<GradeAdjustRequestDto?> GetGradeAdjustRequestById(int id)
    {
        GradeAdjustRequestDto? gradeAdjustRequestService = _gradeAdjustRequestService.GetGradeAdjustRequestById(id);
        return gradeAdjustRequestService == null ? NotFound() : Ok(gradeAdjustRequestService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<GradeAdjustRequestDto>> GetAllGradeAdjustRequests()
    {
        return Ok(_gradeAdjustRequestService.GetAllGradeAdjustRequests());
    }


    [HttpPost]
    public ActionResult AddGradeAdjustRequest(CreateGradeAdjustRequestDto gradeAdjustRequest) //Should return the created?
    {
        int id = _gradeAdjustRequestService.AddGradeAdjustRequest(gradeAdjustRequest);
        return CreatedAtAction(nameof(GetGradeAdjustRequestById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateGradeAdjustRequest(int id, UpdateGradeAdjustRequestDto gradeAdjustRequest)
    {
        return _gradeAdjustRequestService.UpdateGradeAdjustRequest(id, gradeAdjustRequest) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteGradeAdjustRequest(int id)
    {
        return _gradeAdjustRequestService.DeleteGradeAdjustRequest(id) ? NoContent() : NotFound();
    }

}
