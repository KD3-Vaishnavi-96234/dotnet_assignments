namespace Assignment1_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            if (args.Length < 3)
            {
                Console.WriteLine("Error: Missing arguments.");
                Console.WriteLine("Usage: Program <number1> <operator> <number2>");
                Console.WriteLine("Example: Program 10 + 5");
                return;
            }

            if (!double.TryParse(args[0], out double num1))
            {
                Console.WriteLine($"Error: '{args[0]}' is not a valid number.");
                return;
            }

            string op = args[1];

            if (!double.TryParse(args[2], out double num2))
            {
                Console.WriteLine($"Error: '{args[2]}' is not a valid number.");
                return;
            }

            double result = 0;
            bool validOperation = true;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;

                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                case "x": // Fallthrough case to support 'x' for multiplication
                    result = num1 * num2;
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        validOperation = false;
                    }
                    else
                    {
                        result = num1 / num2;
                    }
                    break;

                default:
                    Console.WriteLine($"Error: Invalid operator '{op}'. Use +, -, *, or /.");
                    validOperation = false;
                    break;
            }

            if (validOperation)
            {
                Console.WriteLine($"{num1} {op} {num2} = {result}");
            }
    ;
        }
    }
}
