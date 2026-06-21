using System;
using System.Collections.Generic;
using System.Linq;

namespace CodeLens.McpServer.Features.CodeAnalysis.Models
{
    public class AnalysisResult
    {
        // Properties are strictly read-only from the outside
        public IReadOnlyList<Finding> Findings { get; }
        public int HealthScore { get; }
        public char Grade { get; }

        public AnalysisResult(IEnumerable<Finding> findings)
        {
            // Protect against nulls and lock the collection
            Findings = findings?.ToList() ?? new List<Finding>();

            // 1. Calculate the base score
            int score = 100;
            foreach (var finding in Findings)
            {
                score -= finding.Severity switch
                {
                    FindingSeverity.Error => 10,
                    FindingSeverity.Warning => 3,
                    FindingSeverity.Info => 1,
                    _ => 0
                };
            }

            // 2. Clamp the score so it never drops below absolute zero
            HealthScore = Math.Max(0, score);

            // 3. Assign the mathematical grade
            Grade = HealthScore switch
            {
                >= 90 => 'A',
                >= 75 => 'B',
                >= 60 => 'C',
                >= 40 => 'D',
                _ => 'F'
            };
        }
    }
}
