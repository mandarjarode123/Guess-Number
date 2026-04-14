using System;

class Program
{
    static void Main()
    {
        Random rd = new Random();
        int number = rd.Next(1, 101);

        int guess = 0;

        Console.WriteLine("Guess number between 1 to 100");

        while (guess != number)
        {
            Console.Write("Enter guess: ");
            guess = Convert.ToInt32(Console.ReadLine());

            if (guess > number)
                Console.WriteLine("Too High!");
            else if (guess < number)
                Console.WriteLine("Too Low!");
            else
                Console.WriteLine("Correct!");
        }
    }
}