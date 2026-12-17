namespace HomeWork1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter your age");

            bool isValidNumber = byte.TryParse(Console.ReadLine(), out byte age);

            if(isValidNumber && age >= 18 && age <= 120) 
            { 
                Console.WriteLine("You can vote"); 
            }
            else
            {
                Console.WriteLine("you can not vote");
            }
                                   
            
        }
    }
}
