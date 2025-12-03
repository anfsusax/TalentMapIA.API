namespace TalentMapIA.Domain.Entities
{
    public class Candidate
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime RegisteredAt { get; set; }

        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
    }
}
