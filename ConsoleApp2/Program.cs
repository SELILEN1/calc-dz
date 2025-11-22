namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Калькулятор на C#, без ошибок");
            Console.WriteLine("Введите 1 число: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите 2 число: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите операцию: +, -, *, /, ^n ");
            string c = Console.ReadLine();
            switch (c)
            {
                case "+":
                    Console.WriteLine(a + b);
                    break;
                case "-":
                    Console.WriteLine(a - b);
                    break;
                case "*":
                    Console.WriteLine(a * b);
                    break;
                case "/":
                    Console.WriteLine(a / b);
                    break;
                case "^n":
                    Console.WriteLine(Math.Pow(a, b));
                    break;
                case "^":
                    Console.WriteLine(Math.Pow(a, b));
                    break;
            }

        }
    }
}
