using System.Runtime.CompilerServices;
using TalentMapIA.Application.DTOs;
using TalentMapIA.Application.Interfaces;
using TalentMapIA.Domain.Entities;

namespace TalentMapIA.Application.Services
{
    public class AssessmentService : IAssessmentService
    {
        public Assessment EvaluateAssessment(AssessmentDto dto)
        {
            foreach (var answer in dto.Answers)
            {
                if (IsCopiedText(answer.Explanation))
                    throw new Exception($"A explicação do adjetivo '{answer.Adjective}' parece ter sido copiada.");
            }

            var assessment = new Assessment
            {
                Id = Guid.NewGuid(),
                CandidateId = dto.CandidateId,
                StartedAt = DateTime.UtcNow
            };

            foreach (var a in dto.Answers)
            {
                assessment.Answers.Add(new AssessmentAnswer
                {
                    Id = Guid.NewGuid(),
                    Adjective = a.Adjective,
                    Explanation = a.Explanation
                });
            }

            assessment.Stars = CalculateStars(assessment);
            assessment.Certified = assessment.Stars >= 4;

            return assessment;
        }
    

        private int CalculateStars(Assessment assessment)
        {
           int stars = assessment.Answers.Count(a => a.Explanation.Length > 20);
            return Math.Min(stars, 5);
        }

        private bool IsCopiedText(string explanation)
        {
            var words = explanation.Split(' ');
            int count = 0;
            foreach (var word in words)
            {
                if (char.IsUpper(word[0])) count++;
                else count = 0;

                if (count > 20) return true;
            }
            return false;
        }


    }
}
