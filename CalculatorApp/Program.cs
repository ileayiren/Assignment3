
namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculator :\n");

            Calculator calc1 = new Calculator(25, 5, '+');
            Console.WriteLine($"25 + 5 = {calc1.Calculate()}");

            Calculator calc2 = new Calculator(16, 4, '/');
            Console.WriteLine($"16 / 4 = {calc2.Calculate()}");

            Calculator calc3 = new Calculator(1, 1, '*');
            Console.WriteLine($"1 * 1 = {calc3.Calculate()}");
        }
    }
}