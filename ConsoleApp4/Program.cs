// Sorting (OrderBy)
List<Student> students = new List<Student>
        {
            new Student { Name = "Prakash" },
            new Student { Name = "Bishal" },
            new Student { Name = "Rohan" },
            new Student { Name = "Aayush" },
            new Student { Name = "Kritika" },
            new Student { Name = "Nischal" },
            new Student { Name = "Puja" },
            new Student { Name = "Saroj" },
            new Student { Name = "Manish" },
            new Student { Name = "Bibek" }
        };

var sortedStudents = students.OrderBy(s => s.Name);

Console.WriteLine("\nStudents Sorted Alphabetically:");
foreach (var s in sortedStudents)
    Console.WriteLine(s.Name);
    }
}

public class Student
{
    public string Name { get; set; }
}
