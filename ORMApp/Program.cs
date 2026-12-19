using Microsoft.EntityFrameworkCore;
using TrasfolwerStudentsApp.Data;
using TrasfolwerStudentsApp.Entities;
using ZstdSharp.Unsafe;

class Program
{
    static async Task Main(string[]args)
    {
        using var context=new StudentDbContext();
        Console.WriteLine("Transfolwer Students Management");
        Console.WriteLine("---------------------------");

        bool exit=false;
        while(!exit)
        {
            Console.WriteLine("\n1. Add Student");
            Console.WriteLine("2. Display Students");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Exit");

            Console.WriteLine("\n Enter Choice");

            string? choice = Console.ReadLine();

            switch(choice)
            {
                case "1":
                     await AddStudent(context);
                     break;
                case "2":
                     await DisplayStudent(context);
                     break;
                case "3":
                     await UpdateStudent(context);
                     break;
                case "4":
                     await DeleteStudent(context);
                     break;
                case "5":
                     exit=true;
                     break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            
        }
    }

    static async Task AddStudent(StudentDbContext context)
    {
         Console.Write("Enter Student Name: ");
         string? StudName=Console.ReadLine();

        Console.Write("Enter Age: ");
        int Age = int.Parse(Console.ReadLine()!);

        Console.Write("Enter City: ");
        string? City=Console.ReadLine();

        Student students=new Student
        {
            StudName=StudName,
            Age=Age,
            City=City,
        };

        context.Students.Add(students);

        await context.SaveChangesAsync();

         Console.WriteLine($"Student Added Successfully. ID: {students.Id}");
    }

    static async Task DisplayStudent(StudentDbContext context)
    {
        var students=await context.Students.AsTracking().ToListAsync();
        Console.WriteLine("\nStudnets Records");
        Console.WriteLine("--------------------------------");
        foreach(var stud in students)
        {
            Console.WriteLine(
                $"{stud.Id} | {stud.StudName} | {stud.Age} | {stud.City}");
        }
    }

    static async Task UpdateStudent(StudentDbContext context)
    {
        Console.WriteLine("Enter Student ID:");
        if(!int.TryParse(Console.ReadLine(),out int id))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        var students=await context.Students.FindAsync(id);
        if(students==null)
        {
            Console.WriteLine("Student Not FOund!");
            return;
        }
         Console.Write("Enter New Name: ");
        students.StudName = Console.ReadLine();

        Console.Write("Reset The age: ");
        students.Age = int.Parse(Console.ReadLine()!);

        Console.Write("Enter New City: ");
        students.City = Console.ReadLine();

        await context.SaveChangesAsync();

        Console.WriteLine("Students info Updated Successfully!");
    }

    static async Task DeleteStudent(StudentDbContext context)
    {
        Console.Write("Enter Employee ID: ");
        if(!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Students ID!.");
            return;
        }

        var students= await context.Students.FindAsync(id);
        if(students==null)
        {
            Console.WriteLine("Student Not Found!");
            return;
        }
        context.Students.Remove(students);
        await context.SaveChangesAsync();
        Console.WriteLine("Student Deleted Successfully!");
    }
}
