using System;

namespace EmployeeLib
{
    public class Supervisor : Employee
    {
        private int _subordinates;

        public int Subordinates
        {
            get => _subordinates;
            set => _subordinates = value;
        }

        public Supervisor() : base()
        {
            Designation = "Supervisor";
            _subordinates = 0;
        }

        public Supervisor(string name, bool gender, Date birth, string address, double salary, DepartmentType dept, int subordinates)
            : base(name, gender, birth, address, salary, "Supervisor", dept)
        {
            _subordinates = subordinates;
        }

        public override void Accept()
        {
            base.Accept();
            Designation = "Supervisor";
            Console.Write("Enter Number of Subordinates: ");
            _subordinates = Convert.ToInt32(Console.ReadLine());
        }

        public override void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Subordinates Managed: {_subordinates}";
        }
    }
}
