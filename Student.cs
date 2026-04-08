using System;
using System.Collections.Generic;

namespace ModularApp
{
    // Inheritance: Student inherits from Person
    public class Student : Person, IStudentService
    {
        public List<Course> Courses { get; set; } = new List<Course>();
        
        // Simulating grades mapping (Course Name -> Grade)
        public Dictionary<string, string> Grades { get; set; } = new Dictionary<string, string>();

        public Student(string name, DateTime dob) : base(name, dob) { }

        public decimal CalculateGPA()
        {
            // Placeholder logic for abstraction assignment
            return 3.5m; 
        }

        // Polymorphism: Students don't have salaries in this system
        public override decimal CalculateSalary()
        {
            return 0m; 
        }
    }
}