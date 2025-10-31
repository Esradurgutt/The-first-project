using System;
using System.Threading;

class GuessingGame
{
    static void Main()
    {
        int highScore = int.MaxValue;
        bool playAgain = true;
        Console.Title = "Savage Number Guessing Game";

        Console.WriteLine("==============================================");
        Console.WriteLine("Welcome to the Savage Number Guessing Game!");
        Console.WriteLine("Try to guess the secret number between 1 and 20!");
        Console.WriteLine("==============================================\n");

        while (playAgain)
        {
            Random rand = new Random();
            int winningNumber = rand.Next(1, 21);

            int guess = 0;
            bool answerIsValid = false;
            int attemptCount = 0;
            int maxAttempts = 5;

            // Mini starting melody
            Console.Beep(700, 150);
            Console.Beep(900, 120);

            Console.WriteLine($"You have {maxAttempts} valid attempts. Good luck!\n");

            DateTime startTime = DateTime.Now;

            while (!(guess == winningNumber))
            {
                while (!answerIsValid)
                {
                    try
                    {
                        Console.Write("Your guess: ");
                        guess = Convert.ToInt32(Console.ReadLine());

                        if (guess < 1 || guess > 20)
                        {
                            throw new ArgumentOutOfRangeException("Answer must be between 1 and 20!");
                        }

                        answerIsValid = true;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Invalid input: {e.Message}");
                        Console.WriteLine("Please try again.\n");
                    }
                }

                if (guess == winningNumber)
                {
                    attemptCount++;
                    TimeSpan duration = DateTime.Now - startTime;

                    Console.WriteLine($"\nCongratulations! You guessed the right number — {winningNumber}!");
                    Console.WriteLine($"It took you {attemptCount} valid attempts and {duration.Seconds} seconds.");

                    if (attemptCount < highScore)
                    {
                        highScore = attemptCount;
                        Console.WriteLine($"New High Score: {highScore} attempts!");
                    }
                    else
                    {
                        Console.WriteLine($"Your High Score remains {highScore} attempts.");
                    }

                    break;
                }
                else
                {
                    attemptCount++;
                    int remaining = maxAttempts - attemptCount;

                    // Humorous messages
                    string[] roastMessages = {
                        "That guess was far off!",
                        "Are you even trying?",
                        "Not even close.",
                        "Maybe think before typing?",
                        "Confidence level: -100."
                    };
                    Random roastRand = new Random();
                    Console.WriteLine(roastMessages[roastRand.Next(roastMessages.Length)]);

                    // Hint system
                    if (guess < winningNumber)
                        Console.WriteLine("Hint: Try going higher!\n");
                    else
                        Console.WriteLine("Hint: Try going lower!\n");

                    if (remaining <= 0)
                    {
                        Console.WriteLine("\nGame Over! Out of attempts!");
                        Console.WriteLine($"The number was {winningNumber}.");
                        Console.WriteLine($"Current High Score: {highScore} attempts\n");
                        break;
                    }

                    answerIsValid = false;
                    Console.WriteLine($"You have {remaining} valid attempts left.\n");
                }
            }

            // Random end message
            string[] endMessages = {
                "You did okay.",
                "I’ve seen better.",
                "Congrats! You survived.",
                "Keep it up!",
                "That was entertaining to watch!"
            };
            Random endRand = new Random();
            Console.WriteLine(endMessages[endRand.Next(endMessages.Length)]);

            Console.Write("\nDo you want to play again? (y/n): ");
            string response = Console.ReadLine().ToLower();
            playAgain = (response == "y");
            Console.WriteLine();
        }

        Console.WriteLine("Thanks for playing!");
    }
}
