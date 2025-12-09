using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Exam;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Exam : ControllerBase
{
    private readonly IExamService _examService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="ExamService"/>.
    /// </summary>
    /// <param name="examService">The reference to the ExamService.</param>
    public Exam(IExamService examService)
    {
        _examService = examService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<ExamDto?> GetExamById(int id)
    {
        ExamDto? examService = _examService.GetExamById(id);
        return examService == null ? NotFound() : Ok(examService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<ExamDto>> GetAllExams()
    {
        return Ok(_examService.GetAllExams());
    }


    [HttpPost]
    public ActionResult AddExam(CreateExamDto exam) //Should return the created?
    {
        int id = _examService.AddExam(exam);
        return CreatedAtAction(nameof(GetExamById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateExam(int id, UpdateExamDto exam)
    {
        return _examService.UpdateExam(id, exam) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteExam(int id)
    {
        return _examService.DeleteExam(id) ? NoContent() : NotFound();
    }

}
