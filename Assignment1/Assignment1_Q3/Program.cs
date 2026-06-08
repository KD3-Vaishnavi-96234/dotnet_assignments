using System;

using CollegeStudent = NamespaceDemo.College.StudentInfo.Student;
using SchoolStudent = NamespaceDemo.School.StudentInfo.Student;

namespace NamespaceDemo
{
    namespace College
    {
        namespace StudentInfo
        {
            public class Student
            {
                public void ShowDetails()
                {
                    Console.WriteLine("I am a student from the College namespace.");
                }
            }
        }
    }

    namespace School
    {
        namespace StudentInfo
        {
            public class Student
            {
                public void ShowDetails()
                {
                    Console.WriteLine("I am a student from the School namespace.");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            CollegeStudent student1 = new CollegeStudent();
            SchoolStudent student2 = new SchoolStudent();

            Console.WriteLine("Calling methods from different namespaces:");
            student1.ShowDetails();
            student2.ShowDetails();


        }
    }
}