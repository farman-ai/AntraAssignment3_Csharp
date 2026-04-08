using System.Collections.Generic;

namespace ModularApp
{
    public class Course : ICourseService
    {
        public string Name { get; set; }
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();

        public Course(string name)
        {
            Name = name;
        }

        public void EnrollStudent(Student student)
        {
            EnrolledStudents.Add(student);
        }
    }
}