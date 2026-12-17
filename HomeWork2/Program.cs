namespace HomeWork2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number");
            
            bool isValidNumber = int.TryParse(Console.ReadLine(), out int numberOne);

            Console.WriteLine("Enter the second number");

            bool isValidNumberTwo = int.TryParse(Console.ReadLine(), out int numberTwo);

            Console.WriteLine("Enter the third number");

            bool isValidNumberThree = int.TryParse(Console.ReadLine(), out int numberThree);

            if (!isValidNumber || !isValidNumberTwo || !isValidNumberThree)
            { 
                Console.WriteLine("invalid input"); 
            }
            else if (numberOne == numberTwo && numberTwo == numberThree)
            { 
                Console.WriteLine("all Numbers are equal"); 
            }
            else if (numberOne >= numberTwo && numberOne >= numberThree)
            {
                Console.WriteLine("The biggest number is {0}", numberOne);
            }
            else if (numberTwo >= numberOne && numberTwo >= numberThree)
            {
                Console.WriteLine("The biggest number is {0}",numberTwo);
            }
            else
            {
                Console.WriteLine("The biggest number is {0}", numberThree);
            }



        }
    }
}
