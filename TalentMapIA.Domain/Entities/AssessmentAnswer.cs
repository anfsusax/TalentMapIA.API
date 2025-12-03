namespace TalentMapIA.Domain.Entities
{
    public class AssessmentAnswer
    {
        public Guid Id { get; set; }
        public Guid AssessmentId { get; set; }
        public Assessment Assessment { get; set; }

        public string Adjective { get; set; } // Ex: "Dedicado"
        public string Explanation { get; set; }
    }
}