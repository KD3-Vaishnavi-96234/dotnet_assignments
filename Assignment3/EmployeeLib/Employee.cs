using System;

namespace EmployeeLib
{
    public class Employee : Person
    {
        private static int _count = 0;
        private int _id;
        private double _salary;
        private string _designation;
        private DepartmentType _dept;

        public int Id => _id;

        public double Salary
        {
            get => _salary;
            set => _salary = value;
        }

        public string Designation
        {
            get => _designation;
            set => _designation = value;
        }

        public DepartmentType Dept
        {
            get => _dept;
            set => _dept = value;
        }

        public Employee() : base()
        {
            _id = ++_count;
            _salary = 0.0;
            _designation = "Associate";
            _dept = DepartmentType.IT;
        }

        public Employee(string name, bool gender, Date birth, string address, double salary, string designation, DepartmentType dept)
            : base(name, gender, birth, address)
        {
            _id = ++_count;
            _salary = salary;
            _designation = designation;
            _dept = dept;
        }

        public override void Accept()
        {
            base.Accept();
            Console.Write("Enter Salary: ");
            _salary = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter Designation: ");
            _designation = Console.ReadLine();
            Console.WriteLine("Select Department (0:HR, 1:IT, 2:Sales, 3:Marketing, 4:Finance): ");
            _dept = (DepartmentType)Convert.ToInt32(Console.ReadLine());
        }

        public override void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"{base.ToString()}, EmpId: {_id}, Designation: {_designation}, Department: {_dept}, Salary: {_salary:C}";
        }
    }
}
