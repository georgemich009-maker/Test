using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();

        while (true)
        {
            Console.WriteLine("Player choose an action: Attack OR Wait ");
            string playerAction = Console.ReadLine().ToLower();

            int number = rand.Next(0, 2);

            if (number == 0)
                Console.WriteLine("Enemy attacks! ");
            else
                Console.WriteLine("Enemy waits... ");

            if (playerAction == "attack")
            {
                Console.WriteLine("Enemy blocked! ");
            }
            else if (playerAction == "wait")
            {
                Console.WriteLine("Enemy attacks! ");
            }
            else
            {
                Console.WriteLine("Invalid action. ");
            }

            Console.WriteLine();
        }
    }
}

