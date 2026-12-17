namespace HomeWork3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enther the first Number");
            
            bool isValidNumber = int.TryParse(Console.ReadLine(), out int numberOne);

            Console.WriteLine("Enther the second Number");

            bool isValidNumberTwo = int.TryParse(Console.ReadLine(), out int numberTwo);

            if (!isValidNumber || !isValidNumberTwo)
            {
                Console.WriteLine("Incorrect Input");
            }
            else if (numberOne != numberTwo)
            {
                int sum = numberOne + numberTwo;
                Console.WriteLine("the sum is {0}", sum);
            }
            else 
            {
                int tripleSum = numberOne * 6;
                Console.WriteLine("the sum times 3 is {0}", tripleSum);
            }

        }
    }
}
