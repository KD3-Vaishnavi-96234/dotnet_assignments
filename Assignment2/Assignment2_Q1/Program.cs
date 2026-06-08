using System;

namespace Assignment2_Q1
{
    struct Student
    {
        private string name;
        private bool gender;
        private int age;
        private int std;
        private char div;
        private double marks;

        public Student()
        {
            name = "Unknown";
            gender = true;
            age = 0;
            std = 0;
            div = 'A';
            marks = 0.0;
        }

        public Student(string n, bool g, int a, int s, char d, double m)
        {
            name = n;
            gender = g;
            age = a;
            std = s;
            div = d;
            marks = m;
        }

        public string GetName() { return name; }
        public void SetName(string n) { name = n; }

        public bool GetGender() { return gender; }
        public void SetGender(bool g) { gender = g; }

        public int GetAge() { return age; }
        public void SetAge(int a) { age = a; }

        public int GetStd() { return std; }
        public void SetStd(int s) { std = s; }

        public char GetDiv() { return div; }
        public void SetDiv(char d) { div = d; }

        public double GetMarks() { return marks; }
        public void SetMarks(double m) { marks = m; }

        public void AcceptDetails()
        {
            Console.WriteLine("\nEnter Student Details:");
            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Gender (true for Male, false for Female): ");
            gender = Convert.ToBoolean(Console.ReadLine());

            Console.Write("Enter Age: ");
            age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Standard (Class): ");
            std = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Division: ");
            div = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter Marks: ");
            marks = Convert.ToDouble(Console.ReadLine());
        }

        public void PrintDetails()
        {
            Console.WriteLine("\n--- Student Details ---");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Gender: {(gender ? "Male" : "Female")}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Standard: {std}");
            Console.WriteLine($"Division: {div}");
            Console.WriteLine($"Marks: {marks}");
            Console.WriteLine("-----------------------");
        }
    }

    class Program
    {
        static void Main()
        {
            Student s1 = new Student();
            Console.WriteLine("Default Student Details:");
            s1.PrintDetails();

            Student s2 = new Student("John Doe", true, 15, 10, 'B', 88.5);
            Console.WriteLine("Parameterized Student Details:");
            s2.PrintDetails();

            s1.SetName("Jane Smith");
            s1.SetMarks(95.2);
            Console.WriteLine($"Updated s1 Name via Getter: {s1.GetName()}");
            Console.WriteLine($"Updated s1 Marks via Getter: {s1.GetMarks()}");

            Student s3 = new Student();
            s3.AcceptDetails();
            s3.PrintDetails();
        }
    }

}
