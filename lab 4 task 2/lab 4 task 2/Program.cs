using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_task_2
{
    internal class Program
    {
           public class RockPaperScissors
        {
            // Members
            public string PlayerName { get; set; }
            public int Score { get; set; }
            public string PlayerChoice { get; set; }
            public string ComputerChoice { get; set; }

            // Constructor
            public RockPaperScissors(string playerName)
            {
                PlayerName = playerName;
                Score = 0;
                PlayerChoice = "";
                ComputerChoice = "";
            }

            // Play method
            public void Play(string playerChoice)
            {
                PlayerChoice = playerChoice;

                // Generate random computer choice
                string[] Choices = new string[3] { "Rock", "Paper", "Scissors" };
                Random random = new Random();
                int index = random.Next(Choices.Length);
                ComputerChoice = Choices[index];

                // Display choices       
                Console.WriteLine($"Player ({PlayerName}): {PlayerChoice}");
                Console.WriteLine($"Computer: {ComputerChoice}");

                // Determine winner
                string result;
                if (ComputerChoice == PlayerChoice)
                {
                    result = "Draw";
                }
                else if ((PlayerChoice == "Rock" && ComputerChoice == "Paper") ||
                         (PlayerChoice == "Paper" && ComputerChoice == "Rock") ||
                         (PlayerChoice == "Scissors" && ComputerChoice == "Paper"))
                {
                    result = "Player Wins";
                    Score++;
                }
                else
                {
                    result = "Computer Wins";
                }

                // Display result and score
                Console.WriteLine($"Result: {result}");
                Console.WriteLine($"Score: {PlayerName} - {Score}");     
            }
        }

        class testprogram
        {
            static void Main(string[] args)
            {
                Console.WriteLine("ROCK PAPER SCISSORS GAME");

                // Get player name
                Console.Write("Enter your name: ");
                string playerName = Console.ReadLine();

                // Create game instance
                RockPaperScissors game = new RockPaperScissors(playerName);

                // Game loop
                while (true)
                {
                    // Display menu
                    Console.WriteLine("\nChoose your move:");
                    Console.WriteLine("1. Rock");
                    Console.WriteLine("2. Paper");
                    Console.WriteLine("3. Scissors");
                    Console.WriteLine("Any other key to exit");
                    Console.Write("Enter your choice: ");

                    string input = Console.ReadLine();

                    // Check for exit condition
                    if (input != "1" && input != "2" && input != "3")
                    {
                        Console.WriteLine($"\nThanks for playing, {playerName}!");
                        Console.WriteLine($"Final Score: {playerName} - {game.Score}");
                        break;
                    }

                    string playerChoice = "";
                    switch (input)
                    {
                        case "1":
                            playerChoice = "Rock";
                            break;
                        case "2":
                            playerChoice = "Paper";
                            break;
                        case "3":
                            playerChoice = "Scissors";
                            break;
                    }

                    game.Play(playerChoice);
                }

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}