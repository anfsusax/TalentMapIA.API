using Microsoft.AspNetCore.Mvc;
using TalentMapIA.Application.DTOs;
using TalentMapIA.Application.Interfaces;
using TalentMapIA.Domain.Entities;

namespace TalentMapIA.API.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class AssessmentController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;
        public AssessmentController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }
        [HttpPost("evaluate")]
        public ActionResult<Assessment> Evaluate([FromBody] AssessmentDto dto)
        {
            try
            {
                var assessment = _assessmentService.EvaluateAssessment(dto);
                return Ok(assessment);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
