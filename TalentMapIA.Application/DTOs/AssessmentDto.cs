namespace TalentMapIA.Application.DTOs
{
    public class AssessmentDto
    {
        public Guid CandidateId { get; set; }
        public List<AssessmentAnswerDto> Answers { get; set; } = new List<AssessmentAnswerDto>();
    }
}
