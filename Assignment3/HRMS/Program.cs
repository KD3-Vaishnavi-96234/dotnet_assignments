using System;
using EmployeeLib;

namespace HRMS
{
    class Program
    {
        static void Main(string[] sender)
        {
            bool running = true;

            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n================ HRMS TEST BENCH ================");
                Console.ResetColor();
                Console.WriteLine("1. Test Date Class");
                Console.WriteLine("2. Test Person Class");
                Console.WriteLine("3. Test Employee Class");
                Console.WriteLine("4. Test Manager Class");
                Console.WriteLine("5. Test Supervisor Class");
                Console.WriteLine("6. Test Wage Employee Class");
                Console.WriteLine("7. Exit HRMS");
                Console.Write("\nSelect an option (1-7): ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        TestDate();
                        break;
                    case "2":
                        TestPerson();
                        break;
                    case "3":
                        TestEmployee();
                        break;
                    case "4":
                        TestManager();
                        break;
                    case "5":
                        TestSupervisor();
                        break;
                    case "6":
                        TestWageEmployee();
                        break;
                    case "7":
                        running = false;
                        Console.WriteLine("Exiting HRMS Test Bench. Goodbye!");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice! Please select 1 through 7.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"--- {title} ---");
            Console.ResetColor();
        }

        private static void TestDate()
        {
            PrintHeader("Testing Date Class");

            Date d1 = new Date();
            Console.WriteLine($"Default Date initialized: {d1}");

            Date d2 = new Date(29, 2, 2024);
            Console.WriteLine($"Parameterized Date (29/2/2024) is valid? {d2.IsValid()}");

            Console.WriteLine("\n[Console Input Testing]");
            Date d3 = new Date();
            d3.AcceptDate();

            Console.Write("Printed Date Output: ");
            d3.PrintDate();
            Console.WriteLine($"Is entered date valid? {d3.IsValid()}");
        }

        private static void TestPerson()
        {
            PrintHeader("Testing Person Class");

            Person p1 = new Person();
            Console.WriteLine("Default Person:");
            p1.Print();

            Console.WriteLine("\n[Console Input Testing]");
            Person p2 = new Person();
            p2.Accept();

            Console.WriteLine("\nResulting Person Details:");
            p2.Print();
        }

        private static void TestEmployee()
        {
            PrintHeader("Testing Employee Class");

            Date empDob = new Date(15, 5, 1995);
            Employee emp1 = new Employee("Alice Smith", true, empDob, "123 Main St", 75000, "Developer", DepartmentType.IT);
            Console.WriteLine("Parameterized Employee:");
            emp1.Print();

            Console.WriteLine("\n[Console Input Testing]");
            Employee emp2 = new Employee();
            emp2.Accept();

            Console.WriteLine("\nResulting Employee Details:");
            emp2.Print();
        }

        private static void TestManager()
        {
            PrintHeader("Testing Manager Class");

            Date mgrDob = new Date(1, 1, 1985);
            Manager mgr1 = new Manager("Bob Johnson", true, mgrDob, "456 Wall St", 120000, DepartmentType.Finance, 15000);
            Console.WriteLine("Parameterized Manager:");
            mgr1.Print();

            Console.WriteLine("\n[Console Input Testing]");
            Manager mgr2 = new Manager();
            mgr2.Accept();

            Console.WriteLine("\nResulting Manager Details:");
            mgr2.Print();
        }

        private static void TestSupervisor()
        {
            PrintHeader("Testing Supervisor Class");

            Console.WriteLine("[Console Input Testing]");
            Supervisor sup = new Supervisor();
            sup.Accept();

            Console.WriteLine("\nResulting Supervisor Details:");
            sup.Print();
        }

        private static void TestWageEmployee()
        {
            PrintHeader("Testing Wage Employee Class");

            Console.WriteLine("[Console Input Testing]");
            WageEmp wageEmp = new WageEmp();
            wageEmp.Accept();

            Console.WriteLine("\nResulting Wage Employee Details (Salary auto-updated):");
            wageEmp.Print();
        }
    }
}
