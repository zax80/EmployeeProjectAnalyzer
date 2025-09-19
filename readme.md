# Employee Project Analyzer

A .NET MAUI application that identifies the pair of employees who have worked together on common projects for the longest total time.

## Features

- Load employee project data from CSV files
- Support multiple date formats (YYYY-MM-DD, DD/MM/YYYY, DD.MM.YYYY, etc.)
- Handle NULL dates (treated as today's date)
- Find longest collaborating employee pair
- Display detailed breakdown of their common projects

## CSV Format

```
EmpID,ProjectID,DateFrom,DateTo
143,12,2013-11-01,2014-01-05
218,10,2012-05-16,NULL
143,10,2009-01-01,2011-04-27
```

## How to Use

1. Run the application
2. Click "Select CSV File & Analyze"
3. Choose your CSV file
4. View results automatically

## Output

- Shows the employee pair with longest total collaboration
- Displays grid with their common projects and days worked together
- If no collaborations found, shows appropriate message

## Requirements

- .NET 8
- .NET MAUI workload
- Visual Studio 2022

## Project Structure

```
Models/
├── EmployeeProject.cs
└── CollaborationResult.cs

Services/
├── DateParsingService.cs
├── CsvParsingService.cs
└── CollaborationAnalysisService.cs

MainPage.xaml
MainPage.xaml.cs
```