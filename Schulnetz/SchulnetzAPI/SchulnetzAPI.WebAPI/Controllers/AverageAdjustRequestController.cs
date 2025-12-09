using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.AdjustAverageRequest;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class AverageAdjustRequest : ControllerBase
{
    private readonly IAverageAdjustRequestService _averageAdjustRequestService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="AverageAdjustRequestService"/>.
    /// </summary>
    /// <param name="averageAdjustRequestService">The reference to the AverageAdjustRequestService.</param>
    public AverageAdjustRequest(IAverageAdjustRequestService averageAdjustRequestService)
    {
        _averageAdjustRequestService = averageAdjustRequestService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<AverageAdjustRequestDto?> GetAverageAdjustRequestById(int id)
    {
        AverageAdjustRequestDto? averageAdjustRequestService = _averageAdjustRequestService.GetAverageAdjustRequestById(id);
        return averageAdjustRequestService == null ? NotFound() : Ok(averageAdjustRequestService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<AverageAdjustRequestDto>> GetAllAverageAdjustRequests()
    {
        return Ok(_averageAdjustRequestService.GetAllAverageAdjustRequests());
    }


    [HttpPost]
    public ActionResult AddAverageAdjustRequest(CreateAverageAdjustRequestDto averageAdjustRequest) //Should return the created?
    {
        int id = _averageAdjustRequestService.AddAverageAdjustRequest(averageAdjustRequest);
        return CreatedAtAction(nameof(GetAverageAdjustRequestById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateAverageAdjustRequest(int id, UpdateAverageAdjustRequestDto averageAdjustRequest)
    {
        return _averageAdjustRequestService.UpdateAverageAdjustRequest(id, averageAdjustRequest) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteAverageAdjustRequest(int id)
    {
        return _averageAdjustRequestService.DeleteAverageAdjustRequest(id) ? NoContent() : NotFound();
    }

}
