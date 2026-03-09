namespace Conditionals_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Whole Number buster!"); //Asks for number
            int myWholeNumb = Convert.ToInt32(Console.ReadLine());

            if (myWholeNumb >= 0) //Checks is number is positive or negative
            {
                Console.WriteLine($"{myWholeNumb} is a positvie number!!!");

            }

            else
            {
                Console.WriteLine($"{myWholeNumb} is a negative number!!!!!");

            }

            //Checks if even or odd
            if (myWholeNumb % 2 == 0)
            {
                Console.WriteLine($"{myWholeNumb} is an even number!!!!!!!!!!!!!!!!!!");
            }
            else
            {
                Console.WriteLine($"{myWholeNumb} is an odd number!!!!!!!!!>.<!!!!!!!!");
            }

            int num1 = 6;
            int num2 = 7;

            // Gets first max
            int firstMax = Math.Max(myWholeNumb, num1);
            // Gets maximun
            int max = Math.Max(firstMax, num2);

            //Prints max to console
            Console.WriteLine($"The maximum number of {myWholeNumb}, {num1}, and {num2} is {max}");

            Console.WriteLine("Enter grade (A, B, C, D, F)!"); // Asks user to enter a grade and assigns is a variable
            char grade = Console.ReadKey().KeyChar;

            switch (grade) // pRINTS DESCRIPTION BASED ON VALUE
            {
                case 'A':
                    Console.WriteLine("\nSuperior");
                    break;
                case 'B':
                    Console.WriteLine("\nVery Good");
                    break;
                case 'C':
                    Console.WriteLine("\nAverage");
                    break;
                case 'D':
                    Console.WriteLine("\nBelow Average");
                    break;
                case 'F':
                    Console.WriteLine("\nSUPER F!");
                    break;
                default:
                    Console.WriteLine("\nYou did not enter a valid grade!!!! angry face emoji!");
                    break;

            }
        }
    }
}
