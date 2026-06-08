using System;

namespace EmployeeLib
{
    public class Manager : Employee
    {
        private double _bonus;

        public double Bonus
        {
            get => _bonus;
            set => _bonus = value;
        }

        public Manager() : base()
        {
            Designation = "Manager";
            _bonus = 0.0;
        }

        public Manager(string name, bool gender, Date birth, string address, double salary, DepartmentType dept, double bonus)
            : base(name, gender, birth, address, salary, "Manager", dept)
        {
            _bonus = bonus;
        }

        public override void Accept()
        {
            base.Accept();
            Designation = "Manager";
            Console.Write("Enter Manager Bonus: ");
            _bonus = Convert.ToDouble(Console.ReadLine());
        }

        public override void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Bonus: {_bonus:C}";
        }
    }
}
