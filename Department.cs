using System;
using System.Collections.Generic;

namespace ModularApp
{
    public class Department : IDepartmentService
    {
        public string Name { get; set; }
        public Instructor Head { get; private set; }
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<Course> CoursesOffered { get; set; } = new List<Course>();

        public Department(string name)
        {
            Name = name;
        }

        public void SetHead(Instructor instructor)
        {
            Head = instructor;
            instructor.IsHeadOfDepartment = true;
        }
    }
}