using TalentMapIA.Application.DTOs;
using TalentMapIA.Domain.Entities;

namespace TalentMapIA.Application.Interfaces
{
    public interface IAssessmentService
    {
        Assessment EvaluateAssessment(AssessmentDto dto);
    }
}
