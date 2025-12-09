using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Status;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Status : ControllerBase
{
    private readonly IStatusService _statusService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="StatusService"/>.
    /// </summary>
    /// <param name="statusService">The reference to the StatusService.</param>
    public Status(IStatusService statusService)
    {
        _statusService = statusService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<StatusDto?> GetStatusById(int id)
    {
        StatusDto? statusService = _statusService.GetStatusById(id);
        return statusService == null ? NotFound() : Ok(statusService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<StatusDto>> GetAllStatuss()
    {
        return Ok(_statusService.GetAllStatuss());
    }


    [HttpPost]
    public ActionResult AddStatus(CreateStatusDto status) //Should return the created?
    {
        int id = _statusService.AddStatus(status);
        return CreatedAtAction(nameof(GetStatusById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateStatus(int id, UpdateStatusDto status)
    {
        return _statusService.UpdateStatus(id, status) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteStatus(int id)
    {
        return _statusService.DeleteStatus(id) ? NoContent() : NotFound();
    }

}
