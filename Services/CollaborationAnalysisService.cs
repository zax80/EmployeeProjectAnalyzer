using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeProjectAnalyzer.Models;

namespace EmployeeProjectAnalyzer.Services
{
    public class CollaborationAnalysisService
    {
        public static List<CollaborationResult> AnalyzeCollaborations(List<EmployeeProject> projects)
        {
            var results = new List<CollaborationResult>();
            var today = DateTime.Today;

            // Group projects by ProjectID
            var projectGroups = projects.GroupBy(p => p.ProjectID);

            foreach (var projectGroup in projectGroups)
            {
                var projectEmployees = projectGroup.ToList();

                // Find all pairs of employees in this project
                for (int i = 0; i < projectEmployees.Count - 1; i++)
                {
                    for (int j = i + 1; j < projectEmployees.Count; j++)
                    {
                        var emp1 = projectEmployees[i];
                        var emp2 = projectEmployees[j];

                        // Calculate overlap period
                        var overlapDays = CalculateOverlapDays(emp1, emp2, today);

                        if (overlapDays > 0)
                        {
                            results.Add(new CollaborationResult
                            {
                                EmployeeID1 = Math.Min(emp1.EmpID, emp2.EmpID),
                                EmployeeID2 = Math.Max(emp1.EmpID, emp2.EmpID),
                                ProjectID = projectGroup.Key,
                                DaysWorkedTogether = overlapDays
                            });
                        }
                    }
                }
            }

            return results;
        }

        private static int CalculateOverlapDays(EmployeeProject emp1, EmployeeProject emp2, DateTime today)
        {
            var emp1End = emp1.DateTo ?? today;
            var emp2End = emp2.DateTo ?? today;

            var overlapStart = emp1.DateFrom > emp2.DateFrom ? emp1.DateFrom : emp2.DateFrom;
            var overlapEnd = emp1End < emp2End ? emp1End : emp2End;

            if (overlapStart <= overlapEnd)
            {
                return (overlapEnd - overlapStart).Days + 1;
            }

            return 0;
        }

        public static CollaborationResult GetLongestCollaboration(List<CollaborationResult> collaborations)
        {
            var groupedResults = collaborations
                .GroupBy(c => new { c.EmployeeID1, c.EmployeeID2 })
                .Select(g => new CollaborationResult
                {
                    EmployeeID1 = g.Key.EmployeeID1,
                    EmployeeID2 = g.Key.EmployeeID2,
                    ProjectID = 0, // Multiple projects
                    DaysWorkedTogether = g.Sum(x => x.DaysWorkedTogether)
                })
                .OrderByDescending(r => r.DaysWorkedTogether)
                .FirstOrDefault();

            return groupedResults;
        }
    }
}