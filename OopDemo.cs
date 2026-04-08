using System;

namespace ModularApp
{
    public static class OopDemo
    {
        public static void RunDemo()
        {
            Console.WriteLine("--- OOP Principles Demonstration ---");
            
            Instructor instructor = new Instructor("Dr. Alan Turing", new DateTime(1912, 6, 23), new DateTime(2010, 8, 1));
            instructor.BaseSalary = 60000m;
            
            Student student = new Student("Ada Lovelace", new DateTime(2002, 12, 10));
            
            Department compSci = new Department("Computer Science");
            compSci.SetHead(instructor);

            Console.WriteLine($"Instructor: {instructor.Name}");
            Console.WriteLine($"Age: {instructor.CalculateAge()}");
            Console.WriteLine($"Total Salary (Base + Bonus): ${instructor.CalculateSalary()}");
            Console.WriteLine($"Is Department Head: {instructor.IsHeadOfDepartment}");
            Console.WriteLine();
            
            Console.WriteLine($"Student: {student.Name}");
            Console.WriteLine($"Age: {student.CalculateAge()}");
            Console.WriteLine($"GPA: {student.CalculateGPA()}");
            Console.WriteLine($"Total Salary: ${student.CalculateSalary()} (Students earn nothing)");
        }
    }
}