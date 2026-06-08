using System;

namespace EmployeeLib
{
    public class Person
    {
        private string _name;
        private bool _gender;
        private Date _birth;
        private string _address;

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public bool Gender
        {
            get => _gender;
            set => _gender = value;
        }

        public Date Birth
        {
            get => _birth;
            set => _birth = value;
        }

        public string Address
        {
            get => _address;
            set => _address = value;
        }

        public int Age => Date.CalculateAge(_birth);

        public Person()
        {
            _name = "Unknown";
            _gender = true;
            _birth = new Date();
            _address = "Not Provided";
        }

        public Person(string name, bool gender, Date birth, string address)
        {
            _name = name;
            _gender = gender;
            _birth = birth;
            _address = address;
        }

        public virtual void Accept()
        {
            Console.Write("Enter Name: ");
            _name = Console.ReadLine();
            Console.Write("Enter Gender (Male/Female): ");
            string genInput = Console.ReadLine() ?? "";
            _gender = genInput.Equals("Male", StringComparison.OrdinalIgnoreCase);
            Console.WriteLine("Enter Date of Birth:");
            _birth.AcceptDate();
            Console.Write("Enter Address: ");
            _address = Console.ReadLine();
        }

        public virtual void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            string genderStr = _gender ? "Male" : "Female";
            return $"Name: {_name}, Gender: {genderStr}, DOB: {_birth}, Age: {Age}, Address: {_address}";
        }
    }
}
