using System;
using System.Collections.Generic;
using System.Linq;

namespace eczane_mulakat
{
    public class SessionState
    {
        public int Index { get; set; } = 0;
        public string FullName { get; set; } = string.Empty;
        // Yeni alanlar: Değerlendirme tarihi ve rapor bölümleri
        public DateTime AssessmentDate { get; set; } = DateTime.Now;
        public List<string> Highlights { get; } = new();
        public List<string> Risks { get; } = new();
        public List<string> NextSteps { get; } = new();
        public List<(int Qid, char Choice)> Answers { get; } = new();
        public Dictionary<string, int> Scores { get; } = new()
        {
            {"Leader", 0}, {"Manager", 0}, {"Sales", 0}, {"Support", 0}
        };

        public void SetChoice(int qid, char letter)
        {
            var existing = Answers.FindIndex(a => a.Qid == qid);
            if (existing >= 0) Answers[existing] = (qid, letter);
            else Answers.Add((qid, letter));
        }

        public void RecalcScores()
        {
            Scores["Leader"] = Scores["Manager"] = Scores["Sales"] = Scores["Support"] = 0;
            foreach (var a in Answers)
            {
                switch (char.ToUpperInvariant(a.Choice))
                {
                    case 'A': Scores["Leader"]++; break;
                    case 'B': Scores["Manager"]++; break;
                    case 'C': Scores["Sales"]++; break;
                    case 'D': Scores["Support"]++; break;
                }
            }
        }

        public string GetTopCategory()
        {
            var order = new[] { "Leader", "Manager", "Sales", "Support" };
            return order
                .OrderByDescending(k => Scores[k])
                .First();
        }

        public string GetLowestCategory()
        {
            var order = new[] { "Leader", "Manager", "Sales", "Support" };
            return order
                .OrderBy(k => Scores[k])
                .First();
        }
    }
}