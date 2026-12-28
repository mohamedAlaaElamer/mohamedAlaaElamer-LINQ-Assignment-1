using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);



// Q04
var instructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5);

foreach (var instructor in instructors)
    Console.WriteLine($"{instructor.HireDate.ToString("yyyy-MM-dd")} {instructor.User.FirstName} {instructor.User.LastName} , {instructor.AcademicTitle}");

Console.WriteLine("--------------------------------------------");

// Q03
var emptySections = db.SectionList
    .Where(section => section.Enrollments.Count == 0 && section.Term.TermCode == "2026-SPRING");

foreach (var section in emptySections)
{
    Console.WriteLine($"{section.SectionCode} {section.Course.Title} (capacity {section.Capacity})");
}


