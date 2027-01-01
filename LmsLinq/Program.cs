using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Windows.Markup;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);

// Q03
var emptySections = db.SectionList
    .Where(section => section.Enrollments.Count == 0 && section.Term.TermCode == "2026-SPRING");

foreach (var section in emptySections)
{
    Console.WriteLine($"{section.SectionCode} {section.Course.Title} (capacity {section.Capacity})");
}

Console.WriteLine("--------------------------------------------");



// Q04
var instructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5);

foreach (var instructor in instructors)
    Console.WriteLine($"{instructor.HireDate.ToString("yyyy-MM-dd")} {instructor.User.FirstName} {instructor.User.LastName} , {instructor.AcademicTitle}");

Console.WriteLine("--------------------------------------------");

// Q05
var weekOrder = "SMTWRF";

var weekClasses = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202500108"
    && enrollment.Section.Term.TermCode == "2026-SPRING"
    && enrollment.EnrollmentStatus.Name == "Enrolled")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot => weekOrder.IndexOf(slot.DayCode))
    .ThenBy(slot => slot.StartTime);

foreach (var slot in weekClasses)
    Console.WriteLine($"{slot.DayCode} {slot.StartTime.ToString("hh:mm")}-{slot.EndTime.ToString("hh:mm")} {slot.Section.Course.Code} {slot.Section.Course.Title} @ {slot.Section.Location}");

Console.WriteLine("--------------------------------------------");

// Q09

var keyword = "data";

List<object> results = [
    .. db.CourseList.Where(course => course.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)),
    .. db.ProgramList.Where(program => program.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)),
    .. db.DepartmentList.Where(department => department.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)),

    ];

var courses = results.OfType<Course>();

Console.WriteLine($"{results.Count} results; Courses tab:");

foreach (var course in courses)
{
    Console.WriteLine($"{course.Code} {course.Title}");
}

Console.WriteLine("--------------------------------------------");

// Q11

int page = 2 , size = 10;

var names = db.EnrollmentList
    .Where(enrollment => enrollment.EnrollmentStatus.Name == "Enrolled" && enrollment.Section.SectionCode == "CS101-T6-S1")
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}")
    .Skip((page - 1) * size)
    .Take(size)
    .ToList();

Console.WriteLine(string.Join(" | ", names));

Console.WriteLine("--------------------------------------------");

// Q13

var unpaidInvoices = db.InvoiceList
    .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
    .Select(invoice => invoice.Student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .Chunk(100);

foreach (var emailGroup in unpaidInvoices)
{
    Console.WriteLine($"batch of {emailGroup.Length}: {emailGroup[0]} .. {emailGroup[^1]}");
}