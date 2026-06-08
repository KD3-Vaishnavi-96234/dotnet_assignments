using System;
using System.IO;
using System.Reflection;

namespace MathsReflectionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string assemblyPath = @"C:\Users\Dell\Desktop\Sunbeam\SunbeamAssignments\dotnet_assignments\Assignment4\MathsLib\bin\Debug\net10.0\MathsLib.dll";

            if (!File.Exists(assemblyPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: DLL file not found at path: {assemblyPath}");
                Console.WriteLine("Please compile MathsLib and copy the correct absolute path.");
                Console.ResetColor();
                return;
            }

            try
            {
                Assembly asm = Assembly.LoadFrom(assemblyPath);
                Type mathsType = asm.GetType("MathsLib.Maths");

                if (mathsType == null)
                {
                    Console.WriteLine("Error: Could not find type 'MathsLib.Maths' inside the library.");
                    return;
                }

                object mathsInstance = Activator.CreateInstance(mathsType);
                bool running = true;

                while (running)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n--- Reflection Maths Menu ---");
                    Console.ResetColor();
                    Console.WriteLine("1. Sum");
                    Console.WriteLine("2. Subtract");
                    Console.WriteLine("3. Multiply");
                    Console.WriteLine("4. Divide");
                    Console.WriteLine("5. Exit");
                    Console.Write("Choose an operation (1-5): ");

                    string choice = Console.ReadLine() ?? "";
                    if (choice == "5")
                    {
                        running = false;
                        continue;
                    }

                    string methodName = choice switch
                    {
                        "1" => "Sum",
                        "2" => "Subtract",
                        "3" => "Multiply",
                        "4" => "Divide",
                        _ => ""
                    };

                    if (string.IsNullOrEmpty(methodName))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid selection!");
                        Console.ResetColor();
                        continue;
                    }

                    MethodInfo method = mathsType.GetMethod(methodName);
                    if (method == null)
                    {
                        Console.WriteLine($"Error: Method '{methodName}' not found.");
                        continue;
                    }

                    Console.Write("Enter first number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    if (methodName == "Divide" && num2 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Cannot divide by zero!");
                        Console.ResetColor();
                        continue;
                    }

                    object[] parameters = new object[] { num1, num2 };
                    object result = method.Invoke(mathsInstance, parameters);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result of {methodName}: {result}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected reflection error occurred: {ex.Message}");
            }
        }
    }
}
