namespace TalentMapIA.Domain.Entities
{
    public class Assessment
    {
        public Guid Id { get; set; }
        public Guid CandidateId { get; set; }
        public Candidate Candidate { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public ICollection<AssessmentAnswer> Answers { get; set; } = new List<AssessmentAnswer>();

        public int Stars { get; set; }  
        public bool Certified { get; set; }  
    }
}