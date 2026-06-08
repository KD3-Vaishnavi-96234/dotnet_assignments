using System;

namespace EmployeeLib
{
    public class WageEmp : Employee
    {
        private int _hours;
        private int _rate;

        public int Hours
        {
            get => _hours;
            set => _hours = value;
        }

        public int Rate
        {
            get => _rate;
            set => _rate = value;
        }

        public WageEmp() : base()
        {
            Designation = "Wage";
            _hours = 0;
            _rate = 0;
        }

        public WageEmp(string name, bool gender, Date birth, string address, double salary, DepartmentType dept, int hours, int rate)
            : base(name, gender, birth, address, salary, "Wage", dept)
        {
            _hours = hours;
            _rate = rate;
        }

        public override void Accept()
        {
            base.Accept();
            Designation = "Wage";
            Console.Write("Enter Hours Worked: ");
            _hours = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Hourly Rate: ");
            _rate = Convert.ToInt32(Console.ReadLine());
            Salary = _hours * _rate;
        }

        public override void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Hours Worked: {_hours}, Hourly Rate: {_rate:C}";
        }
    }
}
