using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EmployeeProjectAnalyzer.Models;

namespace EmployeeProjectAnalyzer.Services
{
    public class CsvParsingService
    {
        public static List<EmployeeProject> ParseCsvFile(string filePath)
        {
            var projects = new List<EmployeeProject>();

            try
            {
                var lines = File.ReadAllLines(filePath);

                foreach (var line in lines.Skip(1)) // Skip header if present
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',').Select(p => p.Trim()).ToArray();

                    if (parts.Length >= 4)
                    {
                        if (int.TryParse(parts[0], out int empId) &&
                            int.TryParse(parts[1], out int projectId))
                        {
                            var dateFrom = DateParsingService.ParseDate(parts[2]);
                            var dateTo = DateParsingService.ParseDate(parts[3]);

                            if (dateFrom.HasValue)
                            {
                                projects.Add(new EmployeeProject
                                {
                                    EmpID = empId,
                                    ProjectID = projectId,
                                    DateFrom = dateFrom.Value,
                                    DateTo = dateTo
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error parsing CSV file: {ex.Message}");
            }

            return projects;
        }
    }
}