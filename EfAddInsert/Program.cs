using EfAddInsert.DbContextAcademy;
using EfAddInsert.Entites;
public class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Search Student with Id");
            Console.WriteLine("3. Look all students");
            Console.WriteLine("4. Delete student with id");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    GetStudentById();
                    break;
                case "3":
                    GetAllStudents();
                    break;
                case "4":
                    DeleteStudentById();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Wrong Choice!");
                    break;
            }
        }
    }



    static void AddStudent()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Surname: ");
        string surname = Console.ReadLine();

        using var context = new AcademyDbContext();
        var student = new Student { Name = name, Surname = surname };
        context.Students.Add(student);
        context.SaveChanges();

        Console.WriteLine("Add Student Succesfully");
    }

    static void GetStudentById()
    {
        Console.Write("Enter id :  ");
        var input = Console.ReadLine();
        if (!int.TryParse(input, out var id))
        {
            Console.WriteLine("Wrong Id.");
            return;
        }

        using var context = new AcademyDbContext();
        var student = context.Students.Find(id);

        if (student == null)
        {
            Console.WriteLine("Student cant find");
        }
        else
        {
            Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Surname: {student.Surname}");
        }
    }

    static void GetAllStudents()
    {
        Console.WriteLine("1. A-Z");
        Console.WriteLine("2. Z-A ");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();

        using var context = new AcademyDbContext();
        var students = context.Students.AsQueryable();

        if (choice == "1")
        {
            students = students.OrderBy(s => s.Name).ThenBy(s => s.Surname);
        }
        else if (choice == "2")
        {
            students = students.OrderByDescending(s => s.Name).ThenByDescending(s => s.Surname);
        }
        else
        {
            Console.WriteLine("Wrong Choice");
            return;
        }

        foreach (var student in students)
        {
            Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Surname: {student.Surname}");
        }
    }

    static void DeleteStudentById()
    {
        Console.Write("Enter id :  ");
        var input = Console.ReadLine();
        if (!int.TryParse(input, out var id))
        {
            Console.WriteLine("Wrong Id.");
            return;
        }

        using var context = new AcademyDbContext();
        var student = context.Students.Find(id);

        if (student == null)
        {
            Console.WriteLine("Student cant find.");
        }
        else
        {
            context.Students.Remove(student);
            context.SaveChanges();
            Console.WriteLine("Student deleted succesfully");
        }
    }


}