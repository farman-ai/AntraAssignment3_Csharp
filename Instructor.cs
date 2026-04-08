using System;

namespace ModularApp
{
    // Inheritance: Instructor inherits from Person
    public class Instructor : Person, IInstructorService
    {
        public DateTime JoinDate { get; set; }
        public bool IsHeadOfDepartment { get; set; }

        public Instructor(string name, DateTime dob, DateTime joinDate) 
            : base(name, dob)
        {
            JoinDate = joinDate;
        }

        public decimal CalculateBonus()
        {
            int yearsOfExperience = DateTime.Now.Year - JoinDate.Year;
            return yearsOfExperience * 1000m;
        }

        // Polymorphism: Overriding the base method
        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + CalculateBonus();
        }
    }
}